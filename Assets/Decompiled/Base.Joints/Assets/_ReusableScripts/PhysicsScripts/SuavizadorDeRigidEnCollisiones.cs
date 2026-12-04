using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class SuavizadorDeRigidEnCollisiones
	{
		public bool active = true;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_Rigidbody;

		[Range(30f, 90f)]
		public float maxErrorAngle = 80f;

		[Range(1f, 10f)]
		public int power = 2;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_impulsosDeColisiones;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_lastImpulsosDeColisiones;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 posBeforeCollisions;

		public bool addProyection = true;

		[Range(0f, 1f)]
		public float proyectionAmount = 0.33f;

		[SerializeField]
		[ReadOnlyUI]
		private float currentReducen;

		public Vector3 impulsosDeColisiones => m_impulsosDeColisiones;

		public Vector3 lastImpulsosDeColisiones => m_lastImpulsosDeColisiones;

		public SuavizadorDeRigidEnCollisiones(Rigidbody rb)
		{
			if (rb == null)
			{
				throw new ArgumentNullException("rb", "rb null reference.");
			}
			m_Rigidbody = rb;
		}

		public void OnCollisionEnter(Collision collision)
		{
			m_impulsosDeColisiones += collision.impulse;
		}

		public void OnCollisionStay(Collision collision)
		{
			m_impulsosDeColisiones += collision.impulse;
		}

		public void BeforeFixedUpdate()
		{
			posBeforeCollisions = m_Rigidbody.transform.position;
		}

		public void AfterFixedUpdate()
		{
			if (!active)
			{
				return;
			}
			try
			{
				if (!(m_impulsosDeColisiones == Vector3.zero))
				{
					Vector3 vector = m_impulsosDeColisiones + m_lastImpulsosDeColisiones;
					Vector3 vector2 = m_Rigidbody.transform.position;
					Vector3 vector3 = vector2 - posBeforeCollisions;
					if (addProyection)
					{
						Vector3 b = Vector3.Project(vector3, vector);
						Vector3 vector4 = Vector3.Lerp(vector3, b, proyectionAmount);
						vector2 = posBeforeCollisions + vector4;
						vector3 = vector2 - posBeforeCollisions;
					}
					float num = Vector3.Angle(vector, vector3);
					float num2 = 180f - num;
					float num3 = num / maxErrorAngle;
					num3 = ((num3 > 1f) ? 1f : num3);
					float num4 = num2 / maxErrorAngle;
					num4 = ((num4 > 1f) ? 1f : num4);
					currentReducen = 1f - num3 + (1f - num4);
					currentReducen = ((currentReducen > 1f) ? 1f : currentReducen);
					currentReducen = currentReducen.InPow(power);
					m_Rigidbody.transform.position = Vector3.Lerp(posBeforeCollisions, vector2, currentReducen);
				}
			}
			finally
			{
				m_lastImpulsosDeColisiones = m_impulsosDeColisiones;
				m_impulsosDeColisiones = Vector3.zero;
			}
		}
	}
}
