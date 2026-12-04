using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobMultNormalsByBoneWeights : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float> mainBoneWeights;

		public NativeArray<float3> vertexNormals;

		public void Execute(int i)
		{
			vertexNormals[i] *= mainBoneWeights[i];
		}
	}
}
