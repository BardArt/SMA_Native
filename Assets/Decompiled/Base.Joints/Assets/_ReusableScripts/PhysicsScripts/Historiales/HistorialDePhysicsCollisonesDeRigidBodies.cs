using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Historiales
{
	public class HistorialDePhysicsCollisonesDeRigidBodies : CustomUpdatedMonobehaviourBase, IUserDeCollisionesPhysicas<HistorialDePhysicsCollisonesDeRigidBodies.Colision>, IBasicUser<HistorialDePhysicsCollisonesDeRigidBodies.Colision, Collision>, IColisionableContraRigidbodies
	{
		public sealed class Colision : ColisionPhysicaV2
		{
			public void Poblar(Collision collision, HistorialDePhysicsCollisonesDeRigidBodies parent)
			{
				collision.PromediarPuntoYNormalDeCollision(out var punto, out var normal);
				PoblarDesdeCollision(collision, normal, punto, parent.m_ownSaver, parent.transform);
			}

			protected override void OnClearPhysica()
			{
			}
		}

		private HistorialDeCollisionesPhysicas<Colision> m_HistorialColisiones;

		private IStepVelocitySaverEmulated m_ownSaver;

		private Rigidbody m_rigid;

		private IUnityColisionable m_Colisionable;

		public override int updateEvent1Index => 15;

		public IHistorialColisiones<Colision> historial => m_HistorialColisiones;

		public HistorialDeCollisionesPhysicas<Colision> historialDeCollisiones => m_HistorialColisiones;

		event Action<ColisionBasicaV2> IColisionableContraRigidbodies.collisionEnterBase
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

		event Action<ColisionBasicaV2> IColisionableContraRigidbodies.collisionStayBase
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

		event Action<ColisionBasicaV2> IColisionableContraRigidbodies.collisionExitBase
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
			if (m_rigid == null)
			{
				throw new ArgumentNullException("m_rigid", "m_rigid null reference.");
			}
			if (m_Colisionable == null)
			{
				m_Colisionable = m_rigid.gameObject.AddComponent<GenericUnityColisionable>();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Colisionable.onCollisionEnter += CollisionEnter;
			m_Colisionable.onCollisionStay += CollisionStay;
			m_Colisionable.onCollisionExit += CollisionExit;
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
			m_Colisionable.onCollisionEnter -= CollisionEnter;
			m_Colisionable.onCollisionStay -= CollisionStay;
			m_Colisionable.onCollisionExit -= CollisionExit;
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
			fromPool.Poblar(data, this);
			return true;
		}
	}
}
