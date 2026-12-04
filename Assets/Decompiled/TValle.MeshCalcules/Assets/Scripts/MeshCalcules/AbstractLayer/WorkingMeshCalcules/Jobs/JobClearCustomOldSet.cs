using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.Custom;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile]
	[Obsolete]
	public struct JobClearCustomOldSet<TKey> : IJob where TKey : struct, IEquatable<TKey>
	{
		[WriteOnly]
		public NativeHashSetOld<TKey> target;

		public void Execute()
		{
			target.Clear();
		}
	}
}
