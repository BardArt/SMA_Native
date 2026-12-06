using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Testing
{
	public class KillForcesOnCollision : MonoBehaviour
	{
		private Rigidbody m_rb;

		private void Start()
		{
			m_rb = GetComponent<Rigidbody>();
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (base.isActiveAndEnabled)
			{
				m_rb.linearVelocity = Vector3.zero;
				m_rb.angularVelocity = Vector3.zero;
			}
		}

		private void OnCollisionExit(Collision collision)
		{
			if (base.isActiveAndEnabled)
			{
				m_rb.linearVelocity = Vector3.zero;
				m_rb.angularVelocity = Vector3.zero;
			}
		}

		private void OnCollisionStay(Collision collision)
		{
			if (base.isActiveAndEnabled)
			{
				m_rb.linearVelocity = Vector3.zero;
				m_rb.angularVelocity = Vector3.zero;
			}
		}
	}
}
