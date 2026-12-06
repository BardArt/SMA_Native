using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public static class UsuariosDeSystemaHandles
	{
		[Obsolete("No genera burst codigo en build", true)]
		public static JobHandle MoverArrayData_<T>(NativeArray<T> from, NativeArray<T> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false) where T : struct
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<float4> from, NativeArray<float4> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<float3> from, NativeArray<float3> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<int> from, NativeArray<int> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<EntityId> From, NativeArray<EntityId> To, NativeArray<int2> FromTo, int FromToCount, JobHandle DependsOn)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(From, To, FromToCount))
			{
				return DependsOn;
			}
			return UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(From, To, FromTo, FromToCount).Schedule(DependsOn);
		}

		public static JobHandle MoverArrayData(NativeArray<int3> from, NativeArray<int3> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<int4> from, NativeArray<int4> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<quaternion> from, NativeArray<quaternion> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<bool> from, NativeArray<bool> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<float4x4> from, NativeArray<float4x4> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<float> from, NativeArray<float> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<float2> from, NativeArray<float2> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverArrayData(NativeArray<bool3> from, NativeArray<bool3> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverArrayDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				dependsOn = IJobParallelForExtensions.Schedule(UsuariosDeSystemaHandlesSub.GetJobCopyDataArray(from, to), num, num.BatchCountSYNC(), dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveArrayDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		[Obsolete("No genera burst codigo en build", true)]
		public static JobHandle MoverMultiHashMapIndexKeyData_<TValue>(NativeParallelMultiHashMap<int, TValue> from, NativeParallelMultiHashMap<int, TValue> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false) where TValue : unmanaged
		{
			if (!UsuariosDeSystemaHandlesSub.MoverMultiHashMapIndexKeyDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				dependsOn = UsuariosDeSystemaHandlesSub.GetJobCopyDataMultiHashMap(from, to).Schedule(dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveMultiHashMapIndexKeyDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverMultiHashMapIndexKeyData(NativeParallelMultiHashMap<int, float3> from, NativeParallelMultiHashMap<int, float3> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverMultiHashMapIndexKeyDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				dependsOn = UsuariosDeSystemaHandlesSub.GetJobCopyDataMultiHashMap(from, to).Schedule(dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveMultiHashMapIndexKeyDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static JobHandle MoverMultiHashMapIndexKeyData(NativeParallelMultiHashMap<int, quaternion> from, NativeParallelMultiHashMap<int, quaternion> to, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
		{
			if (!UsuariosDeSystemaHandlesSub.MoverMultiHashMapIndexKeyDataIsValid(from, to, fromToCount))
			{
				return dependsOn;
			}
			if (copyOtherData)
			{
				dependsOn = UsuariosDeSystemaHandlesSub.GetJobCopyDataMultiHashMap(from, to).Schedule(dependsOn);
			}
			dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveMultiHashMapIndexKeyDataFromTo(from, to, formTo, fromToCount).Schedule(dependsOn);
			return dependsOn;
		}

		public static void MoverArrayData<T>(T[] from, T[] to, NativeArray<int2> formTo, int fromToCount, bool copyOtherData = false)
		{
			if (fromToCount == 0)
			{
				return;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.Length, to.Length);
				for (int i = 0; i < num; i++)
				{
					to[i] = from[i];
				}
			}
			for (int j = 0; j < fromToCount; j++)
			{
				int2 @int = formTo[j];
				to[@int.y] = from[@int.x];
			}
		}

		public static void MoverArrayData(TransformAccessArray from, TransformAccessArray to, NativeArray<int2> formTo, int fromToCount, bool copyOtherData = false)
		{
			if (fromToCount == 0)
			{
				return;
			}
			if (copyOtherData)
			{
				int num = Mathf.Min(from.length, to.length);
				for (int i = 0; i < num; i++)
				{
					to[i] = from[i];
				}
			}
			for (int j = 0; j < fromToCount; j++)
			{
				int2 @int = formTo[j];
				to[@int.y] = from[@int.x];
			}
		}

		public static int ObtenerInnerloopBatchCount(UsoDeProcesadores usoDeProcesadores, int arrayLength)
		{
			return usoDeProcesadores switch
			{
				UsoDeProcesadores.todos => arrayLength.BatchCountSYNC(), 
				UsoDeProcesadores.todosMenosUno => arrayLength.BatchCountASYNC(), 
				UsoDeProcesadores.laMitad => arrayLength.BatchCountLIGHT(), 
				UsoDeProcesadores.unCuarto => arrayLength.BatchCountSUPERLIGHT(), 
				UsoDeProcesadores.soloUno => arrayLength.BatchCountONE(), 
				_ => throw new ArgumentOutOfRangeException(usoDeProcesadores.ToString()), 
			};
		}
	}
}
