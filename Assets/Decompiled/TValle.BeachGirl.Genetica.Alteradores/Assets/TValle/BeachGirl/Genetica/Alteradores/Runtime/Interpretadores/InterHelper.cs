using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterHelper
	{
		public static Interpretacion.HoleDepth GetProfundidadConOffsetDeEstados(float[] results)
		{
			if (results[0] < 1f)
			{
				return Interpretacion.HoleDepth.veryDeep;
			}
			if (results[1] < 1f)
			{
				return Interpretacion.HoleDepth.deep;
			}
			if (results[2] < 1f)
			{
				return Interpretacion.HoleDepth.normal;
			}
			if (results[3] < 1f)
			{
				return Interpretacion.HoleDepth.narrow;
			}
			return Interpretacion.HoleDepth.veryNarrow;
		}

		public static Interpretacion.Tightness GetTightnessConOffsetDeEstados(float[] results)
		{
			if (results[0] < 1f)
			{
				return Interpretacion.Tightness.veryLoose;
			}
			if (results[1] < 1f)
			{
				return Interpretacion.Tightness.loose;
			}
			if (results[2] < 1f)
			{
				return Interpretacion.Tightness.normal;
			}
			if (results[3] < 1f)
			{
				return Interpretacion.Tightness.tight;
			}
			return Interpretacion.Tightness.veryTight;
		}

		private static Interpretacion.Capacidad GetSinsibilidadConOffsetCentrado(float offset)
		{
			if (offset >= 2f)
			{
				return Interpretacion.Capacidad.veryLow;
			}
			if (offset >= 1.3333f)
			{
				return Interpretacion.Capacidad.low;
			}
			if (offset >= 0.75f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (offset >= 0.5f)
			{
				return Interpretacion.Capacidad.high;
			}
			return Interpretacion.Capacidad.veryHigh;
		}

		private static Interpretacion.Capacidad GetGainConOffsetCentrado(float offset)
		{
			if (offset >= 3f)
			{
				return Interpretacion.Capacidad.veryHigh;
			}
			if (offset >= 1.5f)
			{
				return Interpretacion.Capacidad.high;
			}
			if (offset >= 0.6666f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (offset >= 0.3333f)
			{
				return Interpretacion.Capacidad.low;
			}
			return Interpretacion.Capacidad.veryLow;
		}

		private static Interpretacion.Capacidad GetMaxValueConOffsetCentrado(float offset)
		{
			if (offset >= 1.3333f)
			{
				return Interpretacion.Capacidad.veryHigh;
			}
			if (offset >= 1.16666f)
			{
				return Interpretacion.Capacidad.high;
			}
			if (offset >= 0.857147f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (offset >= 0.75f)
			{
				return Interpretacion.Capacidad.low;
			}
			return Interpretacion.Capacidad.veryLow;
		}

		private static Interpretacion.Capacidad GetFavCentrado(float offset)
		{
			if (offset >= 2f)
			{
				return Interpretacion.Capacidad.veryHigh;
			}
			if (offset >= 1.3333f)
			{
				return Interpretacion.Capacidad.high;
			}
			if (offset >= 0.75f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (offset >= 0.5f)
			{
				return Interpretacion.Capacidad.low;
			}
			return Interpretacion.Capacidad.veryLow;
		}

		public static Interpretacion.Capacidad GetSensibilidad(float sensibilidadDefaultTactil, float sensibilidadDefaultCoital, float rangoTactilMasBajo_min, float rangoCoitalMasBajo_min, bool inverted)
		{
			float value;
			if (sensibilidadDefaultTactil != 0f)
			{
				value = rangoTactilMasBajo_min / sensibilidadDefaultTactil;
			}
			else
			{
				value = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			float value2;
			if (sensibilidadDefaultCoital != 0f)
			{
				value2 = rangoCoitalMasBajo_min / sensibilidadDefaultCoital;
			}
			else
			{
				value2 = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			value = Mathf.Clamp(value, 0f, 1E+09f);
			value2 = Mathf.Clamp(value2, 0f, 1E+09f);
			if (inverted)
			{
				value = ((value != 0f) ? (1f / value) : 1E+09f);
				value2 = ((value2 != 0f) ? (1f / value2) : 1E+09f);
			}
			return GetSinsibilidadConOffsetCentrado((value + value2) / 2f);
		}

		public static Interpretacion.Capacidad GetSensibilidadConDistance(float sensibilidadDefaultTactil, float sensibilidadDefaultCoital, float rangoTactilMasBajo_min, float rangoCoitalMasBajo_min, float sensibilidadDefaultDistanceTactil, float sensibilidadDefaultDistanceCoital, float rangoTactilDistance, float rangoCoitalDistance, bool inverted)
		{
			float value;
			if (sensibilidadDefaultTactil != 0f)
			{
				value = rangoTactilMasBajo_min / sensibilidadDefaultTactil;
			}
			else
			{
				value = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			float value2;
			if (sensibilidadDefaultCoital != 0f)
			{
				value2 = rangoCoitalMasBajo_min / sensibilidadDefaultCoital;
			}
			else
			{
				value2 = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			value = Mathf.Clamp(value, 0f, 1E+09f);
			value2 = Mathf.Clamp(value2, 0f, 1E+09f);
			if (inverted)
			{
				value = ((value != 0f) ? (1f / value) : 1E+09f);
				value2 = ((value2 != 0f) ? (1f / value2) : 1E+09f);
			}
			if (Mathf.Approximately(sensibilidadDefaultDistanceTactil, 0f))
			{
				Debug.LogError("Valor por defecto de tactil distance es zero");
			}
			if (Mathf.Approximately(sensibilidadDefaultDistanceCoital, 0f))
			{
				Debug.LogError("Valor por defecto de coital distance es zero");
			}
			float value3 = MathfExtension.InverseLerpUnclamped(0f, sensibilidadDefaultDistanceTactil, rangoTactilDistance);
			float value4 = MathfExtension.InverseLerpUnclamped(0f, sensibilidadDefaultDistanceCoital, rangoCoitalDistance);
			value3 = 1f / Mathf.Clamp(value3, 1E-06f, 100f);
			value = Mathf.Lerp(value, value3, 0.8f);
			value4 = 1f / Mathf.Clamp(value4, 1E-06f, 100f);
			value2 = Mathf.Lerp(value2, value4, 0.8f);
			return GetSinsibilidadConOffsetCentrado((value + value2) / 2f);
		}

		public static Interpretacion.Capacidad GetGain(float defaultTactilGen, float defaultCoitalGen, float maxTactil, float maxCoital)
		{
			float num;
			if (defaultTactilGen != 0f)
			{
				num = maxTactil / defaultTactilGen;
			}
			else
			{
				num = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			float num2;
			if (defaultCoitalGen != 0f)
			{
				num2 = maxCoital / defaultCoitalGen;
			}
			else
			{
				num2 = 1E+09f;
				Debug.LogError("Default value era zero");
			}
			return GetGainConOffsetCentrado((num + num2) / 2f);
		}

		public static Interpretacion.Capacidad GetMaxValue(float defaultTactilMaxValue, float defaultCoitalMaxValue, float maxValeTactil, float maxValueCoital)
		{
			float num = ((defaultTactilMaxValue == 0f) ? 1E+09f : (maxValeTactil / defaultTactilMaxValue));
			float num2 = ((defaultCoitalMaxValue == 0f) ? 1E+09f : (maxValueCoital / defaultCoitalMaxValue));
			return GetMaxValueConOffsetCentrado((num + num2) / 2f);
		}

		public static void OffsetMany(IEstadisticasDeHoleInterpretadorHelper.OffsetGetterHandler offsetGetter, RangeValueV2 range, float holeWorldScale, IReadOnlyList<float> penetrationWorldDistances, IList<float> offsetResult)
		{
			if (offsetGetter == null)
			{
				throw new ArgumentNullException("offsetGetter", "offsetGetter null reference.");
			}
			if (penetrationWorldDistances == null)
			{
				throw new ArgumentNullException("penetrationDistances", "penetrationDistances null reference.");
			}
			if (offsetResult == null)
			{
				throw new ArgumentNullException("offsetResult", "offsetResult null reference.");
			}
			while (offsetResult.Count < penetrationWorldDistances.Count)
			{
				offsetResult.Add(0f);
			}
			RangeValueV2 rangoLocal = RangeValueV2.Scale(ref range, holeWorldScale);
			for (int i = 0; i < penetrationWorldDistances.Count; i++)
			{
				offsetResult[i] = offsetGetter(penetrationWorldDistances[i], rangoLocal);
			}
		}

		public static T_Enum GetParaGenesPorValor<T_Enum>(int valor) where T_Enum : Enum
		{
			return (T_Enum)Enum.ToObject(typeof(T_Enum), valor);
		}

		public static T_Enum GetParaGenesPorIndex<T_Enum>(int index) where T_Enum : Enum
		{
			return index switch
			{
				0 => (T_Enum)Enum.ToObject(typeof(T_Enum), -2), 
				1 => (T_Enum)Enum.ToObject(typeof(T_Enum), -1), 
				2 => (T_Enum)Enum.ToObject(typeof(T_Enum), 0), 
				3 => (T_Enum)Enum.ToObject(typeof(T_Enum), 1), 
				4 => (T_Enum)Enum.ToObject(typeof(T_Enum), 2), 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public static T_Enum GetParaGenesDefault<T_Enum>(float geneWeigth) where T_Enum : Enum
		{
			if (geneWeigth >= 0.8f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 2);
			}
			if (geneWeigth >= 0.6f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 1);
			}
			if (geneWeigth > 0.4f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 0);
			}
			if (geneWeigth > 0.2f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), -1);
			}
			return (T_Enum)Enum.ToObject(typeof(T_Enum), -2);
		}

		public static float GetParaGenesDefault_Inverse<T_Enum>(T_Enum enumVal) where T_Enum : Enum
		{
			return Convert.ToInt32(enumVal) switch
			{
				-2 => 0.1f, 
				-1 => 0.3f, 
				0 => 0.5f, 
				1 => 0.70000005f, 
				2 => 0.9f, 
				_ => 0.5f, 
			};
		}

		public static T_Enum GetParaGenesNoCentrados<T_Enum>(float geneWeigth, float middleWeigth) where T_Enum : Enum
		{
			if (middleWeigth == 0.5f)
			{
				return GetParaGenesDefault<T_Enum>(geneWeigth);
			}
			float num = (1f - middleWeigth) / 5f;
			float num2 = middleWeigth / 5f;
			if (geneWeigth >= middleWeigth + num * 3f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 2);
			}
			if (geneWeigth >= middleWeigth + num)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 1);
			}
			if (geneWeigth > middleWeigth - num2)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), 0);
			}
			if (geneWeigth > middleWeigth - num2 * 3f)
			{
				return (T_Enum)Enum.ToObject(typeof(T_Enum), -1);
			}
			return (T_Enum)Enum.ToObject(typeof(T_Enum), -2);
		}

		public static float GetParaGenesNoCentrados_Inverse<T_Enum>(T_Enum enumVal, float middleWeigth) where T_Enum : Enum
		{
			if (middleWeigth == 0.5f)
			{
				return GetParaGenesDefault_Inverse(enumVal);
			}
			float num = (1f - middleWeigth) / 5f;
			float num2 = middleWeigth / 5f;
			int num3 = Convert.ToInt32(enumVal);
			float num4 = middleWeigth + num * 3f;
			float num5 = middleWeigth + num;
			float num6 = middleWeigth - num2;
			float num7 = middleWeigth - num2 * 3f;
			return num3 switch
			{
				-2 => (0f + num7) / 2f, 
				-1 => (num7 + num6) / 2f, 
				0 => middleWeigth, 
				1 => (num5 + num4) / 2f, 
				2 => (num4 + 1f) / 2f, 
				_ => 0.5f, 
			};
		}

		private static Interpretacion.Capacidad GetColorSVA(float sva)
		{
			if (sva >= 0.8f)
			{
				return Interpretacion.Capacidad.veryHigh;
			}
			if (sva >= 0.6f)
			{
				return Interpretacion.Capacidad.high;
			}
			if (sva >= 0.4f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (sva >= 0.2f)
			{
				return Interpretacion.Capacidad.low;
			}
			return Interpretacion.Capacidad.veryLow;
		}

		private static float GetColorSVA_Inverse(Interpretacion.Capacidad capacidad)
		{
			float t = Mathf.InverseLerp(-2f, 2f, (float)capacidad);
			t = Mathf.Lerp(-2f, 2f, t);
			capacidad = (Interpretacion.Capacidad)Mathf.RoundToInt(t);
			return capacidad switch
			{
				Interpretacion.Capacidad.veryLow => 0.1f, 
				Interpretacion.Capacidad.low => 0.3f, 
				Interpretacion.Capacidad.medium => 0.5f, 
				Interpretacion.Capacidad.high => 0.70000005f, 
				Interpretacion.Capacidad.veryHigh => 0.9f, 
				_ => throw new ArgumentOutOfRangeException(capacidad.ToString()), 
			};
		}

		public static Interpretacion.Capacidad GetFavorability(float defaultFav, float currentFav)
		{
			float offset;
			if (defaultFav != 0f)
			{
				offset = currentFav / defaultFav;
			}
			else
			{
				offset = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			return GetFavCentrado(offset);
		}

		private static Interpretacion.Capacidad GetGain(float defaultGen, float currentGen)
		{
			float offset;
			if (defaultGen != 0f)
			{
				offset = currentGen / defaultGen;
			}
			else
			{
				offset = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			return GetGainConOffsetCentrado(offset);
		}

		private static Interpretacion.Capacidad GetMaxValue(float defaultMax, float currentMax)
		{
			float offset = ((defaultMax == 0f) ? 1E+13f : (currentMax / defaultMax));
			return GetMaxValueConOffsetCentrado(offset);
		}

		private static Interpretacion.Capacidad GetSensibilidad(float sensibilidadDefault, float sensibilidadCurrent, bool inverted)
		{
			float value;
			if (sensibilidadDefault != 0f)
			{
				value = sensibilidadCurrent / sensibilidadDefault;
			}
			else
			{
				value = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			value = Mathf.Clamp(value, 0f, 1E+09f);
			if (inverted)
			{
				value = ((value != 0f) ? (1f / value) : 1E+13f);
			}
			return GetSinsibilidadConOffsetCentrado(value);
		}

		private static Interpretacion.Capacidad GetSensibilidadConDistance(float sensibilidadDefault, float sensibilidadCurrent, float distanceDefault, float distanceCurrent, bool inverted)
		{
			float value;
			if (sensibilidadDefault != 0f)
			{
				value = sensibilidadCurrent / sensibilidadDefault;
			}
			else
			{
				value = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			value = Mathf.Clamp(value, 0f, 1E+09f);
			if (inverted)
			{
				value = ((value != 0f) ? (1f / value) : 1E+13f);
			}
			if (Mathf.Approximately(distanceDefault, 0f))
			{
				Debug.LogError("Valor por defecto de tactil distance es zero");
			}
			float value2 = MathfExtension.InverseLerpUnclamped(0f, distanceDefault, distanceCurrent);
			value2 = 1f / Mathf.Clamp(value2, 1E-06f, 100f);
			value = Mathf.Lerp(value, value2, 0.8f);
			return GetSinsibilidadConOffsetCentrado(value);
		}

		public static FreeColorAlpha InterpretarColorAlpha(Color color)
		{
			FreeColorAlpha result = default(FreeColorAlpha);
			Color.RGBToHSV(color, out var H, out var S, out var V);
			float a = color.a;
			result.hue = H.InterpretarHue();
			result.saturation = GetColorSVA(S);
			result.brightness = GetColorSVA(V);
			result.opacity = GetColorSVA(a);
			return result;
		}

		public static Color InterpretarColorAlpha_Inverse(FreeColorAlpha interpretacion)
		{
			float h = interpretacion.hue.InterpretarHue_Inverse();
			float colorSVA_Inverse = GetColorSVA_Inverse(interpretacion.saturation);
			float colorSVA_Inverse2 = GetColorSVA_Inverse(interpretacion.brightness);
			float colorSVA_Inverse3 = GetColorSVA_Inverse(interpretacion.opacity);
			Color result = Color.HSVToRGB(h, colorSVA_Inverse, colorSVA_Inverse2);
			result.a = colorSVA_Inverse3;
			return result;
		}

		public static Color InterpretarColor_Inverse(FreeColor interpretacion)
		{
			float h = interpretacion.hue.InterpretarHue_Inverse();
			float colorSVA_Inverse = GetColorSVA_Inverse(interpretacion.saturation);
			float colorSVA_Inverse2 = GetColorSVA_Inverse(interpretacion.brightness);
			return Color.HSVToRGB(h, colorSVA_Inverse, colorSVA_Inverse2);
		}

		public static Color InterpretarColor_Inverse(FreeColor interpretacion, float minBrightness, float maxBrightness)
		{
			float h = interpretacion.hue.InterpretarHue_Inverse();
			float colorSVA_Inverse = GetColorSVA_Inverse(interpretacion.saturation);
			float colorSVA_Inverse2 = GetColorSVA_Inverse(interpretacion.brightness);
			colorSVA_Inverse2 = Mathf.Lerp(minBrightness, maxBrightness, colorSVA_Inverse2);
			return Color.HSVToRGB(h, colorSVA_Inverse, colorSVA_Inverse2);
		}

		public static FreeColor InterpretarColor(Color color)
		{
			FreeColor result = default(FreeColor);
			Color.RGBToHSV(color, out var H, out var S, out var V);
			result.hue = H.InterpretarHue();
			result.saturation = GetColorSVA(S);
			result.brightness = GetColorSVA(V);
			return result;
		}

		public static FreeColor InterpretarColor(Color color, float minBrightness, float maxBrightness)
		{
			FreeColor result = default(FreeColor);
			Color.RGBToHSV(color, out var H, out var S, out var V);
			V = Mathf.InverseLerp(minBrightness, maxBrightness, V);
			result.hue = H.InterpretarHue();
			result.saturation = GetColorSVA(S);
			result.brightness = GetColorSVA(V);
			return result;
		}

		public static FreeColor InterpretarColor(Color colorL, Color colorR)
		{
			FreeColor result = default(FreeColor);
			Color.RGBToHSV(colorL, out var H, out var S, out var V);
			Color.RGBToHSV(colorR, out var H2, out var S2, out var V2);
			float mod = (H + H2) / 2f;
			float sva = (S + S2) / 2f;
			float sva2 = (V + V2) / 2f;
			result.hue = mod.InterpretarHue();
			result.saturation = GetColorSVA(sva);
			result.brightness = GetColorSVA(sva2);
			return result;
		}

		[Obsolete("usar el color", true)]
		public static FreeColorAlpha InterpretarColorAlpha(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName)
		{
			FreeColorAlpha result = default(FreeColorAlpha);
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 0);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 1);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 2);
			float modDeAlteradorD4 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 3);
			result.hue = modDeAlteradorD.InterpretarHue();
			result.saturation = GetColorSVA(modDeAlteradorD2);
			result.brightness = GetColorSVA(modDeAlteradorD3);
			result.opacity = GetColorSVA(modDeAlteradorD4);
			return result;
		}

		[Obsolete("usar el color", true)]
		public static FreeColor InterpretarColor(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName)
		{
			FreeColor result = default(FreeColor);
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 0);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 1);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName, 2);
			result.hue = modDeAlteradorD.InterpretarHue();
			result.saturation = GetColorSVA(modDeAlteradorD2);
			result.brightness = GetColorSVA(modDeAlteradorD3);
			return result;
		}

		[Obsolete("usar el color", true)]
		public static FreeColor InterpretarColor(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorNameL, string alteradorNameR)
		{
			FreeColor result = default(FreeColor);
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameL, 0);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameL, 1);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameL, 2);
			float modDeAlteradorD4 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameR, 0);
			float modDeAlteradorD5 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameR, 1);
			float modDeAlteradorD6 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameR, 2);
			float mod = (modDeAlteradorD + modDeAlteradorD4) / 2f;
			float sva = (modDeAlteradorD2 + modDeAlteradorD5) / 2f;
			float sva2 = (modDeAlteradorD3 + modDeAlteradorD6) / 2f;
			result.hue = mod.InterpretarHue();
			result.saturation = GetColorSVA(sva);
			result.brightness = GetColorSVA(sva2);
			return result;
		}

		public static SkinDifficulty InterpretarDificultad(IRangesParaInterpretadores @default, IRangesParaInterpretadores current)
		{
			return new SkinDifficulty
			{
				painSensitivity = GetSensibilidad(@default.painSensibilidad_MinWorldRango_Tactil, current.painSensibilidad_MinWorldRango_Tactil, inverted: false),
				pleasureSensitivity = GetSensibilidadConDistance(@default.pleasureSensibilidad_MinWorldRango_Tactil, current.pleasureSensibilidad_MinWorldRango_Tactil, @default.pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil, current.pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil, inverted: false),
				painGain = GetGain(@default.painGain_MaxGeneracion, current.painGain_MaxGeneracion),
				pleasureGain = GetGain(@default.pleasureGain_MaxGeneracion, current.pleasureGain_MaxGeneracion),
				anoyanceGain = GetGain(@default.rageGain_MaxGeneracion, current.rageGain_MaxGeneracion),
				maxPleasure = GetMaxValue(@default.pleasure_MaxValue, current.pleasure_MaxValue),
				favorabilityRequirementVisual = GetFavorability(@default.visualFavoravility, current.visualFavoravility),
				favorabilityRequirementTactile = GetFavorability(@default.tactilFavoravility, current.tactilFavoravility),
				favorabilityRequirementExposure = GetFavorability(@default.exposureFavoravility, current.exposureFavoravility)
			};
		}

		public static float GetModDeAlteradorND(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName, int index, bool inverted = false)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[alteradorName];
			}
			catch (Exception)
			{
				throw;
			}
			if (modificadoresDeAlterador.initials.GetValueOrDefaultReadOnly(index) != 0.5f)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod ND que es incorrecto");
			}
			float num = Mathf.Clamp01(modificadoresDeAlterador.modificadores.GetValueOrDefault(index));
			return inverted ? (1f - num) : num;
		}

		public static void SetModDeAlteradorND(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName, int index, float value, bool inverted = false)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[alteradorName];
			}
			catch (Exception)
			{
				throw;
			}
			if (modificadoresDeAlterador.initials.GetValueOrDefaultReadOnly(index) != 0.5f)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod ND que es incorrecto");
			}
			value = (inverted ? (1f - value) : value);
			modificadoresDeAlterador.modificadores.SetValueAt(index, Mathf.Clamp01(value));
		}

		public static float GetModDeAlteradorD(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName, int index, bool inverted = false)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[alteradorName];
			}
			catch (Exception)
			{
				throw;
			}
			if (modificadoresDeAlterador.initials.GetValueOrDefaultReadOnly(index) != 0f)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod D que es incorrecto");
			}
			float num = Mathf.Clamp01(modificadoresDeAlterador.modificadores.GetValueOrDefault(index));
			return inverted ? (1f - num) : num;
		}

		public static void SetModDeAlteradorD(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName, int index, float value, bool inverted = false)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[alteradorName];
			}
			catch (Exception)
			{
				throw;
			}
			if (modificadoresDeAlterador.initials.GetValueOrDefaultReadOnly(index) != 0f)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod D que es incorrecto");
			}
			value = (inverted ? (1f - value) : value);
			modificadoresDeAlterador.modificadores.SetValueAt(index, Mathf.Clamp01(value));
		}

		public static void SetIndexToAlteradorDeIndex(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName, int indexDeModificador, int index)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[alteradorName];
			}
			catch (Exception)
			{
				throw;
			}
			if (modificadoresDeAlterador.initials.GetValueOrDefaultReadOnly(indexDeModificador) != 0f)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod D que es incorrecto");
			}
			if (modificadoresDeAlterador.indexCount <= 0 || modificadoresDeAlterador.indexMaxCount <= 0)
			{
				Debug.LogError("Tratando de interpretar un modificador de alterador: " + modificadoresDeAlterador.alteradorName + " con metohod solo para alteradores de index");
			}
			float value = (float)index / (float)modificadoresDeAlterador.indexMaxCount;
			modificadoresDeAlterador.modificadores.SetValueAt(indexDeModificador, Mathf.Clamp01(value));
		}

		public static float GetModDeAlteradoresMixtos(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorNameD, string alteradorNameND, int indexD, int indexND, bool invertedD = false, bool invertedND = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameD, indexD);
			modDeAlteradorD = (invertedD ? Mathf.Lerp(0.5f, 0f, modDeAlteradorD) : Mathf.Lerp(0.5f, 1f, modDeAlteradorD));
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorNameND, indexND, invertedND);
			return (modDeAlteradorD + modDeAlteradorND) / 2f;
		}

		public static float GetModDeSliderConPrioridad(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorNameBaja, string alteradorNameAlta, int indexBaja, int indexAlta, bool invertedBaja = false, bool invertedAlta = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameAlta, indexAlta, invertedAlta);
			if (modDeAlteradorD > 0f)
			{
				return Mathf.Lerp(0.5f, 1f, modDeAlteradorD);
			}
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameBaja, indexBaja, invertedBaja);
			return Mathf.Lerp(0.5f, 0f, modDeAlteradorD2);
		}

		public static float GetModDeSlider(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorNameNegative, string alteradorNamePositive, int indexNegative, int indexPositive, bool invertedNegative = false, bool invertedPositive = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNameNegative, indexNegative, invertedNegative);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorNamePositive, indexPositive, invertedPositive);
			modDeAlteradorD = Mathf.Lerp(0.5f, 0f, modDeAlteradorD);
			modDeAlteradorD2 = Mathf.Lerp(0.5f, 1f, modDeAlteradorD2);
			return (modDeAlteradorD + modDeAlteradorD2) / 2f;
		}

		public static float GetModDeAlteradores(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, int index1, int index2, bool inverted1 = false, bool inverted2 = false)
		{
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorND2 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			return (modDeAlteradorND + modDeAlteradorND2) / 2f;
		}

		public static float GetModDeAlteradores(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, int index1, int index2, int index3, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false)
		{
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorND2 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorND3 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			return (modDeAlteradorND + modDeAlteradorND2 + modDeAlteradorND3) / 3f;
		}

		public static float GetModDeAlteradores(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, string alteradorName4, int index1, int index2, int index3, int index4, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false, bool inverted4 = false)
		{
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorND2 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorND3 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			float modDeAlteradorND4 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName4, index4, inverted4);
			return (modDeAlteradorND + modDeAlteradorND2 + modDeAlteradorND3 + modDeAlteradorND4) / 4f;
		}

		public static float GetModDeAlteradores(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, string alteradorName4, string alteradorName5, int index1, int index2, int index3, int index4, int index5, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false, bool inverted4 = false, bool inverted5 = false)
		{
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorND2 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorND3 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			float modDeAlteradorND4 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName4, index4, inverted4);
			float modDeAlteradorND5 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName5, index5, inverted5);
			return (modDeAlteradorND + modDeAlteradorND2 + modDeAlteradorND3 + modDeAlteradorND4 + modDeAlteradorND5) / 5f;
		}

		public static float GetModDeAlteradores(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, string alteradorName4, string alteradorName5, string alteradorName6, int index1, int index2, int index3, int index4, int index5, int index6, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false, bool inverted4 = false, bool inverted5 = false, bool inverted6 = false)
		{
			float modDeAlteradorND = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorND2 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorND3 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			float modDeAlteradorND4 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName4, index4, inverted4);
			float modDeAlteradorND5 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName5, index5, inverted5);
			float modDeAlteradorND6 = GetModDeAlteradorND(preparedAlteradoresDicc, alteradorName6, index6, inverted6);
			return (modDeAlteradorND + modDeAlteradorND2 + modDeAlteradorND3 + modDeAlteradorND4 + modDeAlteradorND5 + modDeAlteradorND6) / 6f;
		}

		public static float GetModDeAlteradoresD(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, string alteradorName4, int index1, int index2, int index3, int index4, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false, bool inverted4 = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			float modDeAlteradorD4 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName4, index4, inverted4);
			return (modDeAlteradorD + modDeAlteradorD2 + modDeAlteradorD3 + modDeAlteradorD4) / 4f;
		}

		public static float GetModDeAlteradoresD(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, string alteradorName4, string alteradorName5, string alteradorName6, int index1, int index2, int index3, int index4, int index5, int index6, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false, bool inverted4 = false, bool inverted5 = false, bool inverted6 = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			float modDeAlteradorD4 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName4, index4, inverted4);
			float modDeAlteradorD5 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName5, index5, inverted5);
			float modDeAlteradorD6 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName6, index6, inverted6);
			return (modDeAlteradorD + modDeAlteradorD2 + modDeAlteradorD3 + modDeAlteradorD4 + modDeAlteradorD5 + modDeAlteradorD6) / 6f;
		}

		public static float GetModDeAlteradoresD(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, int index1, int index2, int index3, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			return (modDeAlteradorD + modDeAlteradorD2 + modDeAlteradorD3) / 3f;
		}

		[Obsolete("", true)]
		public static float GetModDeAlteradoresD_MULT(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, string alteradorName1, string alteradorName2, string alteradorName3, int index1, int index2, int index3, bool inverted1 = false, bool inverted2 = false, bool inverted3 = false)
		{
			float modDeAlteradorD = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName1, index1, inverted1);
			float modDeAlteradorD2 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName2, index2, inverted2);
			float modDeAlteradorD3 = GetModDeAlteradorD(preparedAlteradoresDicc, alteradorName3, index3, inverted3);
			return modDeAlteradorD * modDeAlteradorD2 * modDeAlteradorD3;
		}

		[Obsolete("no estoy usando mod positivo ni mod negativo")]
		private static float ModValorAl05(float[] valores, int index, float modPositivo = 1f, float modNegativo = 1f)
		{
			return ModValorAl05(valores.GetValueOrDefault(index), modPositivo, modNegativo);
		}

		[Obsolete("no estoy usando mod positivo ni mod negativo")]
		private static float ModValorAl05(float valor, float modPositivo, float modNegativo)
		{
			if (valor == 0.5f)
			{
				return valor;
			}
			if (valor > 0.5f)
			{
				return valor * modPositivo;
			}
			if (valor < 0.5f)
			{
				return valor * modNegativo;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
