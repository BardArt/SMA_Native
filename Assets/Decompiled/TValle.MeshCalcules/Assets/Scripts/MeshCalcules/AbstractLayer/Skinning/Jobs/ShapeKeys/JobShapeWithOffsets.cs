using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobShapeWithOffsets : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly toShape;

		[ReadOnly]
		public NativeArray<float3> offsets;

		[WriteOnly]
		public NativeArray<float3> shaped;

		public void Execute(int i)
		{
			shaped[i] = toShape[i] + offsets[i];
		}
	}
}
