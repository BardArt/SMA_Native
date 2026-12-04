using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobBlendDirections : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> directions;

		[ReadOnly]
		public NativeArray<float4x4> blendMatrices;

		[WriteOnly]
		public NativeArray<float3> blendedDirections;

		public void Execute(int i)
		{
			blendedDirections[i] = math.rotate(blendMatrices[i], directions[i]);
		}
	}
}
