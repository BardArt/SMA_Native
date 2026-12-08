using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Historiales
{
	[RequireComponent(typeof(Collider))]
	public class HistorialDePhysicsCollisonesDeCollider : CustomUpdatedMonobehaviourBase, IUserDeCollisionesPhysicas<HistorialDePhysicsCollisonesDeCollider.Colision>, IBasicUser<HistorialDePhysicsCollisonesDeCollider.Colision, Collision>, IColisionableContraColliders, ICollisionable
	{
		public sealed class Colision : ColisionPhysicaV2
		{
			private HistorialDePhysicsCollisonesDeCollider m_parent;

			public HistorialDePhysicsCollisonesDeCollider generadoPor => m_parent;

			public bool Poblar(Collision collision, HistorialDePhysicsCollisonesDeCollider parent)
			{
				if (!collision.TryPromediarContactosSoloPara(out var punto, out var normal, parent.m_collider))
				{
					return false;
				}
				PoblarDesdeCollision(collision, normal, punto, parent.m_ownSaver, parent.transform);
				m_parent = parent;
				return true;
			}

			internal void PoblarRouted(Collision collision, Vector3 punto, Vector3 normal, HistorialDePhysicsCollisonesDeCollider parent)
			{
				PoblarDesdeCollision(collision, normal, punto, parent.m_ownSaver, parent.transform);
				m_parent = parent;
			}

			protected override void OnClearPhysica()
			{
				m_parent = null;
			}
		}

		private HistorialDeCollisionesPhysicas<Colision> m_HistorialColisiones;

		private IStepVelocitySaverEmulated m_ownSaver;

		private Rigidbody m_rigid;

		private Collider m_collider;

		private IUnityColisionable m_Colisionable;

		private GenericUnityColisionable m_GenericColisionable;

		private bool m_hasRoutedContacts;

		private Vector3 m_routedPoint;

		private Vector3 m_routedNormal;

		public override int updateEvent1Index => 15;

		public IHistorialColisiones<Colision> historial => m_HistorialColisiones;

		public HistorialDeCollisionesPhysicas<Colision> historialDeCollisiones => m_HistorialColisiones;

		public Collider ownCollider => m_collider;

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionEnterBase
		{
			add
			{
				m_HistorialColisiones.collisionEnterBase += value;
			}
			remove
			{
				m_HistorialColisiones.collisionEnterBase -= value;
			}
		}

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionStayBase
		{
			add
			{
				m_HistorialColisiones.collisionStayBase += value;
			}
			remove
			{
				m_HistorialColisiones.collisionStayBase -= value;
			}
		}

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionExitBase
		{
			add
			{
				m_HistorialColisiones.collisionExitBase += value;
			}
			remove
			{
				m_HistorialColisiones.collisionExitBase -= value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rigid = GetComponentInParent<Rigidbody>();
			m_Colisionable = GetComponentInParent<IUnityColisionable>();
			m_collider = GetComponent<Collider>();
			if (m_rigid == null)
			{
				throw new ArgumentNullException("m_rigid", "m_rigid null reference.");
			}
			if (m_Colisionable == null)
			{
				m_Colisionable = m_rigid.gameObject.AddComponent<GenericUnityColisionable>();
			}
			m_GenericColisionable = m_Colisionable as GenericUnityColisionable;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_GenericColisionable != null)
			{
				m_GenericColisionable.RegisterColliderListener(m_collider, this);
			}
			else
			{
				m_Colisionable.onCollisionEnter += CollisionEnter;
				m_Colisionable.onCollisionStay += CollisionStay;
				m_Colisionable.onCollisionExit += CollisionExit;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ownSaver = m_rigid.GetComponentNotNull<IStepVelocitySaverEmulated, EmulatedStepVelocitySaver>();
			m_HistorialColisiones = new HistorialDeCollisionesPhysicas<Colision>(this, TipoDeHistorialDeCollisiones.rigidbodies);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_GenericColisionable != null)
			{
				m_GenericColisionable.UnregisterColliderListener(m_collider, this);
			}
			else
			{
				m_Colisionable.onCollisionEnter -= CollisionEnter;
				m_Colisionable.onCollisionStay -= CollisionStay;
				m_Colisionable.onCollisionExit -= CollisionExit;
			}
		}

		internal void OnRoutedPhysicsCollision(Collision collision, Vector3 avgPoint, Vector3 avgNormal)
		{
			if (m_HistorialColisiones == null)
			{
				return;
			}
			m_routedPoint = avgPoint;
			m_routedNormal = avgNormal;
			m_hasRoutedContacts = true;
			try
			{
				m_HistorialColisiones.AddValidatedDataToState(collision);
			}
			finally
			{
				m_hasRoutedContacts = false;
			}
		}

		private void CollisionEnter(Collision collision)
		{
			m_HistorialColisiones.OnCollisionEnter(collision);
		}

		private void CollisionStay(Collision collision)
		{
			m_HistorialColisiones.OnCollisionStay(collision);
		}

		private void CollisionExit(Collision collision)
		{
			m_HistorialColisiones.OnCollisionExit(collision);
		}

		public override void OnUpdateEvent1()
		{
			m_HistorialColisiones.AfterCollision();
		}

		public bool PoblarColision(Colision fromPool, Collision data)
		{
			if (m_hasRoutedContacts)
			{
				fromPool.PoblarRouted(data, m_routedPoint, m_routedNormal, this);
				return true;
			}
			return fromPool.Poblar(data, this);
		}

		public bool ContieneCollider(Collider collider)
		{
			return m_collider == collider;
		}
	}
}
