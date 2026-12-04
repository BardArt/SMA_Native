using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class ValorDeColorHSV
	{
		public WeightFlotanteBaseLibre hue = new WeightFlotanteBaseLibre();

		public WeightFlotanteBaseLibre saturation = new WeightFlotanteBaseLibre();

		public WeightFlotanteBaseLibre value = new WeightFlotanteBaseLibre();

		public WeightFlotanteBaseLibre alpha = new WeightFlotanteBaseLibre();

		[Obsolete]
		public Color colorPromediado => colorCalculado;

		[Obsolete]
		public Color colorModificado => colorCalculado;

		public Color colorCalculado
		{
			get
			{
				Color result = Color.HSVToRGB(hue.valorCalculado, saturation.valorCalculado, value.valorCalculado);
				result.a = alpha.valorCalculado;
				return result;
			}
		}

		public Color colorInicial
		{
			get
			{
				Color result = Color.HSVToRGB(hue.initial, saturation.initial, value.initial);
				result.a = alpha.initial;
				return result;
			}
		}

		public Color colorCalculadoAlphaNormalizado
		{
			get
			{
				Color result = Color.HSVToRGB(hue.valorCalculado, saturation.valorCalculado, value.valorCalculado);
				result.a = Mathf.InverseLerp(alpha.range.minValue, alpha.range.maxValue, alpha.valorCalculado);
				return result;
			}
		}

		public Color ColorCalculado(float hueMod, float saturationMod, float valueMod, float alphaMod)
		{
			Color result = Color.HSVToRGB(hue.valorCalculado * hueMod, saturation.valorCalculado * saturationMod, value.valorCalculado * valueMod);
			result.a = alpha.valorCalculado * alphaMod;
			return result;
		}

		public void InitBase(Color col)
		{
			hue.clampBaseComoSiFueraAnguloAOne = true;
			Color.RGBToHSV(col, out var H, out var S, out var V);
			hue.InitBase(H);
			saturation.InitBase(S);
			value.InitBase(V);
			alpha.InitBase(col.a);
		}

		public void ForceNewValue(Color col, bool normalizarAlpha)
		{
			hue.clampBaseComoSiFueraAnguloAOne = true;
			Color.RGBToHSV(col, out var H, out var S, out var V);
			hue.ForceNewValue(H, normalizar: false);
			saturation.ForceNewValue(S, normalizar: false);
			value.ForceNewValue(V, normalizar: false);
			alpha.ForceNewValue(col.a, normalizarAlpha);
		}
	}
}
