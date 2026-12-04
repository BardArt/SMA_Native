using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobDampedTrack : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> forwardAxis;

		[ReadOnly]
		public NativeArray<float3> ownWorldPositions;

		[ReadOnly]
		public NativeArray<float3> targetWorldPositions;

		[ReadOnly]
		public NativeArray<quaternion> ownInitialLocalRotations;

		[ReadOnly]
		public NativeArray<quaternion> parentRotations;

		[WriteOnly]
		public NativeArray<quaternion> dampedTrack;

		public void Execute(int i)
		{
			float3 ownWorldPosition = ownWorldPositions[i];
			float3 targetWorldPosition = targetWorldPositions[i];
			quaternion ownInitialLocalRotation = ownInitialLocalRotations[i];
			quaternion parentRotation = parentRotations[i];
			float3 axisToPointWith = forwardAxis[i];
			dampedTrack[i] = DampedTrackRotation(ownWorldPosition, targetWorldPosition, ownInitialLocalRotation, parentRotation, axisToPointWith);
		}

		public static quaternion DampedTrackRotation(float3 ownWorldPosition, float3 targetWorldPosition, quaternion ownInitialLocalRotation, quaternion parentRotation, float3 axisToPointWith)
		{
			float3 v = axisToPointWith;
			v = math.mul(math.mul(parentRotation, ownInitialLocalRotation), v);
			v = math.normalizesafe(v);
			if (v.x * v.x + v.y * v.y + v.z * v.z == 0f)
			{
				v = axisToPointWith;
			}
			float3 x = targetWorldPosition - ownWorldPosition;
			x = math.normalizesafe(x);
			if (x.x * x.x + x.y * x.y + x.z * x.z == 0f)
			{
				x = v;
			}
			float3 x2 = math.cross(x, v);
			float y = math.dot(x, v);
			return math.mul(math.mul(math.inverse(quaternion.AxisAngle(angle: math.acos(math.max(-1f, math.min(1f, y))), axis: math.normalizesafe(x2))), parentRotation), ownInitialLocalRotation);
		}
	}
}
