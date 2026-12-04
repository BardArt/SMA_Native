using System;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Collections.Custom
{
	[NativeContainer]
	[Obsolete("", true)]
	public struct NativeHashSetOld<T> : IDisposable where T : struct, IEquatable<T>
	{
		[NativeContainer]
		[NativeContainerIsAtomicWriteOnly]
		public struct Concurrent
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe NativeHashSetOldData* buffer;

			[NativeSetThreadIndex]
			public int threadIndex;

			public unsafe int Capacity => buffer->Capacity;

			public unsafe bool TryAdd(T value)
			{
				return buffer->TryAddThreaded(ref value, threadIndex);
			}
		}

		[NativeDisableUnsafePtrRestriction]
		private unsafe NativeHashSetOldData* buffer;

		private Allocator allocator;

		public unsafe int Capacity => buffer->Capacity;

		public unsafe int Length => buffer->Length;

		public unsafe bool IsCreated => buffer != null;

		public unsafe NativeHashSetOld(int capacity, Allocator allocator)
		{
			NativeHashSetOldData.AllocateHashSet<T>(capacity, allocator, out buffer);
			this.allocator = allocator;
			Clear();
		}

		public unsafe void Dispose()
		{
			NativeHashSetOldData.DeallocateHashSet(buffer, allocator);
			buffer = null;
		}

		public unsafe void Clear()
		{
			buffer->Clear();
		}

		public unsafe Concurrent ToConcurrent()
		{
			Concurrent result = default(Concurrent);
			result.threadIndex = 0;
			result.buffer = buffer;
			return result;
		}

		public unsafe bool TryAdd(T value)
		{
			return buffer->TryAdd(ref value, allocator);
		}

		public unsafe bool TryRemove(T value)
		{
			return buffer->TryRemove(value);
		}

		public unsafe bool Contains(T value)
		{
			return buffer->Contains(ref value);
		}

		public unsafe NativeArray<T> GetValueArray(Allocator allocator)
		{
			NativeArray<T> result = new NativeArray<T>(Length, allocator, NativeArrayOptions.UninitializedMemory);
			buffer->GetValueArray(result);
			return result;
		}
	}
}
