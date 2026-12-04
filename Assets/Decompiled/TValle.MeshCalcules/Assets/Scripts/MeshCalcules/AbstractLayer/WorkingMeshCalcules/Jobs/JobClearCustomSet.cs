using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile]
	public struct JobClearCustomSet<TKey> : IJob where TKey : unmanaged, IEquatable<TKey>
	{
		[WriteOnly]
		public NativeHashSet<TKey> target;

		public void Execute()
		{
			target.Clear();
		}
	}
}
