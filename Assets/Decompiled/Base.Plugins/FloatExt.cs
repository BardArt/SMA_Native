using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class FloatExt
{
	public const float FLT_MIN_NORMAL = 1.1754944E-38f;

	public static string Serialized(this float value)
	{
		return value.ToString("R", CultureInfo.InvariantCulture);
	}

	public static float DeserializedAsFloat(this string value, float fallback = 0f)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return fallback;
		}
		if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return fallback;
	}

	public static bool IsCorrupted(this string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		float result;
		return !float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
	}

	public static bool AlmostEquals(this float a, float b, float tolerance = 1.1754944E-38f)
	{
		if (a == b)
		{
			return true;
		}
		return Mathf.Abs(a - b) < tolerance;
	}

	public static float Promedio(this float a, float b)
	{
		return (a + b) / 2f;
	}

	public static float Promedio(this float a, float b, float c)
	{
		return (a + b + c) / 3f;
	}

	public static float Promedio(this IReadOnlyList<float> valores)
	{
		if (valores.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		int count = valores.Count;
		for (int i = 0; i < count; i++)
		{
			num += valores[i];
		}
		return num / (float)count;
	}

	public static float PromedioNormalizado(this float a, float b)
	{
		float num = a + b;
		if (num == 0f)
		{
			return 0f;
		}
		return a * (a / num) + b * (b / num);
	}

	public static float PromedioNormalizado(this float a, float b, float c)
	{
		float num = a + b + c;
		if (num == 0f)
		{
			return 0f;
		}
		return a * (a / num) + b * (b / num) + c * (c / num);
	}

	public static float PromedioNormalizado(this IReadOnlyList<float> valores)
	{
		if (valores.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		int count = valores.Count;
		for (int i = 0; i < count; i++)
		{
			num += valores[i];
		}
		if (num == 0f)
		{
			return 0f;
		}
		float num2 = 0f;
		for (int j = 0; j < count; j++)
		{
			float num3 = valores[j];
			num2 += num3 * (num3 / num);
		}
		return num2;
	}

	public static float ZeroOrGreater(this float v)
	{
		if (v <= 0f)
		{
			return 0f;
		}
		return v;
	}

	public static double OutPow(this double x, double p)
	{
		if (x <= 0.0)
		{
			return 0.0;
		}
		if (x >= 1.0)
		{
			return 1.0;
		}
		if (p == 1.0)
		{
			return x;
		}
		return 1.0 - Math.Pow(1.0 - x, p);
	}

	public static float OutPowPercentage(this float percentage, float p)
	{
		return (percentage / 100f).OutPow(p) * 100f;
	}

	public static float InPowPercentage(this float percentage, float p)
	{
		return (percentage / 100f).InPow(p) * 100f;
	}

	public static float OutPow(this float x, float p)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (p == 1f)
		{
			return x;
		}
		return 1f - Mathf.Pow(1f - x, p);
	}

	public static double InPow(this double x, double p)
	{
		if (x <= 0.0)
		{
			return 0.0;
		}
		if (x >= 1.0)
		{
			return 1.0;
		}
		if (p == 1.0)
		{
			return x;
		}
		return Math.Pow(x, p);
	}

	public static float InPow(this float x, float p)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (p == 1f)
		{
			return x;
		}
		return Mathf.Pow(x, p);
	}

	[Obsolete("no es claro el uso y ademas es limitado")]
	public static float InPow(this float x, float p, float start)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x <= start)
		{
			return x;
		}
		if (start <= 0f)
		{
			return x.InPow(p);
		}
		float x2 = Mathf.InverseLerp(start, 1f, x);
		return Mathf.Lerp(start, 1f, x2.InPow(p));
	}

	[Obsolete("no es claro el uso y ademas es limitado")]
	public static float OutPow(this float x, float p, float end)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x >= end)
		{
			return x;
		}
		if (end >= 1f)
		{
			return x.OutPow(p);
		}
		float x2 = Mathf.InverseLerp(0f, end, x);
		return Mathf.Lerp(0f, end, x2.OutPow(p));
	}

	private static float _outPow(float x, float p, float start, float end)
	{
		float x2 = Mathf.InverseLerp(start, end, x);
		return Mathf.Lerp(start, end, x2.OutPow(p));
	}

	private static float _inPow(this float x, float p, float start, float end)
	{
		float x2 = Mathf.InverseLerp(start, end, x);
		return Mathf.Lerp(start, end, x2.InPow(p));
	}

	public static float InOutPow(this float x, float p, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x < middle)
		{
			return x._inPow(p, 0f, middle);
		}
		if (x > middle)
		{
			return _outPow(x, p, middle, 1f);
		}
		return x;
	}

	public static float OutInPow(this float x, float p, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x > middle)
		{
			return x._inPow(p, middle, 1f);
		}
		if (x < middle)
		{
			return _outPow(x, p, 0f, middle);
		}
		return x;
	}

	public static float OutInPowInverted(this float x, float p, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x > middle)
		{
			return _outPow(x, p, middle, 1f);
		}
		if (x < middle)
		{
			return x._inPow(p, 0f, middle);
		}
		return x;
	}

	public static float InInOutOutPow(this float x, float beforeInPow, float afterOutPow, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x < middle)
		{
			return x._inPow(beforeInPow, 0f, middle);
		}
		if (x > middle)
		{
			return _outPow(x, afterOutPow, middle, 1f);
		}
		return x;
	}

	public static float InInOutOutPowInverted(this float x, float beforeOutPow, float afterInPow, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x < middle)
		{
			return _outPow(x, beforeOutPow, 0f, middle);
		}
		if (x > middle)
		{
			return x._inPow(afterInPow, middle, 1f);
		}
		return x;
	}

	public static float InInPow(this float x, float beforeInPow, float afterInPow, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		float a = x._inPow(beforeInPow, 0f, 1f);
		float b = x._inPow(afterInPow, 0f, 1f);
		float t = MathfExtension.InverseLerpConMedio(0f, middle, 1f, x);
		return Mathf.Lerp(a, b, t);
	}

	[Obsolete("toca hacerlo igual q ininpow ", true)]
	public static float OutOutPow(this float x, float power)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x < 0.5f)
		{
			return _outPow(x, power, 0f, 0.5f);
		}
		if (x > 0.5f)
		{
			return _outPow(x, power, 0.5f, 1f);
		}
		return x;
	}

	public static float InOutPow(this float x, float power)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x < 0.5f)
		{
			return x._inPow(power, 0f, 0.5f);
		}
		if (x > 0.5f)
		{
			return _outPow(x, power, 0.5f, 1f);
		}
		return x;
	}

	public static float OutInPow(this float x, float inPow, float outPow, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x > middle)
		{
			return x._inPow(inPow, middle, 1f);
		}
		if (x < middle)
		{
			return _outPow(x, outPow, 0f, middle);
		}
		return x;
	}

	public static float OutInPowInverted(this float x, float inPow, float outPow, float middle)
	{
		if (x <= 0f)
		{
			return 0f;
		}
		if (x >= 1f)
		{
			return 1f;
		}
		if (x > middle)
		{
			return _outPow(x, outPow, middle, 1f);
		}
		if (x < middle)
		{
			return x._inPow(inPow, 0f, middle);
		}
		return x;
	}

	public static float OutInPow01(this float x, float min, float max, float inPow, float outPow, float middle)
	{
		float middle2 = Mathf.InverseLerp(min, max, middle);
		float t = x.OutInPow(inPow, outPow, middle2);
		return Mathf.Lerp(min, max, t);
	}

	public static float OutInPow01Clamped(this float x, float minClamp, float maxClamp, float inPow, float outPow, float middle)
	{
		float x2 = Mathf.InverseLerp(minClamp, maxClamp, x);
		float middle2 = Mathf.InverseLerp(minClamp, maxClamp, middle);
		float t = x2.OutInPow(inPow, outPow, middle2);
		return Mathf.Lerp(minClamp, maxClamp, t);
	}

	public static float NormalizeToRange(this float val, float a, float b, float A, float B)
	{
		if (val <= a)
		{
			return A;
		}
		if (val >= b)
		{
			return B;
		}
		float num = (val - a) / (b - a);
		float num2 = B - A;
		return num * num2 + A;
	}

	[Obsolete]
	public static float ClampToAngle(this float val)
	{
		if (val > 360f)
		{
			return 360f;
		}
		if (val < -360f)
		{
			return -360f;
		}
		return val;
	}

	[Obsolete]
	public static float ClampToAnglePositive(this float val)
	{
		if (val > 360f)
		{
			return 360f;
		}
		if (val < -360f)
		{
			return 360f;
		}
		if (val < 0f)
		{
			return val * -1f;
		}
		return val;
	}

	[Obsolete]
	public static float ClampToAngle180Positive(this float val)
	{
		if (val > 180f)
		{
			return 180f;
		}
		if (val < -180f)
		{
			return 180f;
		}
		if (val < 0f)
		{
			return val * -1f;
		}
		return val;
	}
}
