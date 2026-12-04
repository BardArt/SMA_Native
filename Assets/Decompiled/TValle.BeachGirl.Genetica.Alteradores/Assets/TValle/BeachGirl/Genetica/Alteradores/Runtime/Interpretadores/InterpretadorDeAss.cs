using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeAss
	{
		public const float nalgaScaleMiddle = 0.15f;

		public const float nalgaScaleAxisMiddle = 0.5f;

		public const float nalgaDesplazaminetoZMiddle = 0.25f;

		public static InterpretacionDeAss Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, INalgasRangesParaInterpretadores rangosDefaults, INalgasRangesParaInterpretadores rangosHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (rangosHelper == null)
			{
				throw new ArgumentNullException("rangosHelper", "rangosHelper null reference.");
			}
			if (rangosDefaults == null)
			{
				throw new ArgumentNullException("rangosDefaults", "rangosDefaults null reference.");
			}
			if (rangosHelper == rangosDefaults)
			{
				throw new InvalidOperationException();
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterpretacionDeAss result = default(InterpretacionDeAss);
			InterpretarNalgas(preparedAlteradoresAparienciaDicc, out var size, out var proyeccion);
			result.size = size;
			result.projection = proyeccion;
			result.anusGap = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_R, 0, 0));
			result.sagginess = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_L, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_R, 0, 0, inverted1: true, inverted2: true));
			result.difficulty = InterHelper.InterpretarDificultad(rangosDefaults, rangosHelper);
			return result;
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeAss interpretacion)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			float paraGenesNoCentrados_Inverse = InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.size, 0.15f);
			float paraGenesNoCentrados_Inverse2 = InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.size, 0.15f);
			float paraGenesNoCentrados_Inverse3 = InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.size, 0.15f);
			float paraGenesDefault_Inverse = InterHelper.GetParaGenesDefault_Inverse(interpretacion.projection);
			paraGenesNoCentrados_Inverse3 = MathfExtension.LerpConMedio(Mathf.Clamp01(paraGenesNoCentrados_Inverse3 * 0.666f), paraGenesNoCentrados_Inverse3, Mathf.Clamp01(paraGenesNoCentrados_Inverse3 * 1.5f), paraGenesDefault_Inverse);
			paraGenesNoCentrados_Inverse2 = MathfExtension.LerpConMedio(Mathf.Clamp01(paraGenesNoCentrados_Inverse2 * 1.333333f), paraGenesNoCentrados_Inverse2, Mathf.Clamp01(paraGenesNoCentrados_Inverse2 * 0.75f), paraGenesDefault_Inverse);
			paraGenesNoCentrados_Inverse = MathfExtension.LerpConMedio(Mathf.Clamp01(paraGenesNoCentrados_Inverse * 1.333333f), paraGenesNoCentrados_Inverse, Mathf.Clamp01(paraGenesNoCentrados_Inverse * 0.75f), paraGenesDefault_Inverse);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 1, paraGenesNoCentrados_Inverse);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 1, paraGenesNoCentrados_Inverse);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 2, paraGenesNoCentrados_Inverse2);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 2, paraGenesNoCentrados_Inverse2);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 3, paraGenesNoCentrados_Inverse3);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 3, paraGenesNoCentrados_Inverse3);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.anusGap));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.anusGap));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.sagginess), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Suavizador_Nalga_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.sagginess), inverted: true);
		}

		private static void InterpretarNalgas(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc, out Interpretacion.Size size, out Interpretacion.Capacidad proyeccion)
		{
			float modDeAlteradorND = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 0);
			float modDeAlteradorND2 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 0);
			float middle = (modDeAlteradorND + modDeAlteradorND2) / 2f;
			float modDeAlteradorND3 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 1);
			float modDeAlteradorND4 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 1);
			float num = (modDeAlteradorND3 + modDeAlteradorND4) / 2f;
			float modDeAlteradorND5 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 2);
			float modDeAlteradorND6 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 2);
			float num2 = (modDeAlteradorND5 + modDeAlteradorND6) / 2f;
			float modDeAlteradorND7 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 3);
			float modDeAlteradorND8 = InterHelper.GetModDeAlteradorND(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 3);
			float num3 = (modDeAlteradorND7 + modDeAlteradorND8) / 2f;
			float value = Mathf.Pow(num * num2 * num3, 1f / 3f);
			float t = MathfExtension.InverseLerpConMedio(0f, 0.5f, 1f, value);
			float geneWeigth = MathfExtension.LerpConMedio(0f, middle, 1f, t);
			size = InterHelper.GetParaGenesNoCentrados<Interpretacion.Size>(geneWeigth, 0.15f);
			float value2 = num3;
			float value3 = Mathf.Pow(num * num2, 0.5f);
			float t2 = MathfExtension.InverseLerpConMedio(0f, 0.5f, 1f, value2);
			float t3 = MathfExtension.InverseLerpConMedio(0f, 0.5f, 1f, value3);
			value2 = MathfExtension.LerpConMedio(0f, middle, 1f, t2);
			value3 = MathfExtension.LerpConMedio(0f, middle, 1f, t3);
			value2 = Mathf.InverseLerp(-1f, 1f, value2 - value3);
			proyeccion = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(value2);
		}
	}
}
