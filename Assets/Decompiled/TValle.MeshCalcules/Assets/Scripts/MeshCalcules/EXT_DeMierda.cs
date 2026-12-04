using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public static class EXT_DeMierda
	{
		[Obsolete("Usar Reinterpretar")]
		public static NativeArray<Vector3> CastToUnityEngine(this NativeArray<float3> nativarr, Allocator allocator)
		{
			NativeArray<Vector3> result = new NativeArray<Vector3>(nativarr.Length, allocator, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < nativarr.Length; i++)
			{
				result[i] = nativarr[i];
			}
			return result;
		}

		[Obsolete("Usar CopyFrom mas reinterpretar")]
		public static float4x4[] CastToMathematics(this Matrix4x4[] matrix)
		{
			float4x4[] array = new float4x4[matrix.Length];
			for (int i = 0; i < matrix.Length; i++)
			{
				array[i] = matrix[i];
			}
			return array;
		}

		[Obsolete("Usar CopyFrom mas reinterpretar")]
		public static float3[] CastToMathematics(this Vector3[] arr)
		{
			float3[] array = new float3[arr.Length];
			for (int i = 0; i < arr.Length; i++)
			{
				array[i] = arr[i];
			}
			return array;
		}
	}
}
