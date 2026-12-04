using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobMoveArrayDataFromTo<T> : IJob where T : struct
	{
		[ReadOnly]
		public int fromToCount;

		[ReadOnly]
		public NativeArray<int2> fromTo;

		[ReadOnly]
		public NativeArray<T> from;

		[WriteOnly]
		public NativeArray<T> to;

		public void Execute()
		{
			for (int i = 0; i < fromToCount; i++)
			{
				int2 @int = fromTo[i];
				to[@int.y] = from[@int.x];
			}
		}
	}
}
