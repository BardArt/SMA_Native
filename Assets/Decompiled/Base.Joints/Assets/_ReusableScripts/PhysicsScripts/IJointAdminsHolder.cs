using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IJointAdminsHolder
	{
		Transform scalerBone { get; }

		JointDrivesAdminV2 jointDrivesAdmin { get; }

		JointDistancesAdmin jointDistancesAdmin { get; }

		JointAxisAdmin jointAxisAdmin { get; }

		JointBodyAdmin jointBodyAdmin { get; }

		JointMotionsAdmin jointMotionsAdmin { get; }

		JointAnglesAdmin jointAnglesAdmin { get; }

		void DestroyJoint();
	}
}
