using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobNormalizeNormalsOfVertex : IJobParallelFor
	{
		public NativeArray<float3> vertexNormals;

		public void Execute(int i)
		{
			vertexNormals[i] = math.normalize(vertexNormals[i]);
		}
	}
}
