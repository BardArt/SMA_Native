using System;
using UnityEngine;

public static class Vector_EXT_
{
	public static Vector3 Dividir(this Vector3 vec, Vector3 otro)
	{
		float x = ((otro.x == 0f) ? 0f : (vec.x / otro.x));
		float y = ((otro.y == 0f) ? 0f : (vec.y / otro.y));
		float z = ((otro.z == 0f) ? 0f : (vec.z / otro.z));
		return new Vector3(x, y, z);
	}

	public static float Escala(this Vector3 vec)
	{
		float b = (Mathf.Abs(vec.x) + Mathf.Abs(vec.y) + Mathf.Abs(vec.z)) / 3f;
		return Mathf.Max(float.Epsilon, b);
	}

	public static float Middle(this Vector3 vec)
	{
		float num = vec.Min();
		float num2 = vec.Max();
		if (vec.x != num && vec.x != num2)
		{
			return vec.x;
		}
		if (vec.y != num && vec.y != num2)
		{
			return vec.y;
		}
		if (vec.z != num && vec.z != num2)
		{
			return vec.z;
		}
		return num;
	}

	public static float Min(this Vector3 vec)
	{
		if (vec.x <= vec.y && vec.x <= vec.z)
		{
			return vec.x;
		}
		if (vec.y <= vec.x && vec.y <= vec.z)
		{
			return vec.y;
		}
		if (vec.z <= vec.x && vec.z <= vec.y)
		{
			return vec.z;
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float Max(this Vector3 vec)
	{
		if (vec.x >= vec.y && vec.x >= vec.z)
		{
			return vec.x;
		}
		if (vec.y >= vec.x && vec.y >= vec.z)
		{
			return vec.y;
		}
		if (vec.z >= vec.x && vec.z >= vec.y)
		{
			return vec.z;
		}
		throw new ArgumentOutOfRangeException();
	}

	public static float Suma(this Vector3 vec)
	{
		return vec.x + vec.y + vec.z;
	}

	public static Vector3 Abs(this Vector3 vec)
	{
		return new Vector3(Mathf.Abs(vec.x), Mathf.Abs(vec.y), Mathf.Abs(vec.z));
	}

	public static Vector3 PolarizarAngulos(this Vector3 eu)
	{
		float num = eu.x % 360f;
		float num2 = eu.y % 360f;
		float num3 = eu.z % 360f;
		num = ((num > 180f) ? (num - 360f) : num);
		num2 = ((num2 > 180f) ? (num2 - 360f) : num2);
		num3 = ((num3 > 180f) ? (num3 - 360f) : num3);
		return new Vector3(num, num2, num3);
	}

	public static Vector3 SetMagnitud(this Vector3 vec, Vector3 copi, float t)
	{
		if (vec.sqrMagnitude == copi.sqrMagnitude)
		{
			return vec;
		}
		float magnitude = copi.magnitude;
		float magnitude2 = vec.magnitude;
		return vec.normalized * Mathf.Lerp(magnitude2, magnitude, t);
	}

	public static Vector3 SetMagnitud(this Vector3 vec, Vector3 copiMag)
	{
		if (vec.sqrMagnitude == copiMag.sqrMagnitude)
		{
			return vec;
		}
		return vec.normalized * copiMag.magnitude;
	}

	public static Vector3 SetMagnitud(this Vector3 vec, float magnitude)
	{
		if (vec.sqrMagnitude == magnitude * magnitude)
		{
			return vec;
		}
		return vec.normalized * magnitude;
	}

	public static Vector3 AddMagnitud(this Vector3 vec, float adding)
	{
		if (adding == 0f)
		{
			return vec;
		}
		float num = vec.magnitude + adding;
		return vec.normalized * num;
	}

	public static Vector3 ModMagnitud(this Vector3 vec, float mod)
	{
		if (mod == 0f)
		{
			return Vector3.zero;
		}
		float num = vec.magnitude * mod;
		return vec.normalized * num;
	}

	public static Vector3 ClampMagnitud(this Vector3 vec, float min, float max)
	{
		return vec.normalized * Mathf.Clamp(vec.magnitude, min, max);
	}

	public static Vector3 ClampMagnitudDisminutionReturn(this Vector3 vec, float max, float inPower)
	{
		float magnitude = vec.magnitude;
		if (magnitude <= max)
		{
			return vec;
		}
		float num = (max / magnitude).InPow(inPower);
		Vector3 vector = vec.normalized * max;
		return vector + (vec - vector) * num;
	}

	public static bool EnCono(this Vector3 posicion, Vector3 puntoDeCono, Vector3 directionDeCono, float maxAngle, out float modAngle, out float modDistance, float maxDistance = float.PositiveInfinity)
	{
		Vector3 to = posicion - puntoDeCono;
		if (to.sqrMagnitude > maxDistance * maxDistance)
		{
			modDistance = (modAngle = 0f);
			return false;
		}
		float num = Vector3.Angle(directionDeCono, to);
		if (num <= maxAngle)
		{
			modAngle = Mathf.InverseLerp(maxAngle, 0f, num);
			modDistance = Mathf.InverseLerp(maxDistance, 0f, to.magnitude);
			return true;
		}
		modDistance = (modAngle = 0f);
		return false;
	}

	public static bool EnRadius(this Vector3 posicion, Vector3 punto, float radius, out float modDistance)
	{
		Vector3 vector = posicion - punto;
		if (vector.sqrMagnitude > radius * radius)
		{
			modDistance = 0f;
			return false;
		}
		modDistance = Mathf.InverseLerp(radius, 0f, vector.magnitude);
		return true;
	}

	public static void ScaleAround(this Transform target, Vector3 pivot, Vector3 newScale)
	{
		if (newScale == Vector3.zero)
		{
			target.localScale = Vector3.zero;
			target.localPosition = pivot;
		}
		Vector3 vector = target.localPosition - pivot;
		float num = 0f;
		Vector3 localScale = target.localScale;
		if (newScale != Vector3.zero)
		{
			num = newScale.x * newScale.y * newScale.z / localScale.x * localScale.y * localScale.z;
		}
		Vector3 localPosition = pivot + vector * num;
		target.localScale = newScale;
		target.localPosition = localPosition;
	}

	public static bool EnCono(this Vector3 posicion, Vector3 punto, Vector3 direction, float maxAngle, float maxDistance = float.PositiveInfinity)
	{
		float modAngle;
		float modDistance;
		return posicion.EnCono(punto, direction, maxAngle, out modAngle, out modDistance, maxDistance);
	}

	public static bool EnRadius(this Vector3 posicion, Vector3 punto, float radius)
	{
		float modDistance;
		return posicion.EnRadius(punto, radius, out modDistance);
	}
}
