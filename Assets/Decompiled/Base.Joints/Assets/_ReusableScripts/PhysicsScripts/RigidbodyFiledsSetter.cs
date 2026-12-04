using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class RigidbodyFiledsSetter : MonoBehaviour
	{
		private Rigidbody m_Rigidbody;

		public bool constantApply;

		public bool applyCenterOffMass;

		public Vector3 centerOffMass = Vector3.zero;

		public bool applyInertiaTensor;

		public Vector3 inertiaTensor = Vector3.one;

		public bool applyInertiaTensorMod;

		public float inertiaTensorMod = 1f;

		public bool applyMaxDepenetrationVelocity;

		public float maxDepenetrationVelocity = 1E+32f;

		public bool applyContactOffset;

		public float contactOffset = 0.01f;

		public bool applySolverIterations;

		public int solverIterations;

		public bool applySolverVelocityIterations;

		public int solverVelocityIterations;

		public bool resertInertiaTensor;

		private bool inicioando;

		private List<Collider> TEMP = new List<Collider>();

		private void Awake()
		{
			m_Rigidbody = GetComponent<Rigidbody>();
			inicioando = true;
		}

		private void Start()
		{
			ApplyConfig();
			inicioando = false;
			solverIterations = m_Rigidbody.solverIterations;
			solverVelocityIterations = m_Rigidbody.solverVelocityIterations;
		}

		private void OnEnable()
		{
			if (inicioando)
			{
				return;
			}
			try
			{
				contactOffset = 0f;
				GetComponentsInChildren(TEMP);
				TEMP.ForEach(delegate(Collider c)
				{
					contactOffset += c.contactOffset;
				});
				contactOffset /= TEMP.Count;
			}
			finally
			{
				TEMP.Clear();
			}
			ApplyConfig();
		}

		public void ApplyConfig()
		{
			if (resertInertiaTensor)
			{
				m_Rigidbody.ResetInertiaTensor();
			}
			if (applyCenterOffMass)
			{
				m_Rigidbody.centerOfMass = centerOffMass;
			}
			if (applyInertiaTensor)
			{
				m_Rigidbody.inertiaTensor = inertiaTensor;
			}
			if (applyInertiaTensorMod)
			{
				Vector3 vector = m_Rigidbody.inertiaTensor * inertiaTensorMod;
				m_Rigidbody.inertiaTensor = vector;
			}
			if (applyMaxDepenetrationVelocity)
			{
				m_Rigidbody.maxDepenetrationVelocity = maxDepenetrationVelocity;
			}
			if (applyContactOffset)
			{
				try
				{
					GetComponentsInChildren(TEMP);
					TEMP.ForEach(delegate(Collider c)
					{
						MonoBehaviour.print(c.contactOffset);
						c.contactOffset = contactOffset;
					});
				}
				finally
				{
					TEMP.Clear();
				}
			}
			if (applySolverIterations)
			{
				m_Rigidbody.solverIterations = solverIterations;
			}
			if (applySolverVelocityIterations)
			{
				m_Rigidbody.solverVelocityIterations = solverVelocityIterations;
			}
		}

		private void Update()
		{
			if (constantApply)
			{
				ApplyConfig();
				applyCenterOffMass = false;
				applyInertiaTensor = false;
				applyInertiaTensorMod = false;
				applyMaxDepenetrationVelocity = false;
				applyContactOffset = false;
			}
		}
	}
}
