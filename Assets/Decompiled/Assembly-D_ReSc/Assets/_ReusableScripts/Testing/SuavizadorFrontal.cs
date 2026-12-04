using System;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	[Serializable]
	public class SuavizadorFrontal
	{
		public bool active;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_Rigidbody;

		[Range(0.0001f, 0.1f)]
		[SerializeField]
		private float m_maxMovementIfJitter = 0.0025f;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_impulsosDeColisiones;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_lastImpulsosDeColisiones;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_currentDirection;

		private Vector3? m_lastDirection;

		private Vector3 m_lastPos;

		[SerializeField]
		[ReadOnlyUI]
		private int m_smoothsLeft;

		public Vector3 impulsosDeColisiones => m_impulsosDeColisiones;

		public Vector3 lastImpulsosDeColisiones => m_lastImpulsosDeColisiones;

		public SuavizadorFrontal(Rigidbody rb)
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

		public void AfterFixedUpdate()
		{
			if (m_impulsosDeColisiones == Vector3.zero || !active)
			{
				m_smoothsLeft = 0;
				m_lastDirection = null;
				return;
			}
			try
			{
				Vector3 position = m_Rigidbody.transform.position;
				m_currentDirection = position - m_lastPos;
				if (m_lastDirection.HasValue)
				{
					if (m_smoothsLeft > 0)
					{
						m_Rigidbody.transform.position = m_lastPos + m_currentDirection.normalized * m_maxMovementIfJitter;
						m_smoothsLeft--;
					}
					else if (m_currentDirection.sqrMagnitude > m_maxMovementIfJitter * m_maxMovementIfJitter && Vector3.Angle(m_lastDirection.Value, m_currentDirection) > 120f)
					{
						m_Rigidbody.transform.position = m_lastPos + m_currentDirection.normalized * m_maxMovementIfJitter;
						m_smoothsLeft = Mathf.FloorToInt(1f / Time.fixedDeltaTime / 2f);
					}
				}
			}
			finally
			{
				m_lastPos = m_Rigidbody.transform.position;
				m_lastDirection = m_currentDirection.normalized;
				m_lastImpulsosDeColisiones = m_impulsosDeColisiones;
				m_impulsosDeColisiones = Vector3.zero;
			}
		}
	}
}
