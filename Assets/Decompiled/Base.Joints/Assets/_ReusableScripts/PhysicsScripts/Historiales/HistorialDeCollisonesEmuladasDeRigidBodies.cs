using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Historiales
{
	public class HistorialDeCollisonesEmuladasDeRigidBodies : CustomUpdatedMonobehaviourBase, IUserDeCollisionesEmuladas<HistorialDeCollisonesEmuladasDeRigidBodies.Colision>, IBasicUser<HistorialDeCollisonesEmuladasDeRigidBodies.Colision, IColisionEmuladaData>
	{
		public class Colision : ColisionEmuladaV2
		{
			public sealed override bool usaPhyscisVelocidadRelativa => false;

			public sealed override Vector3 physcisVelocidadRelativa
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public void Poblar(HistorialDeCollisonesEmuladasDeRigidBodies owner, IColisionEmuladaData data, Vector3 normal, Vector3 point, bool isNormalInverted)
			{
				PoblarDesdeData(data, normal, point, data.ownSaver, owner.transform);
			}

			protected sealed override void OnClearEmulada()
			{
			}
		}

		private HistorialDeCollisionesEmuladas<Colision> m_HistorialColisiones;

		private IEmualtedColisionable m_Colisionable;

		public override int updateEvent1Index => 15;

		public IHistorialColisiones<Colision> historial => m_HistorialColisiones;

		public HistorialDeCollisionesEmuladas<Colision> historialDeCollisiones => m_HistorialColisiones;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Colisionable = GetComponentInParent<IEmualtedColisionable>();
			if (m_Colisionable == null)
			{
				Debug.LogError("OJO: historial no tenia colisionable, se a;adira uno generico");
				m_Colisionable = base.gameObject.AddComponent<GenericEmualtedColisionable>();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Colisionable.onContact += OnContact;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HistorialColisiones = new HistorialDeCollisionesEmuladas<Colision>(this, TipoDeHistorialDeCollisiones.rigidbodies);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Colisionable.onContact -= OnContact;
		}

		public override void OnUpdateEvent1()
		{
			m_HistorialColisiones.debugReport = customUpdatedConfig.profilePerformance;
			m_HistorialColisiones.AfterCollision();
		}

		private void OnContact(IColisionEmuladaData data)
		{
			m_HistorialColisiones.OnCollisionEnter(data);
		}

		private static RaycastHit? CheckCast(IColisionEmuladaData data)
		{
			if (data == null || !data.otherCollider || !data.ownCollider)
			{
				return null;
			}
			Vector3 center = data.otherCollider.bounds.center;
			Bounds bounds = data.ownCollider.bounds;
			Vector3 vector = bounds.center - center;
			Vector3 normalized = vector.normalized;
			float magnitude = bounds.size.magnitude;
			center += -normalized * magnitude;
			Ray ray = new Ray(center, normalized);
			if (!data.ownCollider.Raycast(ray, out var hitInfo, vector.magnitude + magnitude))
			{
				return null;
			}
			return hitInfo;
		}

		public bool PoblarColision(Colision fromPool, IColisionEmuladaData data)
		{
			if (data is IColisionEmuladaPreQueryData)
			{
				IColisionEmuladaPreQueryData colisionEmuladaPreQueryData = (IColisionEmuladaPreQueryData)data;
				fromPool.Poblar(this, data, colisionEmuladaPreQueryData.normal, colisionEmuladaPreQueryData.point, isNormalInverted: false);
				return true;
			}
			RaycastHit? raycastHit = CheckCast(data);
			if (!raycastHit.HasValue)
			{
				return false;
			}
			fromPool.Poblar(this, data, raycastHit.Value.normal, raycastHit.Value.point, isNormalInverted: false);
			return true;
		}
	}
}
