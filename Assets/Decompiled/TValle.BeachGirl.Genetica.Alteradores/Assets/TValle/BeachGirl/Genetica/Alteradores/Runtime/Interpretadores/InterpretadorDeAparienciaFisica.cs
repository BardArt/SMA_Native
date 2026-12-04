using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("dividir en varios, actualizar los randomizadores", true)]
	public static class InterpretadorDeAparienciaFisica
	{
		public const float nalgaScaleMiddle = 0.15f;

		public const float nalgaScaleAxisMiddle = 0.5f;

		public const float nalgaDesplazaminetoZMiddle = 0.25f;

		public const float piernasAnchoMiddle = 0.35f;

		public const float senosScaleMiddle = 0.33f;

		public const float estaturaScaleMiddle = 0.4f;

		public const float bodyFatAmountMiddle = 0.5f;

		public const float pielTonoMiddle = 0.5f;

		public const float pielTonoTrigenaMiddle = 0.75f;

		public const float cabelloTonoMiddle = 0.5f;

		public const float ojosTonoMiddle = 0.5f;

		public const float nalgaScaleVeryLarge = 0.75f;

		public const float nalgaScaleVerySmall = 0.05f;

		[Obsolete]
		public const float nalgaScaleAxisVeryLarge = 0.8f;

		[Obsolete]
		public const float nalgaScaleAxisVerySmall = 0.2f;

		public const float senosScaleVeryLarge = 0.66f;

		public const float senosScaleVerySmall = 0.145f;

		public const float estaturaScaleVeryLarge = 0.8f;

		public const float estaturaScaleVerySmall = 0.12f;

		public const float bodyFatAmountVeryLarge = 0.75f;

		public const float bodyFatAmountVerySmall = 0.175f;

		public const float piernasAnchoVeryLarge = 0.75f;

		public const float piernasAnchoVerySmall = 0.12f;

		public const float pielTonoVeryLight = 0.775f;

		public const float pielTonoVeryDark = 0.25f;

		public const float pielTonoTrigenaVeryHigh = 0.9f;

		public const float pielTonoTrigenaVeryLow = 0.6f;

		public const float cabelloTonoVeryLight = 0.775f;

		public const float cabelloTonoVeryDark = 0.25f;

		public const float ojosTonoVeryLight = 0.775f;

		public const float ojosTonoVeryDark = 0.25f;

		public static InterpretacionDeAparienciaFisica Interpretar(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc)
		{
			InterpretacionDeAparienciaFisica result = default(InterpretacionDeAparienciaFisica);
			result.culo = InterpretarCulo(preparedAlteradoresDicc, InterpretacionModsCulo.@default, InterpretacionModsCulo.@default);
			result.tetas = InterpretarTetas(preparedAlteradoresDicc, InterpretacionMods.@default, InterpretacionMods.@default);
			result.estatura = InterpretarEstatura(preparedAlteradoresDicc, InterpretacionMods.@default, InterpretacionMods.@default);
			result.bodyFat = InterpretarBodyfat(preparedAlteradoresDicc, InterpretacionMods.@default, InterpretacionMods.@default);
			result.thickness = InterpretarTickness(preparedAlteradoresDicc, InterpretacionMods.@default, InterpretacionMods.@default, result.culo, result.bodyFat);
			result.tonoPiel = InterpretarTonoPiel(preparedAlteradoresDicc, InterpretacionModsColor.@default, InterpretacionModsColor.@default);
			result.pielTrigena = InterpretarPielTrigena(preparedAlteradoresDicc, InterpretacionModsColor.@default, InterpretacionModsColor.@default, result.tonoPiel);
			result.tonoCabello = InterpretarTonoCabello(preparedAlteradoresDicc, InterpretacionModsColor.@default, InterpretacionModsColor.@default);
			result.tonoOjos = InterpretarTonoOjos(preparedAlteradoresDicc, InterpretacionModsColor.@default, InterpretacionModsColor.@default);
			return result;
		}

		public static InterpretacionDeAparienciaFisica Interpretar(MapaDeValoresDeAlteradoresBase mapa)
		{
			bool flag = mapa.preparedAlteradoresDicc != null;
			try
			{
				if (!flag)
				{
					mapa.PrepareAlteradoresDicc();
				}
				return Interpretar(mapa.preparedAlteradoresDicc);
			}
			finally
			{
				if (!flag)
				{
					mapa.FinalizeAlteradoresDicc();
				}
			}
		}

		private static Interpretacion.Size InterpretarCulo(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionModsCulo modPositivo, InterpretacionModsCulo modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			ModificadoresDeAlterador modificadoresDeAlterador2;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L];
				modificadoresDeAlterador2 = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R];
			}
			catch (Exception)
			{
				throw;
			}
			float middle = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 0, modPositivo.culoGeneral, modNegativo.culoGeneral);
			float num = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 1, modPositivo.culoX, modNegativo.culoX);
			float num2 = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 2, modPositivo.culoY, modNegativo.culoY);
			float num3 = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 3, modPositivo.culoZ, modNegativo.culoZ);
			float value = Mathf.Pow(num * num2 * num3, 1f / 3f);
			float t = MathfExtension.InverseLerpConMedio(0f, 0.5f, 1f, value);
			return (Interpretacion.Size)CalcularPuntaje(MathfExtension.LerpConMedio(0f, middle, 1f, t), 0.15f, 0.05f, 0.75f);
		}

		private static Interpretacion.Size InterpretarTetas(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionMods modPositivo, InterpretacionMods modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			ModificadoresDeAlterador modificadoresDeAlterador2;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_L];
				modificadoresDeAlterador2 = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_R];
			}
			catch (Exception)
			{
				throw;
			}
			return (Interpretacion.Size)CalcularPuntaje(ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 0, modPositivo.general, modNegativo.general), 0.33f, 0.145f, 0.66f);
		}

		private static Interpretacion.Size InterpretarEstatura(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionMods modPositivo, InterpretacionMods modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scala_Puppet];
			}
			catch (Exception)
			{
				throw;
			}
			return (Interpretacion.Size)CalcularPuntaje(ModValorAl05(modificadoresDeAlterador.modificadores, 0, modPositivo.general, modNegativo.general), 0.4f, 0.12f, 0.8f);
		}

		private static Interpretacion.Capacidad InterpretarBodyfat(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionMods modPositivo, InterpretacionMods modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BODY_fat];
			}
			catch (Exception)
			{
				throw;
			}
			return (Interpretacion.Capacidad)CalcularPuntaje(ModValorAl05(modificadoresDeAlterador.modificadores, 0, modPositivo.general, modNegativo.general), 0.5f, 0.175f, 0.75f);
		}

		private static Interpretacion.Capacidad InterpretarTickness(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionMods modPositivo, InterpretacionMods modNegativo, Interpretacion.Size culoInterpretacion, Interpretacion.Capacidad bodyFatInterpretacion)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			ModificadoresDeAlterador modificadoresDeAlterador2;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L];
				modificadoresDeAlterador2 = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R];
			}
			catch (Exception)
			{
				throw;
			}
			float value = ((float)(CalcularPuntaje(ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 0, modPositivo.general, modNegativo.general), 0.35f, 0.12f, 0.75f) * 2) + (float)culoInterpretacion + (float)bodyFatInterpretacion * 2f) / 5f;
			value = Mathf.InverseLerp(-2f, 2f, value);
			value = value.InPow(1.25f);
			value = Mathf.Lerp(-2f, 2f, value);
			return (Interpretacion.Capacidad)ClampToPuntaje(value);
		}

		private static Interpretacion.Tono InterpretarTonoPiel(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionModsColor modPositivo, InterpretacionModsColor modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel];
			}
			catch (Exception)
			{
				throw;
			}
			float t = ModValorAl05(modificadoresDeAlterador.modificadores, 1, modPositivo.saturation, modNegativo.saturation);
			float t2 = ModValorAl05(modificadoresDeAlterador.modificadores, 2, modPositivo.brightness, modNegativo.brightness);
			float b = Mathf.Lerp(1f, 0.5f, t);
			b = Mathf.Lerp(0f, b, t2);
			return (Interpretacion.Tono)CalcularPuntaje(b, 0.5f, 0.25f, 0.775f);
		}

		private static Interpretacion.Capacidad InterpretarPielTrigena(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionModsColor modPositivo, InterpretacionModsColor modNegativo, Interpretacion.Tono tonoPiel)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel];
			}
			catch (Exception)
			{
				throw;
			}
			float valor = ModValorAl05(modificadoresDeAlterador.modificadores, 0, modPositivo.hue, modNegativo.hue);
			float x = ModValorAl05(modificadoresDeAlterador.modificadores, 1, modPositivo.saturation, modNegativo.saturation);
			int num = CalcularPuntaje(valor, 0.75f, 0.6f, 0.9f, 0.075f, 0.075f);
			float b = Mathf.Lerp(-2f, num, x.OutPow(2f));
			float t = Mathf.InverseLerp(2f, -2f, (float)tonoPiel);
			b = Mathf.Lerp(-2f, b, t);
			return (Interpretacion.Capacidad)ClampToPuntaje(b);
		}

		private static Interpretacion.Tono InterpretarTonoCabello(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionModsColor modPositivo, InterpretacionModsColor modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_StyloDeCabello];
			}
			catch (Exception)
			{
				throw;
			}
			float t = ModValorAl05(modificadoresDeAlterador.modificadores, 1, modPositivo.saturation, modNegativo.saturation);
			float t2 = ModValorAl05(modificadoresDeAlterador.modificadores, 2, modPositivo.brightness, modNegativo.brightness);
			float b = Mathf.Lerp(1f, 0.775f, t);
			b = Mathf.Lerp(0f, b, t2);
			return (Interpretacion.Tono)CalcularPuntaje(b, 0.5f, 0.25f, 0.775f);
		}

		private static Interpretacion.Tono InterpretarTonoOjos(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, InterpretacionModsColor modPositivo, InterpretacionModsColor modNegativo)
		{
			ModificadoresDeAlterador modificadoresDeAlterador;
			ModificadoresDeAlterador modificadoresDeAlterador2;
			try
			{
				modificadoresDeAlterador = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_L];
				modificadoresDeAlterador2 = preparedAlteradoresDicc[DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_R];
			}
			catch (Exception)
			{
				throw;
			}
			float x = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 1, modPositivo.saturation, modNegativo.saturation);
			float t = ModValorAl05_Prom(modificadoresDeAlterador.modificadores, modificadoresDeAlterador2.modificadores, 2, modPositivo.brightness, modNegativo.brightness);
			float b = Mathf.Lerp(1f, 0.5f, x.OutPow(2f));
			b = Mathf.Lerp(0f, b, t);
			return (Interpretacion.Tono)CalcularPuntaje(b, 0.5f, 0.25f, 0.775f);
		}

		private static float ModValorAl05_Prom(float[] valoresA, float[] valoresB, int index, float modPositivo, float modNegativo)
		{
			if (valoresA == valoresB)
			{
				throw new InvalidOperationException();
			}
			float num = ModValorAl05(valoresA.GetValueOrDefault(index), modPositivo, modNegativo);
			float num2 = ModValorAl05(valoresB.GetValueOrDefault(index), modPositivo, modNegativo);
			return (num + num2) / 2f;
		}

		private static float ModValorAl05(float[] valores, int index, float modPositivo, float modNegativo)
		{
			return ModValorAl05(valores.GetValueOrDefault(index), modPositivo, modNegativo);
		}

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

		private static int ClampToPuntaje(float valor)
		{
			return ClampToPuntaje(Mathf.RoundToInt(valor));
		}

		private static int ClampToPuntaje(int valor)
		{
			if (valor < -2)
			{
				valor = -2;
			}
			if (valor > 2)
			{
				valor = 2;
			}
			return valor;
		}

		private static int CalcularPuntajeInverted(float valor, float middle, float verySmall, float veryLarge, float? ThresholdSmallOverride = null, float? ThresholdGrandeOverride = null)
		{
			if (middle <= veryLarge)
			{
				throw new NotSupportedException();
			}
			if (middle >= verySmall)
			{
				throw new NotSupportedException();
			}
			return -1 * CalcularPuntaje(valor, middle, veryLarge, verySmall, ThresholdSmallOverride, ThresholdGrandeOverride);
		}

		private static int CalcularPuntaje(float valor, float middle, float verySmall, float veryLarge, float? ThresholdSmallOverride = null, float? ThresholdGrandeOverride = null)
		{
			veryLarge = Mathf.Clamp01(veryLarge);
			verySmall = Mathf.Clamp01(verySmall);
			middle = Mathf.Clamp01(middle);
			valor = Mathf.Clamp01(valor);
			if (middle >= veryLarge)
			{
				throw new NotSupportedException();
			}
			if (middle <= verySmall)
			{
				throw new NotSupportedException();
			}
			float num = middle;
			float num2 = 1f - middle;
			float num3 = ThresholdSmallOverride ?? (num * 0.1f * 2f);
			float num4 = ThresholdGrandeOverride ?? (num2 * 0.1f * 2f);
			float num5 = middle - num3;
			float num6 = middle + num4;
			if (num5 < verySmall)
			{
				verySmall = num5;
			}
			if (num6 > veryLarge)
			{
				veryLarge = num6;
			}
			if (valor >= num5 && valor <= num6)
			{
				return 0;
			}
			if (valor > veryLarge)
			{
				return 2;
			}
			if (valor < verySmall)
			{
				return -2;
			}
			if (valor < num5)
			{
				return -1;
			}
			if (valor > num6)
			{
				return 1;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
