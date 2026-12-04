using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	public class FakeJobListInt : FakeJobList<int>
	{
		public FakeJobListInt(int capacity)
			: base(capacity)
		{
		}

		public override void Resize(int Capacity)
		{
			if (!m_itemsNative.IsCreated)
			{
				throw new InvalidOperationException();
			}
			NativeArray<int> target = new NativeArray<int>(Mathf.Max(base.capacity * 2, Capacity), Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			JobResizeArray<int> jobData = new JobResizeArray<int>
			{
				source = m_itemsNative,
				target = target
			};
			IJobParallelForExtensions.Schedule(jobData, m_itemsNative.Length, m_itemsNative.Length.BatchCountSYNC()).Complete();
			jobData.source.Dispose();
			m_itemsNative = jobData.target;
		}
	}
}
