using System.Collections.Generic;
using Assets._ReusableScripts.PhysicsScripts.Historiales;
using UnityEngine;

namespace Assets.Base.Joints.Runtime.Historiales
{
	public class RecopiladorDeDatosDeCurrentCollisionesDeColliders : CustomMonobehaviour
	{
		[SerializeField]
		private ColliderKeyVector3ValueDictionary m_collisionsPoints = new ColliderKeyVector3ValueDictionary();

		[SerializeField]
		private ColliderKeyVector3ValueDictionary m_collisionsNormals = new ColliderKeyVector3ValueDictionary();

		[SerializeField]
		private ColliderKeyColliderValueDictionary m_collisionsColliders = new ColliderKeyColliderValueDictionary();

		[ReadOnlyUI]
		[SerializeField]
		private HistorialDePhysicsCollisonesDeCollider[] m_historiales;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				for (int i = 0; i < m_historiales.Length; i++)
				{
					Subscribir(m_historiales[i]);
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < m_historiales.Length; i++)
			{
				UnSubscribir(m_historiales[i]);
			}
		}

		public void Init(IReadOnlyList<Collider> paraColliders)
		{
			m_historiales = new HistorialDePhysicsCollisonesDeCollider[paraColliders.Count];
			for (int i = 0; i < paraColliders.Count; i++)
			{
				m_historiales[i] = paraColliders[i].GetComponentNotNull<HistorialDePhysicsCollisonesDeCollider>();
				if (!m_historiales[i].isStared)
				{
					m_historiales[i].ManualStart();
				}
				Subscribir(m_historiales[i]);
			}
			Initialize();
			ManualStart();
		}

		private void Subscribir(HistorialDePhysicsCollisonesDeCollider m_historial)
		{
			m_historial.historialDeCollisiones.collisionEnter += HistorialDeCollisiones_collisionEnter;
			m_historial.historialDeCollisiones.collisionStay += HistorialDeCollisiones_collisionStay;
			m_historial.historialDeCollisiones.collisionExit += HistorialDeCollisiones_collisionExit;
		}

		private void UnSubscribir(HistorialDePhysicsCollisonesDeCollider m_historial)
		{
			if (m_historial != null)
			{
				m_historial.historialDeCollisiones.collisionEnter -= HistorialDeCollisiones_collisionEnter;
				m_historial.historialDeCollisiones.collisionStay -= HistorialDeCollisiones_collisionStay;
				m_historial.historialDeCollisiones.collisionExit -= HistorialDeCollisiones_collisionExit;
			}
		}

		private void HistorialDeCollisiones_collisionEnter(HistorialDePhysicsCollisonesDeCollider.Colision obj)
		{
			m_collisionsPoints.AddOrReplase(obj.generadoPor.ownCollider, obj.point.ObtenerVectorGlobal());
			m_collisionsNormals.AddOrReplase(obj.generadoPor.ownCollider, obj.normalDeSuperficie.ObtenerVectorGlobal());
			m_collisionsColliders.AddOrReplase(obj.generadoPor.ownCollider, obj.colliderChocandonos);
		}

		private void HistorialDeCollisiones_collisionStay(HistorialDePhysicsCollisonesDeCollider.Colision obj)
		{
			m_collisionsPoints.AddOrReplase(obj.generadoPor.ownCollider, obj.point.ObtenerVectorGlobal());
			m_collisionsNormals.AddOrReplase(obj.generadoPor.ownCollider, obj.normalDeSuperficie.ObtenerVectorGlobal());
			m_collisionsColliders.AddOrReplase(obj.generadoPor.ownCollider, obj.colliderChocandonos);
		}

		private void HistorialDeCollisiones_collisionExit(HistorialDePhysicsCollisonesDeCollider.Colision obj)
		{
			m_collisionsPoints.Remove(obj.generadoPor.ownCollider);
			m_collisionsNormals.Remove(obj.generadoPor.ownCollider);
			m_collisionsColliders.Remove(obj.generadoPor.ownCollider);
		}

		public bool CollisisonandoHacia(Vector3 punto, Vector3 direccion, float toleranciaEnGrados)
		{
			if (m_collisionsPoints.Count == 0)
			{
				return false;
			}
			foreach (Vector3 value in m_collisionsPoints.Values)
			{
				Vector3 vector = value - punto;
				if (vector.sqrMagnitude != 0f && Vector3.Angle(vector, direccion) <= toleranciaEnGrados)
				{
					return true;
				}
			}
			return false;
		}

		public bool CollisisonandoHacia(Vector3 punto, float toleranciaEnGrados, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal)
		{
			collisionPoint = default(Vector3);
			collisionNormal = default(Vector3);
			chocando = null;
			if (m_collisionsPoints.Count == 0)
			{
				return false;
			}
			foreach (KeyValuePair<Collider, Vector3> collisionsPoint in m_collisionsPoints)
			{
				Collider key = collisionsPoint.Key;
				collisionPoint = collisionsPoint.Value;
				Vector3 center = key.bounds.center;
				Vector3 vector = collisionPoint - center;
				Vector3 to = punto - center;
				if (vector.sqrMagnitude != 0f && to.sqrMagnitude != 0f && Vector3.Angle(vector, to) <= toleranciaEnGrados)
				{
					m_collisionsColliders.TryGetValue(key, out chocando);
					m_collisionsNormals.TryGetValue(key, out collisionNormal);
					return chocando != null;
				}
			}
			return false;
		}
	}
}
