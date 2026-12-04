using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Testing
{
	[RequireComponent(typeof(Rigidbody))]
	public class RigidSuavizador : AplicableBehaviour
	{
		private Rigidbody m_Rigidbody;

		public SuavizadorDeRigidEnCollisiones suavizadorDeCollsiones;

		public sealed override int updateEvent4Index => 30;

		public sealed override int updateEvent5Index => 31;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Rigidbody = GetComponent<Rigidbody>();
			suavizadorDeCollsiones = new SuavizadorDeRigidEnCollisiones(m_Rigidbody);
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			suavizadorDeCollsiones.BeforeFixedUpdate();
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			suavizadorDeCollsiones.AfterFixedUpdate();
		}

		private void OnCollisionEnter(Collision collision)
		{
			suavizadorDeCollsiones.OnCollisionEnter(collision);
		}

		private void OnCollisionStay(Collision collision)
		{
			suavizadorDeCollsiones.OnCollisionStay(collision);
		}
	}
}
