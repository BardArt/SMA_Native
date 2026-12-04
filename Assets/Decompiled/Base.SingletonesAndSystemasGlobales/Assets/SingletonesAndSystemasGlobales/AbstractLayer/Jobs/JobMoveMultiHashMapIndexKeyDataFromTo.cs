using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobMoveMultiHashMapIndexKeyDataFromTo<TValue> : IJob where TValue : unmanaged
	{
		[ReadOnly]
		public int fromToCount;

		[ReadOnly]
		public NativeArray<int2> fromTo;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, TValue> from;

		public NativeParallelMultiHashMap<int, TValue> to;

		public void Execute()
		{
			for (int i = 0; i < fromToCount; i++)
			{
				int2 @int = fromTo[i];
				if (from.TryGetFirstValue(@int.x, out var item, out var it))
				{
					NativeList<TValue> nativeList = new NativeList<TValue>(Allocator.Temp);
					do
					{
						nativeList.Add(in item);
					}
					while (from.TryGetNextValue(out item, ref it));
					to.Remove(@int.y);
					for (int j = 0; j < nativeList.Length; j++)
					{
						to.Add(@int.y, nativeList[j]);
					}
				}
			}
		}
	}
}
