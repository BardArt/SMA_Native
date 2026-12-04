using System;
using UnityEngine;

public static class EXT__FloatEXT
{
	public static float ToEuler(this float angle)
	{
		return angle % 360f;
	}

	public static float ToAngle(this float angle)
	{
		float num = angle % 360f;
		if (num < 0f)
		{
			num = 360f + num;
		}
		return num;
	}

	public static float ToDirectionAngle(this float angle)
	{
		float num = angle.ToAngle();
		if (num > 180f)
		{
			num = 180f - (num - 180f);
		}
		return num;
	}

	public static float ToRectAngle(this float angle)
	{
		float num = angle.ToDirectionAngle();
		if (num > 90f)
		{
			num = 90f - (num - 90f);
		}
		return num;
	}

	public static float ToAnglePolarizado(this float angle)
	{
		float num = angle % 360f;
		if (num > 180f)
		{
			num -= 360f;
		}
		if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}

	public static float ToWeight(this float value)
	{
		float num = value % 1f;
		if (num == 0f)
		{
			if (value == 0f)
			{
				return 0f;
			}
			return 1f;
		}
		if (num < 0f)
		{
			num += 1f;
		}
		return num;
	}

	public static bool ProcPorSegundoV2(this float probabilidadPorSegundo, ref float m_lastTickChance, ref float m_lastProcTimeChance, float cooldown = 0f, float mod = 1f)
	{
		float num = (m_lastTickChance = Mathf.Clamp(probabilidadPorSegundo * mod, 0f, 100f));
		if (num >= 100f)
		{
			return true;
		}
		float value = Time.time - m_lastProcTimeChance;
		float num2 = ((cooldown < 1f) ? cooldown : 1f);
		if (Mathf.Clamp(value, 0f, num2) == num2)
		{
			m_lastTickChance = num * num2;
			m_lastProcTimeChance = Time.time;
		}
		else
		{
			m_lastTickChance *= Time.deltaTime;
		}
		if (m_lastTickChance >= 100f)
		{
			return true;
		}
		if (m_lastTickChance <= 0f)
		{
			return false;
		}
		float num3 = UnityEngine.Random.value * 100f;
		bool num4 = m_lastTickChance > num3;
		if (num4)
		{
			m_lastProcTimeChance = Time.time;
		}
		return num4;
	}

	public static bool ProcPorSegundo(this float probabilidadPorSegundo, float mod = 1f)
	{
		float num = Mathf.Clamp(probabilidadPorSegundo * mod, 0f, 100f);
		float a = num * Time.deltaTime;
		a = Mathf.Lerp(a, num, num / 100f);
		if (a >= 100f)
		{
			return true;
		}
		if (a <= 0f)
		{
			return false;
		}
		return a > UnityEngine.Random.value * 100f;
	}

	public static bool ProcMod(this float modificador, float mod = 1f)
	{
		float num = Mathf.Clamp01(modificador * mod);
		if (num >= 1f)
		{
			return true;
		}
		if (num <= 0f)
		{
			return false;
		}
		return num > UnityEngine.Random.value;
	}

	public static bool ProcPorcentaje(this float procentaje, float mod = 1f)
	{
		float num = Mathf.Clamp(procentaje * mod, 0f, 100f);
		if (num >= 100f)
		{
			return true;
		}
		if (num <= 0f)
		{
			return false;
		}
		return num > UnityEngine.Random.value * 100f;
	}

	public static float Random(this float valor, float rangeMod)
	{
		if (valor == 0f)
		{
			return 0f;
		}
		rangeMod = Mathf.Clamp01(rangeMod);
		if (rangeMod == 0f)
		{
			return valor;
		}
		float num = Mathf.Abs(valor * rangeMod);
		float num2 = UnityEngine.Random.Range(0f - num, num);
		return valor + num2;
	}

	public static float Inverse01(this float valord)
	{
		return 1f - Mathf.Clamp01(valord);
	}

	public static float Random01Range(this float valor, float rangeMod)
	{
		rangeMod = Mathf.Clamp01(rangeMod);
		valor = Mathf.Clamp01(valor);
		if (rangeMod == 0f)
		{
			return valor;
		}
		float minInclusive = valor - rangeMod;
		float maxInclusive = valor + rangeMod;
		return Mathf.Clamp01(UnityEngine.Random.Range(minInclusive, maxInclusive));
	}

	public static float Random01Lerp(this float valor, float rangeMod)
	{
		rangeMod = Mathf.Clamp01(rangeMod);
		valor = Mathf.Clamp01(valor);
		if (rangeMod == 0f)
		{
			return valor;
		}
		float minInclusive = Mathf.Lerp(valor, 0f, rangeMod);
		float maxInclusive = Mathf.Lerp(valor, 1f, rangeMod);
		return UnityEngine.Random.Range(minInclusive, maxInclusive);
	}

	public static float Random360(this float angle, float angleRange)
	{
		angleRange = angleRange.ToAngle();
		angle = angle.ToAngle();
		if (angleRange == 0f)
		{
			return angle;
		}
		return UnityEngine.Random.Range(angle - angleRange, angle + angleRange).ToAngle();
	}

	public static double Random(this double valor, float rangeMod)
	{
		if (valor == 0.0)
		{
			return 0.0;
		}
		rangeMod = Mathf.Clamp01(rangeMod);
		if (rangeMod == 0f)
		{
			return valor;
		}
		float num = (float)Math.Abs(valor * (double)rangeMod);
		float num2 = UnityEngine.Random.Range(0f - num, num);
		return valor + (double)num2;
	}
}
