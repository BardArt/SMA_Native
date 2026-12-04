using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class ManualCollisionMonoBehaviour : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private ManualCollision m_collisionesManuales;

		public override int updateEvent1Index => 15;

		protected sealed override void StartUnityEvent()
		{
			m_collisionesManuales = new ManualCollision(GetComponent<Rigidbody>(), new ManualCollision.Configuracion
			{
				maxAcceleration = 65f,
				penetrationToMaxAcceleration = 0.15f,
				velocityMultiplicador = 0.75f,
				modAccPower = 0.5f,
				modVelPower = 1f
			}, () => base.transform.lossyScale.Escala());
		}

		private void OnCollisionEnter(Collision collision)
		{
			collision.PromediarContactos(out var punto, out var _);
			m_collisionesManuales.OnCollision(collision.rigidbody, collision.collider, collision.impulse, punto);
		}

		private void OnCollisionStay(Collision collision)
		{
			collision.PromediarContactos(out var punto, out var _);
			m_collisionesManuales.OnCollision(collision.rigidbody, collision.collider, collision.impulse, punto);
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			m_collisionesManuales.AfterCollisions();
		}
	}
}
