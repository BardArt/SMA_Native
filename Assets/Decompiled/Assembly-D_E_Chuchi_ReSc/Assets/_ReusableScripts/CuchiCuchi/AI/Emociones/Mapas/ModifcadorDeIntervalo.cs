using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	[CreateAssetMenu(fileName = "ModifcadorDeIntervalo", menuName = "Objetos/Emociones/ModifcadorDeIntervalo")]
	public class ModifcadorDeIntervalo : AplicableScriptable
	{
		public enum PowerTipo
		{
			None,
			@in,
			@out
		}

		public enum Tipo
		{
			incrementar,
			expandir
		}

		public Tipo tipo;

		public float min = 1f;

		public float max = 1f;

		[NonSerialized]
		public float minCap;

		public PowerTipo powerTipo;

		[Range(1f, 10f)]
		public float power = 1f;

		public RangeValueV2 Modificar(RangeValueV2 range, Emocion emo, float emoMod)
		{
			return Modificar(range, emo.value.mod * emoMod);
		}

		public RangeValueV2 Modificar(RangeValueV2 range, PorcentageModificable percent)
		{
			return Modificar(range, percent.mod);
		}

		public RangeValueV2 Modificar(RangeValueV2 range, float mod)
		{
			mod = Mathf.Clamp01(mod);
			switch (powerTipo)
			{
			case PowerTipo.@in:
				mod = mod.InPow(power);
				break;
			case PowerTipo.@out:
				mod = mod.OutPow(power);
				break;
			default:
				throw new ArgumentOutOfRangeException(powerTipo.ToString());
			case PowerTipo.None:
				break;
			}
			if (minCap < 0f)
			{
				minCap = 0f;
			}
			if (min < 0f)
			{
				min = 0f;
			}
			float value = Mathf.Lerp(min, max, mod);
			switch (tipo)
			{
			case Tipo.incrementar:
				range.Increase(value, minCap);
				break;
			case Tipo.expandir:
				range.Expandir(value, minCap);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			return range;
		}

		public float ModificarSingle(float value, Emocion emo)
		{
			return ModificarSingle(value, emo.value.mod);
		}

		public float ModificarSingle(float value, PorcentageModificable percent)
		{
			return ModificarSingle(value, percent.mod);
		}

		public float ModificarSingle(float value, float mod)
		{
			mod = Mathf.Clamp01(mod);
			switch (powerTipo)
			{
			case PowerTipo.@in:
				mod = mod.InPow(power);
				break;
			case PowerTipo.@out:
				mod = mod.OutPow(power);
				break;
			default:
				throw new ArgumentOutOfRangeException(powerTipo.ToString());
			case PowerTipo.None:
				break;
			}
			if (minCap < 0f)
			{
				minCap = 0f;
			}
			if (min < 0f)
			{
				min = 0f;
			}
			float num = Mathf.Lerp(min, max, mod);
			value *= num;
			value = ((value < minCap) ? minCap : value);
			return value;
		}

		public float Lerp(float t)
		{
			switch (powerTipo)
			{
			case PowerTipo.@in:
				t = t.InPow(power);
				break;
			case PowerTipo.@out:
				t = t.OutPow(power);
				break;
			default:
				throw new ArgumentOutOfRangeException(powerTipo.ToString());
			case PowerTipo.None:
				break;
			}
			return Mathf.Lerp(min, max, t);
		}
	}
}
