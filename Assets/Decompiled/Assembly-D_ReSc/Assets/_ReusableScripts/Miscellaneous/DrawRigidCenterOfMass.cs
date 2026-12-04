using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	[RequireComponent(typeof(Rigidbody))]
	public class DrawRigidCenterOfMass : CustomUpdatedMonobehaviourBase
	{
		private Rigidbody m_Rigidbody;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Rigidbody = GetComponent<Rigidbody>();
		}

		private void OnDrawGizmosSelected()
		{
			DebugExtension.DrawPoint(m_Rigidbody.worldCenterOfMass, 0.05f);
		}
	}
}
