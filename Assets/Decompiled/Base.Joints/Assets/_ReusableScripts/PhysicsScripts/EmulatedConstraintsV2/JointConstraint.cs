using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.EmulatedConstraintsV2
{
	public abstract class JointConstraint : CustomUpdatedMonobehaviourBase
	{
		public ConfigurableJoint joint;

		public JointDistancesAdmin distanceAdmin;

		public bool isInverted;

		private Rigidbody m_jointRigid;

		public Rigidbody body
		{
			get
			{
				if (isInverted)
				{
					return joint.connectedBody;
				}
				if (m_jointRigid == null)
				{
					m_jointRigid = joint.GetComponent<Rigidbody>();
				}
				return m_jointRigid;
			}
		}

		public void DoUpdate()
		{
			if (base.isActiveAndEnabled && !(joint == null) && !(distanceAdmin == null))
			{
				OnUpdate();
			}
		}

		protected abstract void OnUpdate();
	}
}
