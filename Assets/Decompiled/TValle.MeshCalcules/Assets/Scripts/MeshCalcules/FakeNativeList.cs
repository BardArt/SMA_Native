using System;
using Unity.Collections;

namespace Assets.Scripts.MeshCalcules
{
	public struct FakeNativeList<T> : IDisposable where T : struct
	{
		public NativeArray<T> items;

		public NativeReference<int> count;

		[Obsolete("", true)]
		public NativeArray<int> countNative;

		public int Capacity => items.Length;

		public int Count
		{
			get
			{
				return count.Value;
			}
			private set
			{
				count.Value = value;
			}
		}

		public void Init(int capacidad, Allocator allocator)
		{
			items = new NativeArray<T>(capacidad, allocator, NativeArrayOptions.UninitializedMemory);
			count = new NativeReference<int>(allocator);
			Clear();
		}

		public void Clear()
		{
			Count = 0;
		}

		public void Dispose()
		{
			items.Dispose();
			count.Dispose();
		}
	}
}
