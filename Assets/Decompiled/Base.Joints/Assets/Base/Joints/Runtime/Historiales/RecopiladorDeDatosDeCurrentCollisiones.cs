using Assets._ReusableScripts.PhysicsScripts.Historiales;
using UnityEngine;

namespace Assets.Base.Joints.Runtime.Historiales
{
	[RequireComponent(typeof(HistorialDePhysicsCollisonesDeRigidBodies))]
	public class RecopiladorDeDatosDeCurrentCollisiones : CustomMonobehaviour
	{
		private HistorialDePhysicsCollisonesDeRigidBodies m_historial;

		[SerializeField]
		private RigidbodyKeyVector3ValueDictionary m_collisionsPoints = new RigidbodyKeyVector3ValueDictionary();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_historial = this.GetComponentNotNull<HistorialDePhysicsCollisonesDeRigidBodies>();
			if (!m_historial.isAwaken)
			{
				m_historial.ManualAwake();
			}
			if (!m_historial.isStared)
			{
				m_historial.ManualStart();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_historial.historialDeCollisiones.collisionEnter += HistorialDeCollisiones_collisionEnter;
			m_historial.historialDeCollisiones.collisionStay += HistorialDeCollisiones_collisionStay;
			m_historial.historialDeCollisiones.collisionExit += HistorialDeCollisiones_collisionExit;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_historial != null)
			{
				m_historial.historialDeCollisiones.collisionEnter -= HistorialDeCollisiones_collisionEnter;
				m_historial.historialDeCollisiones.collisionStay -= HistorialDeCollisiones_collisionStay;
				m_historial.historialDeCollisiones.collisionExit -= HistorialDeCollisiones_collisionExit;
			}
		}

		private void HistorialDeCollisiones_collisionEnter(HistorialDePhysicsCollisonesDeRigidBodies.Colision obj)
		{
			if (obj.chocandonosTieneRigidbody)
			{
				m_collisionsPoints.Add(obj.rigidbodyChocandonos, obj.point.ObtenerVectorGlobal());
			}
		}

		private void HistorialDeCollisiones_collisionStay(HistorialDePhysicsCollisonesDeRigidBodies.Colision obj)
		{
			if (obj.chocandonosTieneRigidbody)
			{
				m_collisionsPoints[obj.rigidbodyChocandonos] = obj.point.ObtenerVectorGlobal();
			}
		}

		private void HistorialDeCollisiones_collisionExit(HistorialDePhysicsCollisonesDeRigidBodies.Colision obj)
		{
			if (obj.chocandonosTieneRigidbody)
			{
				m_collisionsPoints.Remove(obj.rigidbodyChocandonos);
			}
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
				if (vector.sqrMagnitude != 0f)
				{
					bool flag = Vector3.Angle(vector, direccion) <= toleranciaEnGrados;
					Debug.DrawRay(punto, direccion.normalized * 0.01f, flag ? Color.red : Color.green, 0f, depthTest: false);
					if (flag)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
