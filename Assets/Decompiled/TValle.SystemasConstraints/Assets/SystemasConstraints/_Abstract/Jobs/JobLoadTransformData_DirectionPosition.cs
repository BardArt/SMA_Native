using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints._Abstract.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData_DirectionPosition : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> posiciones;

		[ReadOnly]
		public NativeArray<quaternion> rotaciones;

		[ReadOnly]
		public NativeArray<float3> direcciones;

		[WriteOnly]
		public NativeArray<float3> directionPositions;

		public void Execute(int i)
		{
			directionPositions[i] = posiciones[i] + math.mul(rotaciones[i], direcciones[i]);
		}
	}
}
