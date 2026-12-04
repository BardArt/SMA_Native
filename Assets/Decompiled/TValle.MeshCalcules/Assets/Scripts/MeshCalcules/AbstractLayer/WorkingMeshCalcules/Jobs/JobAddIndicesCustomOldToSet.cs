using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.Custom;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	[Obsolete]
	public struct JobAddIndicesCustomOldToSet : IJob
	{
		[ReadOnly]
		public NativeArray<int> indices;

		[WriteOnly]
		public NativeHashSetOld<int> set;

		public void Execute()
		{
			for (int i = 0; i < indices.Length; i++)
			{
				set.TryAdd(indices[i]);
			}
		}
	}
}
