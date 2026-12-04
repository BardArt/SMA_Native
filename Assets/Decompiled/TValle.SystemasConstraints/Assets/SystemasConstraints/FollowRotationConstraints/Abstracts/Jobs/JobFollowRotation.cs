using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.FollowRotationConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobFollowRotation : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<quaternion> initialConstraintsRotationsFromTargets;

		[ReadOnly]
		public NativeArray<quaternion> initialConstraintsRotationsFromParents;

		[ReadOnly]
		public NativeArray<float> weights;

		[ReadOnly]
		public NativeArray<quaternion> constraintParentsRotations;

		[ReadOnly]
		public NativeArray<quaternion> targetsRotations;

		[WriteOnly]
		public NativeArray<quaternion> followRotations;

		public void Execute(int i)
		{
			quaternion q = math.mul(targetsRotations[i], initialConstraintsRotationsFromTargets[i]);
			quaternion q2 = math.mul(constraintParentsRotations[i], initialConstraintsRotationsFromParents[i]);
			followRotations[i] = math.nlerp(q2, q, weights[i]);
		}
	}
}
