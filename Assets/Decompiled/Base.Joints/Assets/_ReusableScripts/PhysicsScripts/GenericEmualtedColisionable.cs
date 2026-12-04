using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(SphereCollider))]
	public class GenericEmualtedColisionable : CustomUpdatedMonobehaviourBase, IEmualtedColisionable
	{
		[Serializable]
		public class CollisionData : IColisionEmuladaData, IClearable
		{
			public Collider otherCollider;

			public Collider ownCollider;

			[SerializeField]
			private UnityEngine.Object m_saver;

			public IStepVelocitySaverEmulated ownSaver
			{
				get
				{
					return m_saver as IStepVelocitySaverEmulated;
				}
				set
				{
					m_saver = value as UnityEngine.Object;
				}
			}

			Collider IColisionEmuladaData.otherCollider => otherCollider;

			Collider IColisionEmuladaData.ownCollider => ownCollider;

			IStepVelocitySaverEmulated IColisionEmuladaData.ownSaver => ownSaver;

			void IClearable.Clear()
			{
				m_saver = null;
				otherCollider = null;
				ownCollider = null;
			}
		}

		public abstract class CheckBase
		{
			public abstract Collider ownCollider { get; }

			public abstract IStepVelocitySaverEmulated saver { get; }

			public abstract int Overlap(Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
		}

		public abstract class Check<TCollider> : CheckBase where TCollider : Collider
		{
			[ReadOnlyUI]
			[SerializeField]
			private UnityEngine.Object m_saver;

			[SerializeField]
			protected TCollider m_collider;

			[SerializeField]
			protected bool m_onePerFrame;

			protected IStepVelocitySaverEmulated ownSaver
			{
				get
				{
					return m_saver as IStepVelocitySaverEmulated;
				}
				set
				{
					m_saver = value as UnityEngine.Object;
				}
			}

			public sealed override Collider ownCollider => m_collider;

			public sealed override IStepVelocitySaverEmulated saver => ownSaver;

			public Check(TCollider collider)
			{
				if (collider == null)
				{
					throw new ArgumentNullException("collider", "collider null reference.");
				}
				m_collider = collider;
				ownSaver = ((collider.attachedRigidbody != null) ? collider.attachedRigidbody.transform : collider.transform).GetComponentNotNull<EmulatedStepVelocitySaver>();
			}
		}

		[Serializable]
		public class SphereCheck : Check<SphereCollider>
		{
			[SerializeField]
			protected float m_offsetEnMetros;

			public SphereCheck(SphereCollider collider, float offsetEnMetros)
				: base(collider)
			{
				m_offsetEnMetros = offsetEnMetros;
			}

			public sealed override int Overlap(Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
			{
				return PhysicsCast.OverlapSphereNonAlloc(m_collider.transform.TransformPoint(m_collider.center), m_collider.radius + m_offsetEnMetros, results, layerMask, queryTriggerInteraction);
			}
		}

		public LayerMask layerMask = -1;

		public bool soloUnoCheckPorFrame = true;

		private ForcedUpdateId m_checkeoId;

		[SerializeField]
		private SphereCheck m_SphereCheck;

		private SimplePoolDeClearables<CollisionData> m_poolDeCollisionData = new SimplePoolDeClearables<CollisionData>();

		private Collider[] resultsTEMP = new Collider[20];

		public sealed override int updateEvent1Index => 28;

		public event Action<IColisionEmuladaData> onContact;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_SphereCheck = new SphereCheck(GetComponent<SphereCollider>(), 0.002f);
		}

		public sealed override void OnUpdateEvent1()
		{
			if (!soloUnoCheckPorFrame || !m_checkeoId.IsCurrent())
			{
				m_checkeoId = ForcedUpdateId.current;
				OnEnamularEventosDeCollisiones();
			}
		}

		protected bool OwnerContineCollider(Collider col)
		{
			return false;
		}

		protected void OnEnamularEventosDeCollisiones()
		{
			SphereCheck sphereCheck = m_SphereCheck;
			LayerMask layerMask = this.layerMask;
			ProcesarCheckeo(sphereCheck, layerMask);
		}

		private void ProcesarCheckeo(CheckBase check, int layerMask)
		{
			if (check == null || check.saver == null || check.ownCollider == null || !check.ownCollider.enabled || !check.ownCollider.gameObject.activeInHierarchy)
			{
				return;
			}
			int num = 0;
			try
			{
				num = check.Overlap(resultsTEMP, layerMask, QueryTriggerInteraction.Ignore);
				for (int i = 0; i < num; i++)
				{
					Collider collider = resultsTEMP[i];
					if (!(collider == check.ownCollider) && !OwnerContineCollider(collider))
					{
						CollisionData item = m_poolDeCollisionData.GetItem();
						item.otherCollider = collider;
						item.ownCollider = check.ownCollider;
						item.ownSaver = check.saver;
						this.onContact?.Invoke(item);
						m_poolDeCollisionData.ReturnItem(item);
					}
				}
			}
			finally
			{
				Array.Clear(resultsTEMP, 0, num);
			}
		}
	}
}
