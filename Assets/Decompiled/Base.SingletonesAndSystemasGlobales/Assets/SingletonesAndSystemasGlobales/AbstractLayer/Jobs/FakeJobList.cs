using System;
using Unity.Collections;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs
{
	public abstract class FakeJobList<T> : IDisposable where T : struct
	{
		protected NativeReference<int> m_countNative;

		protected NativeArray<T> m_itemsNative;

		public bool IsCreated => m_itemsNative.IsCreated;

		public int capacity => m_itemsNative.Length;

		public int Count => m_countNative.Value;

		public FakeJobList(int capacity)
		{
			m_countNative = new NativeReference<int>(Allocator.Persistent);
			m_itemsNative = new NativeArray<T>(capacity, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}

		public NativeReference<int> GetNativeCount()
		{
			return m_countNative;
		}

		public NativeArray<T> GetNativeItems()
		{
			return m_itemsNative;
		}

		public void Add(T item)
		{
			try
			{
				int value = m_countNative.Value;
				m_itemsNative[value] = item;
				m_countNative.Value = value + 1;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Clear()
		{
			m_countNative.Value = 0;
		}

		public abstract void Resize(int Capacity);

		public void Dispose()
		{
			m_countNative.Dispose();
			m_itemsNative.Dispose();
		}
	}
}
