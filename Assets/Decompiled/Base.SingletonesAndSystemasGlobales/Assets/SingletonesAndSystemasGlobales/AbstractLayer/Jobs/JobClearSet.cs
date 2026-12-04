using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobClearSet<T> : IJob where T : unmanaged, IEquatable<T>
	{
		[WriteOnly]
		public NativeParallelHashSet<T> set;

		public void Execute()
		{
			set.Clear();
		}
	}
}
