using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobResetUsingNormals : IJob
	{
		[ReadOnly]
		public NativeReference<int> count;

		[ReadOnly]
		public NativeArray<int> indices;

		[WriteOnly]
		public NativeArray<float3> normalesWorking;

		public void Execute()
		{
			int value = count.Value;
			for (int i = 0; i < value; i++)
			{
				int index = indices[i];
				normalesWorking[index] = default(float3);
			}
		}
	}
}
