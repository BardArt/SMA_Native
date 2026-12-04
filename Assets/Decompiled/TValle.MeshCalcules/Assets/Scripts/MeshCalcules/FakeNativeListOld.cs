using System;
using Unity.Collections;

namespace Assets.Scripts.MeshCalcules
{
	public struct FakeNativeListOld<T> : IDisposable where T : struct
	{
		public NativeArray<T> items;

		public NativeArray<int> countNative;

		public int Capacity => items.Length;

		public int Count
		{
			get
			{
				return countNative[0];
			}
			private set
			{
				countNative[0] = value;
			}
		}

		public void Init(int capacidad, Allocator allocator)
		{
			items = new NativeArray<T>(capacidad, allocator, NativeArrayOptions.UninitializedMemory);
			countNative = new NativeArray<int>(1, allocator, NativeArrayOptions.UninitializedMemory);
			Clear();
		}

		public void Clear()
		{
			Count = 0;
		}

		public void Dispose()
		{
			items.Dispose();
			countNative.Dispose();
		}
	}
}
