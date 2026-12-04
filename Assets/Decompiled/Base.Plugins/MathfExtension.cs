using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public static class MathfExtension
{
	public static float DiminishingReturnAdd(float value, float maxValue, float power)
	{
		if (maxValue < 0f)
		{
			throw new InvalidCastException();
		}
		value = ((value < 0f) ? 0f : value);
		float num = InverseLerpUnclamped(0f, maxValue, value);
		float value2 = 1f - Mathf.Exp((0f - num) * power);
		return Lerp(0f, maxValue, value2);
	}

	public static float DiminishingReturnMul(float mod, float minMod, float maxMod, float power, int stacks)
	{
		if (stacks <= 0)
		{
			throw new ArgumentOutOfRangeException("stacks");
		}
		if (stacks == 1)
		{
			return DiminishingReturnMul(mod, minMod, maxMod, power);
		}
		return Mathf.Pow(DiminishingReturnMul(mod, minMod, maxMod, power), 1f / (float)stacks);
	}

	public static float DiminishingReturnMul(float mod, float minMod, float maxMod, float power)
	{
		if (minMod > 1f || minMod <= 0f)
		{
			throw new InvalidCastException();
		}
		if (maxMod < 1f)
		{
			throw new InvalidCastException();
		}
		mod = ((mod <= 0f) ? 1f : mod);
		bool num = mod < 1f;
		float num2 = (num ? InverseLerpUnclamped(1f, 1f / minMod, 1f / mod) : InverseLerpUnclamped(1f, maxMod, mod));
		float value = 1f - Mathf.Exp((0f - num2) * power);
		if (!num)
		{
			return Lerp(1f, maxMod, value);
		}
		return 1f / Lerp(1f, 1f / minMod, value);
	}

	public static float DiminishingReturnAdd(float value, float minValue, float maxValue, float power)
	{
		if (minValue > 0f)
		{
			throw new InvalidCastException();
		}
		if (maxValue < 0f)
		{
			throw new InvalidCastException();
		}
		bool num = value < 0f;
		float num2 = InverseLerpUnclampedAlMedio(minValue, 0f, maxValue, value);
		float value2 = 1f - Mathf.Exp((0f - num2) * power);
		if (!num)
		{
			return Lerp(0f, maxValue, value2);
		}
		return Lerp(0f, minValue, value2);
	}

	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTimeIncreasing, float smoothTimeDecreasing)
	{
		return Mathf.SmoothDamp(current, target, ref currentVelocity, (current < target) ? smoothTimeIncreasing : smoothTimeDecreasing);
	}

	public static float Max(float a, float b, float c, float d)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, d)));
	}

	public static float Max(float a, float b, float c, float d, float e)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, e))));
	}

	public static float Max(float a, float b, float c, float d, float e, float f, float g)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, Mathf.Max(e, Mathf.Max(f, g))))));
	}

	public static int Max(int a, int b, int c, int d)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, d)));
	}

	public static int Max(int a, int b, int c, int d, int e)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, e))));
	}

	public static int Max(int a, int b, int c, int d, int e, int f, int g)
	{
		return Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, Mathf.Max(e, Mathf.Max(f, g))))));
	}

	public static void Normalizar(ref float a, ref float b, ref float c, ref float d)
	{
		a = Mathf.Clamp01(a);
		b = Mathf.Clamp01(b);
		c = Mathf.Clamp01(c);
		d = Mathf.Clamp01(d);
		float num = a + b + c + d;
		if (num == 0f)
		{
			a = 0.25f;
			b = 0.25f;
			c = 0.25f;
			d = 0.25f;
		}
		else
		{
			a /= num;
			b /= num;
			c /= num;
			d /= num;
		}
	}

	public static float ExagerarWeigths(this IReadOnlyList<float> weigths, ref float[] resultMods, float power)
	{
		if (resultMods == null || resultMods.Length != weigths.Count)
		{
			resultMods = weigths.ToArray();
		}
		float num = float.MinValue;
		for (int i = 0; i < weigths.Count; i++)
		{
			float num2 = Mathf.Clamp01(weigths[i]);
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (num == 0f)
		{
			for (int j = 0; j < resultMods.Length; j++)
			{
				resultMods[j] = 1f;
			}
			return 0f;
		}
		for (int k = 0; k < weigths.Count; k++)
		{
			float num3 = Mathf.Clamp01(weigths[k]);
			float num4 = num3;
			num4 /= num;
			num4 = num4.InPow(power);
			num4 *= num;
			if (num3 > 0f)
			{
				num4 /= num3;
				resultMods[k] = num4;
			}
			else
			{
				resultMods[k] = 1f;
			}
		}
		return num;
	}

	public static float ExagerarWeigths(ref float a, ref float b, ref float c, ref float d, float power)
	{
		a = Mathf.Clamp01(a);
		b = Mathf.Clamp01(b);
		c = Mathf.Clamp01(c);
		d = Mathf.Clamp01(d);
		float num = Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, d)));
		if (num == 0f)
		{
			return 0f;
		}
		a /= num;
		b /= num;
		c /= num;
		d /= num;
		a = a.InPow(power);
		b = b.InPow(power);
		c = c.InPow(power);
		d = d.InPow(power);
		a *= num;
		b *= num;
		c *= num;
		d *= num;
		return num;
	}

	public static void ExagerarWeigths(ref float a, ref float b, ref float c, ref float d, ref float e, float power)
	{
		a = Mathf.Clamp01(a);
		b = Mathf.Clamp01(b);
		c = Mathf.Clamp01(c);
		d = Mathf.Clamp01(d);
		e = Mathf.Clamp01(e);
		float num = Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, e))));
		if (num != 0f)
		{
			a /= num;
			b /= num;
			c /= num;
			d /= num;
			e /= num;
			a = a.InPow(power);
			b = b.InPow(power);
			c = c.InPow(power);
			d = d.InPow(power);
			e = e.InPow(power);
			a *= num;
			b *= num;
			c *= num;
			d *= num;
			e *= num;
		}
	}

	public static void ExagerarWeigths(ref float a, ref float b, ref float c, ref float d, ref float e, ref float f, ref float g, float power)
	{
		a = Mathf.Clamp01(a);
		b = Mathf.Clamp01(b);
		c = Mathf.Clamp01(c);
		d = Mathf.Clamp01(d);
		e = Mathf.Clamp01(e);
		f = Mathf.Clamp01(f);
		g = Mathf.Clamp01(g);
		float num = Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, Mathf.Max(d, Mathf.Max(e, Mathf.Max(f, g))))));
		if (num != 0f)
		{
			a /= num;
			b /= num;
			c /= num;
			d /= num;
			e /= num;
			f /= num;
			g /= num;
			a = a.InPow(power);
			b = b.InPow(power);
			c = c.InPow(power);
			d = d.InPow(power);
			e = e.InPow(power);
			f = f.InPow(power);
			g = g.InPow(power);
			a *= num;
			b *= num;
			c *= num;
			d *= num;
			e *= num;
			f *= num;
			g *= num;
		}
	}

	public static bool EnRango(float testValue, float bound1, float bound2)
	{
		if (testValue >= Mathf.Min(bound1, bound2))
		{
			return testValue <= Mathf.Max(bound1, bound2);
		}
		return false;
	}

	public static bool EnRangoMinimo(float testValue, float bound1, float bound2)
	{
		return testValue >= Mathf.Min(bound1, bound2);
	}

	public static Vector3 RandomLocalDirection(float minAngle, float maxAngle)
	{
		float value = minAngle.ToDirectionAngle();
		float value2 = maxAngle.ToDirectionAngle();
		float value3 = minAngle.ToRectAngle();
		float value4 = maxAngle.ToRectAngle();
		float t = Mathf.InverseLerp(0f, 180f, value);
		float t2 = Mathf.InverseLerp(0f, 180f, value2);
		t = LerpConMedio(1f, 0f, -1f, t);
		t2 = LerpConMedio(1f, 0f, -1f, t2);
		float minInclusive = Mathf.InverseLerp(0f, 90f, value3);
		float maxInclusive = Mathf.InverseLerp(0f, 90f, value4);
		return new Vector3(UnityEngine.Random.Range(minInclusive, maxInclusive) * RandomPolarizacion(), UnityEngine.Random.Range(minInclusive, maxInclusive) * RandomPolarizacion(), UnityEngine.Random.Range(t, t2));
	}

	public static float RandomPolarizacion()
	{
		if (!(UnityEngine.Random.value > 0.5f))
		{
			return 1f;
		}
		return -1f;
	}

	public static float ModularClamp(float val, float min, float max, float rangemin = -180f, float rangemax = 180f)
	{
		float num = Mathf.Abs(rangemax - rangemin);
		if ((val %= num) < 0f)
		{
			val += num;
		}
		return Mathf.Clamp(val + Mathf.Min(rangemin, rangemax), min, max);
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		float num = (min + max) * 0.5f - 180f;
		float num2 = Mathf.FloorToInt((angle - num) / 360f) * 360;
		min += num2;
		max += num2;
		return Mathf.Clamp(angle, min, max);
	}

	public static float ClampAngle2(float angle, float min, float max)
	{
		return ClampAngle(angle, min, max) % 360f;
	}

	public static float InverseLerp(Vector3 a, Vector3 b, Vector3 value)
	{
		Vector3 vector = b - a;
		return Vector3.Dot(value - a, vector) / Vector3.Dot(vector, vector);
	}

	public static float MoveTowardsSmoothEnd(float current, float target, float maxDelta, float smoothEnd_OutPower)
	{
		float value = 1f - Mathf.InverseLerp(0f, current, target);
		value = Mathf.Clamp(value, 0.0001f, float.MaxValue);
		value = value.OutPow(smoothEnd_OutPower);
		return Mathf.MoveTowards(current, target, maxDelta * value);
	}

	public static bool Approximately(Vector3 a, Vector3 b, float epsilonSq = 0.0001f)
	{
		return Vector3.SqrMagnitude(a - b) <= epsilonSq;
	}

	public static bool Approximately(Quaternion a, Quaternion b, float range = 0f)
	{
		return Quaternion.Dot(a, b) >= 1f - range;
	}

	public static bool Approximately(float a, float b, float epsilon = float.Epsilon)
	{
		return a.AlmostEqualV2(b, epsilon);
	}

	public static bool AlmostEqual(Vector2 v1, Vector2 v2, float precision = 0.001f)
	{
		float num = v1.x - v2.x;
		if (((num < 0f) ? (num * -1f) : num) > precision)
		{
			return false;
		}
		float num2 = v1.y - v2.y;
		if (((num2 < 0f) ? (num2 * -1f) : num2) > precision)
		{
			return false;
		}
		return true;
	}

	public static bool AlmostEqualV2(this float a, float b, float epsilon = float.Epsilon)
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

	public static bool AlmostEqual(Vector3 v1, Vector3 v2, float precision = 0.001f)
	{
		float num = v1.x - v2.x;
		if (((num < 0f) ? (num * -1f) : num) > precision)
		{
			return false;
		}
		float num2 = v1.y - v2.y;
		if (((num2 < 0f) ? (num2 * -1f) : num2) > precision)
		{
			return false;
		}
		float num3 = v1.z - v2.z;
		if (((num3 < 0f) ? (num3 * -1f) : num3) > precision)
		{
			return false;
		}
		return true;
	}

	public static bool AlmostEqual(ref Vector3 v1, ref Vector3 v2, float precision)
	{
		float num = v1.x - v2.x;
		if (((num < 0f) ? (num * -1f) : num) > precision)
		{
			return false;
		}
		float num2 = v1.y - v2.y;
		if (((num2 < 0f) ? (num2 * -1f) : num2) > precision)
		{
			return false;
		}
		float num3 = v1.z - v2.z;
		if (((num3 < 0f) ? (num3 * -1f) : num3) > precision)
		{
			return false;
		}
		return true;
	}

	public static bool AlmostEqual(Quaternion q1, Quaternion q2, float maxAngleDegrees = 0.1f)
	{
		float num = Mathf.Cos(maxAngleDegrees * (MathF.PI / 180f) * 0.5f);
		return Mathf.Abs(Quaternion.Dot(q1, q2)) >= num;
	}

	public static bool AlmostEqual(float v1, float v2, float precision)
	{
		float num = v1 - v2;
		if (((num < 0f) ? (num * -1f) : num) > precision)
		{
			return false;
		}
		return true;
	}

	public static void NormalizarWeighted(this IList<float> floats)
	{
		float num = 0f;
		for (int i = 0; i < floats.Count; i++)
		{
			num += floats[i];
		}
		if (num != 0f)
		{
			for (int j = 0; j < floats.Count; j++)
			{
				float num2 = floats[j];
				floats[j] = num2 / num * num2;
			}
		}
	}

	public static float Clamp01(float value, float min, float max)
	{
		if (value < min || value < 0f)
		{
			return 0f;
		}
		if (value > max || value > 1f)
		{
			return 1f;
		}
		float middle = (min + max) / 2f;
		return InverseLerpConMedio(min, middle, max, value);
	}

	public static float MoveTowardsAngleSmooth(float current, float target, float maxDelta, float smoothFrom, float outPow)
	{
		float b = Mathf.InverseLerp(0f, smoothFrom, Mathf.Abs(current - target)).OutPow(outPow);
		b = Mathf.Max(0.001f, b);
		return Mathf.MoveTowardsAngle(current, target, b * maxDelta);
	}

	public static float LerpMinToMax(float valueToMin, float valueToMax, float min, float max, float outPower, float currentValue)
	{
		float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
		x = x.OutPow(outPower);
		return Mathf.Lerp(min, max, x);
	}

	public static float LerpMinToMaxAlMedio(float valueToMin, float valueToMedio, float valueToMax, float min, float medio, float max, float outPower, float inPower, float currentValue)
	{
		float x = InverseLerpConMedio(valueToMin, valueToMedio, valueToMax, currentValue);
		x = x.OutPow(outPower);
		x = x.InPow(inPower);
		return LerpConMedio(min, medio, max, x);
	}

	public static float LerpMinToMax(float valueToMin, float valueToMax, float min, float max, float outPower, float inPower, float currentValue)
	{
		float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
		x = x.OutPow(outPower);
		x = x.InPow(inPower);
		return Mathf.Lerp(min, max, x);
	}

	public static Quaternion SlerpConMedio(Quaternion a, Quaternion middle, Quaternion b, float t, float outPow1 = 1f, float outPow2 = 1f)
	{
		t = Mathf.Clamp01(t);
		if (t == 0.5f)
		{
			return middle;
		}
		if (t > 0.5f)
		{
			return Quaternion.Slerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t.OutPow(outPow2)));
		}
		if (t < 0.5f)
		{
			return Quaternion.Slerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t.OutPow(outPow1)));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static Vector3 LerpConMedio(Vector3 a, Vector3 middle, Vector3 b, float t, float outPow1 = 1f, float outPow2 = 1f)
	{
		t = Mathf.Clamp01(t);
		if (t == 0.5f)
		{
			return middle;
		}
		if (t > 0.5f)
		{
			return Vector3.Lerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t.OutPow(outPow2)));
		}
		if (t < 0.5f)
		{
			return Vector3.Lerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t.OutPow(outPow1)));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static Color LerpConMedio(Color a, Color middle, Color b, float t, float outPow1 = 1f, float outPow2 = 1f)
	{
		t = Mathf.Clamp01(t);
		if (t == 0.5f)
		{
			return middle;
		}
		if (t > 0.5f)
		{
			return Color.Lerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t.OutPow(outPow2)));
		}
		if (t < 0.5f)
		{
			return Color.Lerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t.OutPow(outPow1)));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static Vector3 SlerpConMedio(Vector3 a, Vector3 middle, Vector3 b, float t, float outPow1 = 1f, float outPow2 = 1f)
	{
		t = Mathf.Clamp01(t);
		if (t == 0.5f)
		{
			return middle;
		}
		if (t > 0.5f)
		{
			return Vector3.Slerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t.OutPow(outPow2)));
		}
		if (t < 0.5f)
		{
			return Vector3.Slerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t.OutPow(outPow1)));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float LerpConMedio(float _0, float _33, float _66, float _100, float t)
	{
		t = Mathf.Clamp01(t);
		if (t >= 2f / 3f)
		{
			return Mathf.Lerp(_66, _100, Mathf.InverseLerp(2f / 3f, 1f, t));
		}
		if (t < 2f / 3f && t > 1f / 3f)
		{
			return Mathf.Lerp(_33, _66, Mathf.InverseLerp(1f / 3f, 2f / 3f, t));
		}
		if (t <= 1f / 3f)
		{
			return Mathf.Lerp(_0, _33, Mathf.InverseLerp(0f, 1f / 3f, t));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float LerpConMedio(float a, float middle, float b, float t)
	{
		t = Mathf.Clamp01(t);
		if (t == 0.5f)
		{
			return middle;
		}
		if (t > 0.5f)
		{
			return Mathf.Lerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t));
		}
		if (t < 0.5f)
		{
			return Mathf.Lerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t));
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float MultiLerp(float t, params (float value, float innerT)[] sortedPuntos)
	{
		MultiLerp_GetStartEnd(t, 0f, out var start, out var end, out var innerT, sortedPuntos);
		return Mathf.Lerp(start, end, innerT);
	}

	public static Vector3 MultiLerp(float t, params (Vector3 punto, float innerT)[] sortedPuntos)
	{
		MultiLerp_GetStartEnd(t, Vector3.zero, out var start, out var end, out var innerT, sortedPuntos);
		return Vector3.Lerp(start, end, innerT);
	}

	public static Vector3 MultiSlerp(float t, params (Vector3 punto, float innerT)[] sortedPuntos)
	{
		MultiLerp_GetStartEnd(t, Vector3.zero, out var start, out var end, out var innerT, sortedPuntos);
		return Vector3.Slerp(start, end, innerT);
	}

	public static Quaternion MultiSlerp(float t, params (Quaternion punto, float innerT)[] sortedPuntos)
	{
		MultiLerp_GetStartEnd(t, Quaternion.identity, out var start, out var end, out var innerT, sortedPuntos);
		return Quaternion.Slerp(start, end, innerT);
	}

	private static void MultiLerp_GetStartEnd<T>(float t, T defaultValue, out T start, out T end, out float innerT, params (T punto, float innerT)[] sorted)
	{
		t = Mathf.Clamp01(t);
		if (sorted.Length == 0)
		{
			start = defaultValue;
			end = defaultValue;
			innerT = 0f;
			return;
		}
		if (sorted.Length == 1)
		{
			start = sorted[0].punto;
			end = sorted[0].punto;
			innerT = 0f;
			return;
		}
		if (sorted[0].innerT != 0f)
		{
			Debug.LogError("puntos no estar hechos correctamente");
		}
		if (sorted[^1].innerT != 1f)
		{
			Debug.LogError("puntos no estar hechos correctamente");
		}
		int num = -1;
		int num2 = -1;
		if (sorted.Length == 2)
		{
			num = 0;
			num2 = 1;
		}
		else
		{
			(T, float) tuple = sorted[0];
			for (int i = 1; i < sorted.Length; i++)
			{
				(T, float) tuple2 = sorted[i];
				if (t >= tuple.Item2 && t <= tuple2.Item2)
				{
					num = i - 1;
					num2 = i;
					break;
				}
				tuple = tuple2;
			}
		}
		(T, float) tuple3 = sorted[num];
		(T, float) tuple4 = sorted[num2];
		innerT = Mathf.InverseLerp(tuple3.Item2, tuple4.Item2, t);
		(start, _) = tuple3;
		(end, _) = tuple4;
	}

	public static float LerpPolarizadoDeDespalzamiento(float min, float middle, float max, float modPolarizado, bool invertir = false)
	{
		if (modPolarizado == 0f)
		{
			return middle;
		}
		if (invertir)
		{
			modPolarizado *= -1f;
			float num = min;
			min = max;
			max = num;
		}
		if (modPolarizado < 0f)
		{
			float t = Mathf.Clamp01(Mathf.Abs(modPolarizado));
			return Mathf.Lerp(middle, 0f - min, t);
		}
		float t2 = Mathf.Clamp01(modPolarizado);
		return Mathf.Lerp(middle, max, t2);
	}

	public static float LerpPolarizado(float min, float middle, float max, float modPolarizado, bool invertir = false)
	{
		if (modPolarizado == 0f)
		{
			return middle;
		}
		if (invertir)
		{
			modPolarizado *= -1f;
			int num = ((!(min < 0f)) ? 1 : (-1));
			int num2 = ((!(max < 0f)) ? 1 : (-1));
			float num3 = Mathf.Abs(min);
			min = Mathf.Abs(max) * (float)num;
			max = num3 * (float)num2;
		}
		if (modPolarizado < 0f)
		{
			float t = Mathf.Clamp01(Mathf.Abs(modPolarizado));
			return Mathf.Lerp(middle, min, t);
		}
		float t2 = Mathf.Clamp01(modPolarizado);
		return Mathf.Lerp(middle, max, t2);
	}

	public static float LerpPolarizado(float min, float middle, float max, float modPolarizado, float modPolarizadoPost)
	{
		float a = LerpPolarizado(min, middle, max, modPolarizado);
		if (modPolarizadoPost < 0f)
		{
			float t = Mathf.Clamp01(Mathf.Abs(modPolarizadoPost));
			return Mathf.Lerp(a, min, t);
		}
		float t2 = Mathf.Clamp01(modPolarizadoPost);
		return Mathf.Lerp(a, max, t2);
	}

	public static Vector3 LerpPolarizado(Vector3 min, Vector3 middle, Vector3 max, float modPolarizado)
	{
		if (modPolarizado == 0f)
		{
			return middle;
		}
		if (modPolarizado < 0f)
		{
			float t = Mathf.Clamp01(Mathf.Abs(modPolarizado));
			return Vector3.Lerp(middle, min, t);
		}
		float t2 = Mathf.Clamp01(modPolarizado);
		return Vector3.Lerp(middle, max, t2);
	}

	public static double Lerp(double from, double to, double value)
	{
		if (value < 0.0)
		{
			return from;
		}
		if (value > 1.0)
		{
			return to;
		}
		return (to - from) * value + from;
	}

	public static float Lerp(float from, float to, float value)
	{
		if (value < 0f)
		{
			return from;
		}
		if (value > 1f)
		{
			return to;
		}
		return (to - from) * value + from;
	}

	public static float LerpUnclamped(float from, float to, float value)
	{
		return (1f - value) * from + value * to;
	}

	public static double Clamp01(double value)
	{
		if (value > 1.0)
		{
			return 1.0;
		}
		if (value < 0.0)
		{
			return 0.0;
		}
		return value;
	}

	public static double InverseLerp(double from, double to, double value)
	{
		if (from < to)
		{
			if (value < from)
			{
				return 0.0;
			}
			if (value > to)
			{
				return 1.0;
			}
		}
		else
		{
			if (value < to)
			{
				return 1.0;
			}
			if (value > from)
			{
				return 0.0;
			}
		}
		return (value - from) / (to - from);
	}

	public static float InverseLerp(float from, float to, float value)
	{
		if (from < to)
		{
			if (value < from)
			{
				return 0f;
			}
			if (value > to)
			{
				return 1f;
			}
		}
		else
		{
			if (value < to)
			{
				return 1f;
			}
			if (value > from)
			{
				return 0f;
			}
		}
		return (value - from) / (to - from);
	}

	public static float InverseLerpPolarizado(float min, float middle, float max, float value)
	{
		if (value > middle)
		{
			return Mathf.InverseLerp(middle, max, value);
		}
		if (value < middle)
		{
			return 0f - Mathf.InverseLerp(middle, min, value);
		}
		return 0f;
	}

	public static float InverseLerpConMedio(float min, float middle, float max, float value)
	{
		bool num = min > max;
		if (num)
		{
			float num2 = min;
			min = max;
			max = num2;
		}
		float num3 = ((value > middle) ? Mathf.Lerp(0.5f, 1f, Mathf.InverseLerp(middle, max, value)) : ((!(value < middle)) ? 0.5f : Mathf.Lerp(0f, 0.5f, Mathf.InverseLerp(min, middle, value))));
		if (num)
		{
			num3 = 1f - num3;
		}
		return num3;
	}

	public static float InverseLerpConMedio(float _0, float _33, float _66, float _100, float value)
	{
		bool num = _0 > _100;
		if (num)
		{
			float num2 = _0;
			float num3 = _33;
			float num4 = _66;
			_0 = _100;
			_33 = num4;
			_66 = num3;
			_100 = num2;
		}
		if (_0 > _100)
		{
			throw new InvalidOperationException();
		}
		float num5;
		if (value >= _66)
		{
			num5 = Mathf.Lerp(2f / 3f, 1f, Mathf.InverseLerp(_66, _100, value));
		}
		else if (value < _66 && value > _33)
		{
			num5 = Mathf.Lerp(1f / 3f, 2f / 3f, Mathf.InverseLerp(_33, _66, value));
		}
		else
		{
			if (!(value <= _33))
			{
				throw new ArgumentOutOfRangeException();
			}
			num5 = Mathf.Lerp(0f, 1f / 3f, Mathf.InverseLerp(_0, _33, value));
		}
		if (num)
		{
			num5 = 1f - num5;
		}
		return num5;
	}

	public static float InverseLerpAlMedio(float min, float middle, float max, float value)
	{
		if (middle == value)
		{
			return 1f;
		}
		if (value > middle)
		{
			return 1f - Mathf.InverseLerp(middle, max, value);
		}
		if (value < middle)
		{
			return Mathf.InverseLerp(min, middle, value);
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float InverseLerpUnclampedAlMedio(float min, float middle, float max, float value)
	{
		if (middle == value)
		{
			return 0f;
		}
		if (value > middle)
		{
			return InverseLerpUnclamped(middle, max, value);
		}
		if (value < middle)
		{
			return InverseLerpUnclamped(middle, min, value);
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float InverseLerpUnclamped(float a, float b, float value)
	{
		if (a == b)
		{
			return 0f;
		}
		return (value - a) / (b - a);
	}

	public static float SmoothStep(float from, float to, float value)
	{
		if (value < 0f)
		{
			return from;
		}
		if (value > 1f)
		{
			return to;
		}
		value = value * value * (3f - 2f * value);
		return (1f - value) * from + value * to;
	}

	public static float SmoothStepUnclamped(float from, float to, float value)
	{
		value = value * value * (3f - 2f * value);
		return (1f - value) * from + value * to;
	}

	public static float SuperLerp(float from, float to, float from2, float to2, float value)
	{
		if (from2 < to2)
		{
			if (value < from2)
			{
				value = from2;
			}
			else if (value > to2)
			{
				value = to2;
			}
		}
		else if (value < to2)
		{
			value = to2;
		}
		else if (value > from2)
		{
			value = from2;
		}
		return (to - from) * ((value - from2) / (to2 - from2)) + from;
	}

	public static float SuperLerpUnclamped(float from, float to, float from2, float to2, float value)
	{
		return (to - from) * ((value - from2) / (to2 - from2)) + from;
	}

	public static Color ColorLerp(Color c1, Color c2, float value)
	{
		if (value > 1f)
		{
			return c2;
		}
		if (value < 0f)
		{
			return c1;
		}
		return new Color(c1.r + (c2.r - c1.r) * value, c1.g + (c2.g - c1.g) * value, c1.b + (c2.b - c1.b) * value, c1.a + (c2.a - c1.a) * value);
	}

	public static Vector2 Vector2Lerp(Vector2 v1, Vector2 v2, float value)
	{
		if (value > 1f)
		{
			return v2;
		}
		if (value < 0f)
		{
			return v1;
		}
		return new Vector2(v1.x + (v2.x - v1.x) * value, v1.y + (v2.y - v1.y) * value);
	}

	public static Vector3 Vector3Lerp(Vector3 v1, Vector3 v2, float value)
	{
		if (value > 1f)
		{
			return v2;
		}
		if (value < 0f)
		{
			return v1;
		}
		return new Vector3(v1.x + (v2.x - v1.x) * value, v1.y + (v2.y - v1.y) * value, v1.z + (v2.z - v1.z) * value);
	}

	public static Vector4 Vector4Lerp(Vector4 v1, Vector4 v2, float value)
	{
		if (value > 1f)
		{
			return v2;
		}
		if (value < 0f)
		{
			return v1;
		}
		return new Vector4(v1.x + (v2.x - v1.x) * value, v1.y + (v2.y - v1.y) * value, v1.z + (v2.z - v1.z) * value, v1.w + (v2.w - v1.w) * value);
	}
}
