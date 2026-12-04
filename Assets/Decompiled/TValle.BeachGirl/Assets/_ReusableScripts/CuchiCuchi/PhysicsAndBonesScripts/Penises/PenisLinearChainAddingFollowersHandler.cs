using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	public delegate void PenisLinearChainAddingFollowersHandler(TrasnformCopier follower, int index, ref Vector3 poitionOffset, ref Quaternion rotationOffset, ref bool followScale, ref bool usarScaleMod, PenisLinearChain sender);
}
