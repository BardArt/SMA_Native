using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public static class UsuariosDeSystemaHandlesSub
	{
		public static bool MoverArrayDataIsValid<T>(NativeArray<T> from, NativeArray<T> to, int fromToCount) where T : struct
		{
			if (fromToCount == 0)
			{
				return false;
			}
			if (from == to)
			{
				Debug.LogError("No se puede mover data del mismo array");
				return false;
			}
			return true;
		}

		public static JobMoveArrayDataFromTo<T> GetJobMoveArrayDataFromTo<T>(NativeArray<T> from, NativeArray<T> to, NativeArray<int2> formTo, int fromToCount) where T : struct
		{
			return new JobMoveArrayDataFromTo<T>
			{
				from = from,
				to = to,
				fromTo = formTo,
				fromToCount = fromToCount
			};
		}

		public static JobCopyDataArray<T> GetJobCopyDataArray<T>(NativeArray<T> from, NativeArray<T> to) where T : struct
		{
			return new JobCopyDataArray<T>
			{
				source = from,
				target = to
			};
		}

		public static bool MoverMultiHashMapIndexKeyDataIsValid<TValue>(NativeParallelMultiHashMap<int, TValue> from, NativeParallelMultiHashMap<int, TValue> to, int fromToCount) where TValue : unmanaged
		{
			if (fromToCount == 0)
			{
				return false;
			}
			if (from.GetHashCode() == to.GetHashCode())
			{
				Debug.LogError("No se puede mover data del mismo array");
				return false;
			}
			return true;
		}

		public static JobCopyDataMultiHashMap<int, TValue> GetJobCopyDataMultiHashMap<TValue>(NativeParallelMultiHashMap<int, TValue> from, NativeParallelMultiHashMap<int, TValue> to) where TValue : unmanaged
		{
			return new JobCopyDataMultiHashMap<int, TValue>
			{
				source = from,
				target = to
			};
		}

		public static JobMoveMultiHashMapIndexKeyDataFromTo<TValue> GetJobMoveMultiHashMapIndexKeyDataFromTo<TValue>(NativeParallelMultiHashMap<int, TValue> from, NativeParallelMultiHashMap<int, TValue> to, NativeArray<int2> formTo, int fromToCount) where TValue : unmanaged
		{
			return new JobMoveMultiHashMapIndexKeyDataFromTo<TValue>
			{
				from = from,
				to = to,
				fromTo = formTo,
				fromToCount = fromToCount
			};
		}
	}
}
