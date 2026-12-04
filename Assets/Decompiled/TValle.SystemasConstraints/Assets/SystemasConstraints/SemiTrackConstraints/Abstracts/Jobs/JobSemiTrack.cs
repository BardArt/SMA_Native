using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobSemiTrack : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<quaternion> initialconstraintsRotationsFromParents;

		[ReadOnly]
		public NativeArray<float> weights;

		[ReadOnly]
		public NativeArray<quaternion> constraintParentsRotations;

		[ReadOnly]
		public NativeArray<quaternion> targetsRotations;

		[WriteOnly]
		public NativeArray<quaternion> semiTrackeds;

		public void Execute(int i)
		{
			quaternion a = math.nlerp(constraintParentsRotations[i], targetsRotations[i], weights[i]);
			semiTrackeds[i] = math.mul(a, initialconstraintsRotationsFromParents[i]);
		}
	}
}
