using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobSetVectorMagnitudes : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float> magnitudes;

		public NativeArray<float3> vectores;

		public void Execute(int i)
		{
			float3 @float = math.normalize(vectores[i]);
			vectores[i] = @float * magnitudes[i];
		}
	}
}
