using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	[RequireComponent(typeof(Rigidbody))]
	public class CollisionInfo : CustomUpdatedMonobehaviourBase
	{
		private Rigidbody m_Rigidbody;

		[Range(0f, 1000f)]
		public float smoothTime = 0.3f;

		[Range(0f, 1000f)]
		public float maxSpeed = 0.3f;

		public Vector3 currentSpeed;

		public Vector3 velBeforeCollisions;

		private Vector3 posBeforeCollisions;

		public SuavizadorLateral suavizadorLateral;

		public SuavizadorFrontal suavizadorFrontal;

		private Vector3 impulsosDeColisiones;

		public override int updateEvent1Index => 30;

		public override int updateEvent2Index => 31;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Rigidbody = GetComponent<Rigidbody>();
			suavizadorLateral = new SuavizadorLateral(m_Rigidbody);
			suavizadorFrontal = new SuavizadorFrontal(m_Rigidbody);
		}

		private void OnCollisionEnter(Collision collision)
		{
			impulsosDeColisiones += collision.impulse;
			suavizadorLateral.OnCollisionEnter(collision);
			suavizadorFrontal.OnCollisionEnter(collision);
		}

		private void OnCollisionExit(Collision collision)
		{
			impulsosDeColisiones += collision.impulse;
		}

		private void OnCollisionStay(Collision collision)
		{
			impulsosDeColisiones += collision.impulse;
			suavizadorLateral.OnCollisionStay(collision);
			suavizadorFrontal.OnCollisionStay(collision);
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			velBeforeCollisions = m_Rigidbody.linearVelocity;
			posBeforeCollisions = m_Rigidbody.transform.position;
			suavizadorLateral.BeforeFixedUpdate();
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			suavizadorLateral.AfterFixedUpdate();
			suavizadorFrontal.AfterFixedUpdate();
			PrintInfo("AfterCollisions");
			impulsosDeColisiones = Vector3.zero;
		}

		public void PrintCol(Collision collision, string eventName)
		{
			MonoBehaviour.print(eventName + " " + collision.relativeVelocity.ToString() + " " + collision.impulse.ToString());
			PrintInfo(eventName);
		}

		public void PrintInfo(string eventName)
		{
			Vector3 position = m_Rigidbody.transform.position;
			Debug.DrawLine(posBeforeCollisions, position, Color.yellow, Time.fixedDeltaTime * 2f, depthTest: false);
		}
	}
}
