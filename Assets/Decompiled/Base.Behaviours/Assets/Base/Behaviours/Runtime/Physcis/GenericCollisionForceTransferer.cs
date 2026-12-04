using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Physcis
{
	public sealed class GenericCollisionForceTransferer : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private Rigidbody[] m_sources;

		[SerializeField]
		private Rigidbody m_target;

		[SerializeField]
		private BufferDeFuerzas[] m_buffers;

		private Dictionary<Rigidbody, BufferDeFuerzas> m_bufferDeRigid = new Dictionary<Rigidbody, BufferDeFuerzas>();

		private BufferDeFuerzasConfig m_config = new BufferDeFuerzasConfig();

		private GenericCollisionForceTransfererTransferenciaEsValidaHandler m_transfiriendoValidator;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public IReadOnlyList<BufferDeFuerzas> buffers => m_buffers;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(Rigidbody Target, GenericCollisionForceTransfererTransferenciaEsValidaHandler validator, BufferDeFuerzasConfig Config, params Rigidbody[] Sources)
		{
			if (Sources == null)
			{
				throw new ArgumentNullException("Sources", "Sources null reference.");
			}
			if (Sources.Length == 0)
			{
				throw new ArgumentNullException("Sources", "Sources null reference.");
			}
			if (Target == null)
			{
				throw new ArgumentNullException("Target", "Target null reference.");
			}
			if (Config == null)
			{
				throw new ArgumentNullException("Config", "Config null reference.");
			}
			m_transfiriendoValidator = validator;
			m_target = Target;
			m_sources = Sources;
			m_config = Config;
			Initialize();
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			List<BufferDeFuerzas> list = new List<BufferDeFuerzas>();
			for (int i = 0; i < m_sources.Length; i++)
			{
				Rigidbody rigidbody = m_sources[i];
				rigidbody.GetComponentNotNull<CollisionBroadcasterTValle>().onCollision += Broad_onCollision;
				BufferDeFuerzas bufferDeFuerzas = new BufferDeFuerzas();
				bufferDeFuerzas.Init(m_target, m_config, null);
				list.Add(bufferDeFuerzas);
				m_bufferDeRigid.Add(rigidbody, bufferDeFuerzas);
			}
			m_buffers = list.ToArray();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < m_buffers.Length; i++)
			{
				m_buffers[i].ResetForces();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			(from b in m_sources.SelectMany((Rigidbody s) => s.GetComponents<CollisionBroadcasterTValle>())
				where b != null
				select b).Distinct().ToList().ForEach(delegate(CollisionBroadcasterTValle b)
			{
				b.onCollision -= Broad_onCollision;
			});
		}

		private void Broad_onCollision(Collision obj, Rigidbody sourceRigid, Collider sourceCollider)
		{
			if (base.isActiveAndEnabled && m_bufferDeRigid.TryGetValue(sourceRigid, out var value) && (m_transfiriendoValidator == null || m_transfiriendoValidator(value.target, sourceRigid, sourceCollider, obj, this)))
			{
				Vector3 vector = obj.PromediarPuntoDeCollision(sourceRigid.position);
				Vector3 normalized = (vector - sourceRigid.worldCenterOfMass).normalized;
				Vector3 impulse = obj.impulse;
				if (Vector3.Dot(normalized, impulse.normalized) < 0f)
				{
					impulse *= -1f;
				}
				value.AddForce(vector, impulse / Time.fixedDeltaTime);
			}
		}

		public override void OnUpdateEvent1()
		{
			for (int i = 0; i < m_buffers.Length; i++)
			{
				m_buffers[i].DoFixedUpdate();
			}
		}
	}
}
