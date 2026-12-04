using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCopyDataEnIndices<T> : IJob where T : struct
	{
		[ReadOnly]
		public NativeArray<T> data;

		[ReadOnly]
		public NativeArray<int> indices;

		[WriteOnly]
		public NativeArray<T> result;

		public void Execute()
		{
			for (int i = 0; i < indices.Length; i++)
			{
				result[i] = data[indices[i]];
			}
		}
	}
}
