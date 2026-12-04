using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Jobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts.Job
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobDualQuaternion : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<quaternion> constraintsInitialLocalRotations;

		[ReadOnly]
		public NativeArray<quaternion> targetsInitialLocalRotations;

		[ReadOnly]
		public NativeArray<quaternion> initialsRotationsFromConsrtaints01;

		[ReadOnly]
		public NativeArray<quaternion> initialsRotationsFromConsrtaints02;

		[ReadOnly]
		public NativeArray<float2> weights;

		[ReadOnly]
		public NativeArray<float3> forwardAxis;

		[ReadOnly]
		public NativeArray<float3> constraintsPositions;

		[ReadOnly]
		public NativeArray<float3> targetsPositions;

		[ReadOnly]
		public NativeArray<quaternion> constraintsRotation;

		[ReadOnly]
		public NativeArray<quaternion> targetsRotation;

		[ReadOnly]
		public NativeArray<quaternion> constraintsParentsRotations;

		[ReadOnly]
		public NativeArray<quaternion> targetsParentsRotations;

		[WriteOnly]
		public NativeArray<quaternion> rotations01;

		[WriteOnly]
		public NativeArray<quaternion> rotations02;

		public void Execute(int i)
		{
			float3 @float = constraintsPositions[i];
			float3 float2 = targetsPositions[i];
			quaternion parentRotation = constraintsParentsRotations[i];
			quaternion parentRotation2 = targetsParentsRotations[i];
			quaternion ownInitialLocalRotation = constraintsInitialLocalRotations[i];
			quaternion ownInitialLocalRotation2 = targetsInitialLocalRotations[i];
			quaternion quaternion = constraintsRotation[i];
			quaternion quaternion2 = targetsRotation[i];
			quaternion b = initialsRotationsFromConsrtaints01[i];
			quaternion b2 = initialsRotationsFromConsrtaints02[i];
			float2 float3 = weights[i];
			float3 float4 = forwardAxis[i];
			float3 targetWorldPosition = @float + math.mul(quaternion, float4);
			float3 targetWorldPosition2 = float2 + math.mul(quaternion2, float4);
			quaternion quaternion3 = JobDampedTrack.DampedTrackRotation(@float, targetWorldPosition, ownInitialLocalRotation, parentRotation, float4);
			quaternion q = JobDampedTrack.DampedTrackRotation(float2, targetWorldPosition2, ownInitialLocalRotation2, parentRotation2, float4);
			quaternion quaternion4 = math.mul(quaternion, math.mul(math.inverse(q), quaternion2));
			rotations01[i] = math.mul(math.nlerp(quaternion3, quaternion4, float3.x), b);
			rotations02[i] = math.mul(math.nlerp(quaternion4, quaternion3, float3.y), b2);
		}
	}
}
