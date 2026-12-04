using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobCopyDataMultiHashMap<TKey, TValue> : IJob where TKey : unmanaged, IEquatable<TKey> where TValue : unmanaged
	{
		[ReadOnly]
		public NativeParallelMultiHashMap<TKey, TValue> source;

		public NativeParallelMultiHashMap<TKey, TValue> target;

		public void Execute()
		{
			NativeArray<TKey> keyArray = source.GetKeyArray(Allocator.Temp);
			target.Clear();
			for (int i = 0; i < keyArray.Length; i++)
			{
				TKey key = keyArray[i];
				if (source.TryGetFirstValue(key, out var item, out var it))
				{
					do
					{
						target.Add(key, item);
					}
					while (source.TryGetNextValue(out item, ref it));
				}
			}
		}
	}
}
