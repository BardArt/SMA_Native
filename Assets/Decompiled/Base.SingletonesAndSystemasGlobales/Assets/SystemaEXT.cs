using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets
{
	public static class SystemaEXT
	{
		public static int BatchCountONE(this int cantidadDeLoop)
		{
			return Mathf.Clamp(cantidadDeLoop + 1, 1, int.MaxValue);
		}

		public static int BatchCountSYNC(this int cantidadDeLoop)
		{
			if (cantidadDeLoop == 0)
			{
				return 1;
			}
			int processorCount = SystemInfo.processorCount;
			int num = ((cantidadDeLoop > processorCount) ? 1 : 0);
			return Mathf.Clamp(cantidadDeLoop / processorCount + num, 1, int.MaxValue);
		}

		public static int BatchCountASYNC(this int cantidadDeLoop)
		{
			if (cantidadDeLoop == 0)
			{
				return 1;
			}
			int num = SystemInfo.processorCount - 1;
			return Mathf.Clamp(cantidadDeLoop / num + 1, 1, int.MaxValue);
		}

		public static int BatchCountLIGHT(this int cantidadDeLoop)
		{
			if (cantidadDeLoop == 0)
			{
				return 1;
			}
			int num = Mathf.Clamp(SystemInfo.processorCount / 2, 1, int.MaxValue);
			return Mathf.Clamp(cantidadDeLoop / num + 1, 1, int.MaxValue);
		}

		public static int BatchCountSUPERLIGHT(this int cantidadDeLoop)
		{
			if (cantidadDeLoop == 0)
			{
				return 1;
			}
			int num = Mathf.Clamp(SystemInfo.processorCount / 4, 1, int.MaxValue);
			return Mathf.Clamp(cantidadDeLoop / num + 1, 1, int.MaxValue);
		}

		public static bool NearlyEqual(this float a, float b, float epsilon = float.Epsilon)
		{
			if (a == b)
			{
				return true;
			}
			float num = math.abs(a);
			float num2 = math.abs(b);
			float num3 = math.abs(a - b);
			if (a == 0f || b == 0f || num + num2 < 1.1754944E-38f)
			{
				return num3 < epsilon * 1.1754944E-38f;
			}
			return num3 / (num + num2) < epsilon;
		}

		public static bool NearlyEqual(this float4 a, float4 b, float epsilon = float.Epsilon)
		{
			if (a.x.NearlyEqual(b.x, epsilon) && a.y.NearlyEqual(b.y, epsilon) && a.z.NearlyEqual(b.z, epsilon))
			{
				return a.w.NearlyEqual(b.w, epsilon);
			}
			return false;
		}

		public static bool NearlyEqual(this float4x4 a, float4x4 b, float epsilon = float.Epsilon)
		{
			if (a.c0.NearlyEqual(b.c0, epsilon) && a.c1.NearlyEqual(b.c1, epsilon) && a.c2.NearlyEqual(b.c2, epsilon))
			{
				return a.c3.NearlyEqual(b.c3, epsilon);
			}
			return false;
		}

		public static bool AlmostEqual(this float a, float b, float tolerance = 1.1754944E-38f)
		{
			if (a == b)
			{
				return true;
			}
			return math.abs(a - b) < tolerance;
		}

		public static bool AlmostEqual(this float4 a, float4 b, float tolerance = 1.1754944E-38f)
		{
			if (a.x.AlmostEqual(b.x, tolerance) && a.y.AlmostEqual(b.y, tolerance) && a.z.AlmostEqual(b.z, tolerance))
			{
				return a.w.AlmostEqual(b.w, tolerance);
			}
			return false;
		}

		public static bool AlmostEqual(this float4x4 a, float4x4 b, float tolerance = 1.1754944E-38f)
		{
			if (a.c0.AlmostEqual(b.c0, tolerance) && a.c1.AlmostEqual(b.c1, tolerance) && a.c2.AlmostEqual(b.c2, tolerance))
			{
				return a.c3.AlmostEqual(b.c3, tolerance);
			}
			return false;
		}

		public static float3 Posicion(this float4x4 matrix)
		{
			return matrix.c3.xyz;
		}

		public static quaternion Rotacion(this float4x4 matrix)
		{
			quaternion quaternion = quaternion.LookRotationSafe(matrix.c2.xyz, matrix.c1.xyz);
			return new quaternion(quaternion.value.x, quaternion.value.y, quaternion.value.z, quaternion.value.w);
		}

		public static quaternion Rotacion(this NativeReference<float4x4> matrix)
		{
			float4x4 value = matrix.Value;
			quaternion quaternion = quaternion.LookRotationSafe(value.c2.xyz, value.c1.xyz);
			return new quaternion(quaternion.value.x, quaternion.value.y, quaternion.value.z, quaternion.value.w);
		}

		public static float3 Scale(this float4x4 matrix)
		{
			return new float3(math.length(matrix.c0), math.length(matrix.c1), math.length(matrix.c2));
		}

		public static float3 posicion(ref float4x4 matrix)
		{
			return matrix.c3.xyz;
		}

		public static quaternion rotacion(ref float4x4 matrix)
		{
			quaternion quaternion = quaternion.LookRotationSafe(matrix.c2.xyz, matrix.c1.xyz);
			return new quaternion(quaternion.value.x, quaternion.value.y, quaternion.value.z, quaternion.value.w);
		}

		public static float3 scale(ref float4x4 matrix)
		{
			return new float3(math.length(matrix.c0), math.length(matrix.c1), math.length(matrix.c2));
		}
	}
}
