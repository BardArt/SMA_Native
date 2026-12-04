using System;
using UnityEngine;

namespace Assets
{
	public static class ___EXTHue
	{
		public static Hue InterpretarHue(this float mod)
		{
			mod = Mathf.Lerp(0f, 360f, mod);
			if (mod <= 15f)
			{
				return Hue.rojo;
			}
			if (mod > 15f && mod <= 45f)
			{
				return Hue.naranja;
			}
			if (mod > 45f && mod <= 75f)
			{
				return Hue.amarillo;
			}
			if (mod > 75f && mod <= 105f)
			{
				return Hue.chartreuse;
			}
			if (mod > 105f && mod <= 135f)
			{
				return Hue.verde;
			}
			if (mod > 135f && mod <= 165f)
			{
				return Hue.acuamarino;
			}
			if (mod > 165f && mod <= 195f)
			{
				return Hue.aquaBlue;
			}
			if (mod > 195f && mod <= 225f)
			{
				return Hue.cobalt;
			}
			if (mod > 225f && mod <= 255f)
			{
				return Hue.azul;
			}
			if (mod > 255f && mod <= 285f)
			{
				return Hue.violeta;
			}
			if (mod > 285f && mod <= 315f)
			{
				return Hue.morado;
			}
			if (mod > 315f && mod <= 345f)
			{
				return Hue.magenta;
			}
			if (mod > 345f)
			{
				return Hue.rojo;
			}
			throw new ArgumentOutOfRangeException();
		}

		public static float InterpretarHue_Inverse(this Hue hue)
		{
			return hue switch
			{
				Hue.rojo => 0f, 
				Hue.naranja => 1f / 12f, 
				Hue.amarillo => 1f / 6f, 
				Hue.chartreuse => 0.25f, 
				Hue.verde => 1f / 3f, 
				Hue.acuamarino => 5f / 12f, 
				Hue.aquaBlue => 0.5f, 
				Hue.cobalt => 7f / 12f, 
				Hue.azul => 2f / 3f, 
				Hue.violeta => 0.75f, 
				Hue.morado => 5f / 6f, 
				Hue.magenta => 11f / 12f, 
				_ => throw new ArgumentOutOfRangeException(hue.ToString()), 
			};
		}

		public static Hue MasCercaAbajo(this float hueValue, out float distance)
		{
			int num = typeof(Hue).MinEnumValue();
			int result = typeof(Hue).MaxEnumValue();
			Hue hue = hueValue.InterpretarHue();
			if (hue == (Hue)num)
			{
				distance = Mathf.Abs(hueValue - (float)num);
				return (Hue)result;
			}
			Hue num2 = hue - 1;
			float num3 = num2.InterpretarHue_Inverse();
			distance = Mathf.Abs(hueValue - num3);
			return num2;
		}

		public static Hue MasCercaArriba(this float hueValue, out float distance)
		{
			int result = typeof(Hue).MinEnumValue();
			int num = typeof(Hue).MaxEnumValue();
			Hue hue = hueValue.InterpretarHue();
			if (hue == (Hue)num)
			{
				distance = Mathf.Abs((float)num - hueValue);
				return (Hue)result;
			}
			Hue num2 = hue + 1;
			float num3 = num2.InterpretarHue_Inverse();
			distance = Mathf.Abs(num3 - hueValue);
			return num2;
		}
	}
}
