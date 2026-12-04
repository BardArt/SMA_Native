using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAddIndicesCustomToSet : IJob
	{
		[ReadOnly]
		public NativeArray<int> indices;

		[WriteOnly]
		public NativeHashSet<int> set;

		public void Execute()
		{
			for (int i = 0; i < indices.Length; i++)
			{
				set.Add(indices[i]);
			}
		}
	}
}
