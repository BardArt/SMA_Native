using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobCopyDataArray<T> : IJobParallelFor where T : struct
	{
		[ReadOnly]
		public NativeArray<T> source;

		[WriteOnly]
		public NativeArray<T> target;

		public void Execute(int i)
		{
			target[i] = source[i];
		}
	}
}
