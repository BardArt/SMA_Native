using System;
using System.Threading;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace Unity.Collections.Custom
{
	public struct NativeHashSetOldData
	{
		private unsafe byte* values;

		private unsafe byte* next;

		private unsafe byte* buckets;

		private int valueCapacity;

		private int bucketCapacityMask;

		private unsafe fixed byte padding[60];

		private unsafe fixed int firstFreeTLS[2048];

		private int allocatedIndexLength;

		private const int IntsPerCacheLine = 16;

		public int Capacity => valueCapacity;

		public unsafe int Length
		{
			get
			{
				int* ptr = (int*)next;
				int num = 0;
				fixed (int* ptr2 = firstFreeTLS)
				{
					for (int i = 0; i < 128; i++)
					{
						for (int num2 = ptr2[i * 16] - 1; num2 >= 0; num2 = ptr[num2] - 1)
						{
							num++;
						}
					}
				}
				return math.min(valueCapacity, allocatedIndexLength) - num;
			}
		}

		private static int DoubleCapacity(int capacity)
		{
			if (capacity != 0)
			{
				return capacity * 2;
			}
			return 1;
		}

		public unsafe static void AllocateHashSet<T>(int capacity, Allocator label, out NativeHashSetOldData* buffer) where T : struct
		{
			NativeHashSetOldData* ptr = (NativeHashSetOldData*)UnsafeUtility.Malloc(sizeof(NativeHashSetOldData), UnsafeUtility.AlignOf<NativeHashSetOldData>(), label);
			int num = math.ceilpow2(capacity * 2);
			ptr->valueCapacity = capacity;
			ptr->bucketCapacityMask = num - 1;
			int nextOffset;
			int bucketOffset;
			int num2 = CalculateDataSize<T>(capacity, num, out nextOffset, out bucketOffset);
			ptr->values = (byte*)UnsafeUtility.Malloc(num2, 64, label);
			ptr->next = ptr->values + nextOffset;
			ptr->buckets = ptr->values + bucketOffset;
			buffer = ptr;
		}

		public unsafe static void DeallocateHashSet(NativeHashSetOldData* data, Allocator allocator)
		{
			UnsafeUtility.Free(data->values, allocator);
			data->values = null;
			data->buckets = null;
			data->next = null;
			UnsafeUtility.Free(data, allocator);
		}

		public unsafe void Clear()
		{
			UnsafeUtility.MemClear(buckets, 4 * (bucketCapacityMask + 1));
			UnsafeUtility.MemClear(next, 4 * valueCapacity);
			fixed (int* destination = firstFreeTLS)
			{
				UnsafeUtility.MemClear(destination, 8192L);
			}
			allocatedIndexLength = 0;
		}

		public unsafe void GetValueArray<T>(NativeArray<T> result) where T : struct
		{
			int* ptr = (int*)buckets;
			int* ptr2 = (int*)next;
			int num = 0;
			for (int i = 0; i <= bucketCapacityMask; i++)
			{
				for (int num2 = ptr[i]; num2 > 0; num2 = ptr2[num2 - 1])
				{
					result[num] = UnsafeUtility.ReadArrayElement<T>(values, num2 - 1);
					num++;
				}
			}
		}

		public unsafe bool TryAdd<T>(ref T value, Allocator allocator) where T : struct, IEquatable<T>
		{
			if (Contains(ref value))
			{
				return false;
			}
			int num = FindFirstFreeIndex<T>(allocator);
			UnsafeUtility.WriteArrayElement(values, num, value);
			int* ptr = (int*)buckets;
			int* ptr2 = (int*)next;
			int num2 = value.GetHashCode() & bucketCapacityMask;
			ptr2[num] = ptr[num2];
			ptr[num2] = num + 1;
			return true;
		}

		public unsafe bool TryAddThreaded<T>(ref T value, int threadIndex) where T : IEquatable<T>
		{
			if (Contains(ref value))
			{
				return false;
			}
			fixed (int* ptr = firstFreeTLS)
			{
				int num = FindFreeIndexFromTLS(threadIndex);
				UnsafeUtility.WriteArrayElement(values, num, value);
				int* ptr2 = (int*)buckets;
				int num2 = value.GetHashCode() & bucketCapacityMask;
				int* ptr3 = (int*)next;
				if (Interlocked.CompareExchange(ref ptr2[num2], num + 1, 0) != 0)
				{
					do
					{
						ptr3[num] = ptr2[num2];
						if (Contains(ref value))
						{
							do
							{
								ptr3[num] = ptr[threadIndex * 16];
							}
							while (Interlocked.CompareExchange(ref ptr[threadIndex * 16], num + 1, ptr3[num]) != ptr3[num]);
							return false;
						}
					}
					while (Interlocked.CompareExchange(ref ptr2[num2], num + 1, ptr3[num]) != ptr3[num]);
				}
			}
			return true;
		}

		public unsafe bool Contains<T>(ref T value) where T : IEquatable<T>
		{
			if (allocatedIndexLength <= 0)
			{
				return false;
			}
			int* ptr = (int*)buckets;
			int* ptr2 = (int*)next;
			int num = value.GetHashCode() & bucketCapacityMask;
			int num2 = ptr[num] - 1;
			while (num2 >= 0 && num2 < valueCapacity)
			{
				if (UnsafeUtility.ReadArrayElement<T>(values, num2).Equals(value))
				{
					return true;
				}
				num2 = ptr2[num2] - 1;
			}
			return false;
		}

		public unsafe bool TryRemove<T>(T key) where T : struct, IEquatable<T>
		{
			int* ptr = (int*)buckets;
			int* ptr2 = (int*)next;
			int num = key.GetHashCode() & bucketCapacityMask;
			int num2 = ptr[num] - 1;
			int num3 = -1;
			while (num2 >= 0 && num2 < valueCapacity)
			{
				if (UnsafeUtility.ReadArrayElement<T>(values, num2).Equals(key))
				{
					if (num3 == -1)
					{
						ptr[num] = ptr2[num2];
					}
					else
					{
						ptr2[num3] = ptr2[num2];
					}
					fixed (int* ptr3 = firstFreeTLS)
					{
						ptr2[num2] = *ptr3;
						*ptr3 = num2 + 1;
					}
					return true;
				}
				num3 = num2;
				num2 = ptr2[num2] - 1;
			}
			return false;
		}

		private static int CalculateDataSize<T>(int capacity, int bucketCapacity, out int nextOffset, out int bucketOffset) where T : struct
		{
			nextOffset = UnsafeUtility.SizeOf<T>() * capacity + 64 - 1;
			nextOffset -= nextOffset % 64;
			bucketOffset = nextOffset + 4 * capacity + 64 - 1;
			bucketOffset -= bucketOffset % 64;
			return bucketOffset + 4 * bucketCapacity;
		}

		private unsafe int FindFirstFreeIndex<T>(Allocator allocator) where T : struct
		{
			int* ptr = (int*)next;
			int num2;
			fixed (int* ptr2 = firstFreeTLS)
			{
				if (allocatedIndexLength >= valueCapacity && *ptr2 == 0)
				{
					for (int i = 1; i < 128; i++)
					{
						int num = i * 16;
						if (ptr2[num] > 0)
						{
							num2 = ptr2[num] - 1;
							ptr2[num] = ptr[num2];
							ptr[num2] = 0;
							*ptr2 = num2 + 1;
							break;
						}
					}
					if (*ptr2 == 0)
					{
						GrowHashSet<T>(DoubleCapacity(valueCapacity), allocator);
					}
				}
				if (*ptr2 == 0)
				{
					num2 = allocatedIndexLength;
					allocatedIndexLength++;
				}
				else
				{
					num2 = *ptr2 - 1;
					*ptr2 = ptr[num2];
				}
				if (num2 < 0 || num2 >= valueCapacity)
				{
					throw new InvalidOperationException($"Internal HashSet error, values index: {num2} not in range of 0 and {valueCapacity}");
				}
			}
			return num2;
		}

		private unsafe int FindFreeIndexFromTLS(int threadIndex)
		{
			int* ptr = (int*)next;
			int num = threadIndex * 16;
			int num2;
			fixed (int* ptr2 = firstFreeTLS)
			{
				do
				{
					num2 = ptr2[num] - 1;
					if (num2 < 0)
					{
						Interlocked.Exchange(ref ptr2[num], -1);
						if (allocatedIndexLength < valueCapacity)
						{
							num2 = Interlocked.Add(ref allocatedIndexLength, 16) - 16;
							if (num2 < valueCapacity - 1)
							{
								int num3 = math.min(16, valueCapacity - num2) - 1;
								for (int i = 1; i < num3; i++)
								{
									ptr[num2 + i] = num2 + 1 + i + 1;
								}
								ptr[num2 + num3] = 0;
								ptr[num2] = 0;
								Interlocked.Exchange(ref ptr2[num], num2 + 1 + 1);
								return num2;
							}
							if (num2 == valueCapacity - 1)
							{
								Interlocked.Exchange(ref ptr2[num], 0);
								return num2;
							}
						}
						Interlocked.Exchange(ref ptr2[num], 0);
						bool flag = true;
						while (flag)
						{
							flag = false;
							for (int j = 1; j < 128; j++)
							{
								int num4 = (threadIndex + j) % 128 * 16;
								do
								{
									num2 = ptr2[num4] - 1;
								}
								while (num2 >= 0 && Interlocked.CompareExchange(ref ptr2[num4], ptr[num2], num2 + 1) != num2 + 1);
								if (num2 == -1)
								{
									flag = true;
								}
								else if (num2 >= 0)
								{
									ptr[num2] = 0;
									return num2;
								}
							}
						}
						throw new InvalidOperationException("HashSet has reached capacity, cannot add more.");
					}
					if (num2 > valueCapacity)
					{
						throw new InvalidOperationException($"nextPtr idx {num2} beyond capacity {valueCapacity}");
					}
				}
				while (Interlocked.CompareExchange(ref ptr2[threadIndex * 16], ptr[num2], num2 + 1) != num2 + 1);
				ptr[num2] = 0;
			}
			return num2;
		}

		private unsafe void GrowHashSet<T>(int newCapacity, Allocator allocator) where T : struct
		{
			int num = math.ceilpow2(newCapacity * 2);
			if (newCapacity == valueCapacity && num == bucketCapacityMask + 1)
			{
				return;
			}
			if (valueCapacity > newCapacity)
			{
				throw new ArgumentException("Shrinking a hashset is not supported");
			}
			int nextOffset;
			int bucketOffset;
			byte* ptr = (byte*)UnsafeUtility.Malloc(CalculateDataSize<T>(newCapacity, num, out nextOffset, out bucketOffset), 64, allocator);
			byte* ptr2 = ptr + nextOffset;
			byte* ptr3 = ptr + bucketOffset;
			UnsafeUtility.MemClear(ptr2, 4 * newCapacity);
			UnsafeUtility.MemCpy(ptr, values, UnsafeUtility.SizeOf<T>() * valueCapacity);
			UnsafeUtility.MemCpy(ptr2, next, 4 * valueCapacity);
			UnsafeUtility.MemClear(ptr3, 4 * num);
			int* ptr4 = (int*)buckets;
			int* ptr5 = (int*)ptr2;
			for (int i = 0; i <= bucketCapacityMask; i++)
			{
				int num2 = ptr4[i] - 1;
				while (num2 >= 0 && num2 < valueCapacity)
				{
					int num3 = UnsafeUtility.ReadArrayElement<T>(values, num2).GetHashCode() & (num - 1);
					ptr4[i] = ptr5[num2];
					ptr5[num2] = ((int*)ptr3)[num3];
					((int*)ptr3)[num3] = num2 + 1;
					num2 = ptr4[i] - 1;
				}
			}
			UnsafeUtility.Free(values, allocator);
			if (allocatedIndexLength > valueCapacity)
			{
				allocatedIndexLength = valueCapacity;
			}
			values = ptr;
			next = ptr2;
			buckets = ptr3;
			valueCapacity = newCapacity;
			bucketCapacityMask = num - 1;
		}
	}
}
