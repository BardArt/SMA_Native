using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobResetUsingOffsetNormalsWeights : IJob
	{
		[ReadOnly]
		public NativeReference<int> count;

		[ReadOnly]
		public NativeArray<int> indices;

		[WriteOnly]
		public NativeArray<float> normalOffSetWeights;

		public void Execute()
		{
			int value = count.Value;
			for (int i = 0; i < value; i++)
			{
				int index = indices[i];
				normalOffSetWeights[index] = 1f;
			}
		}
	}
}
