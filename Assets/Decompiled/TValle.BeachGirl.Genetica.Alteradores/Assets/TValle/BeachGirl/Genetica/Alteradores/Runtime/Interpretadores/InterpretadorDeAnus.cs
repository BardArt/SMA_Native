using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeAnus
	{
		public const float maxDesgastePorApertura = 0.333f;

		public const float desgasteGeneWMiddle = 0.2f;

		public const float physcisAnalSize = 0.2183122f;

		public const float analSuperSizeQueenProfundidadThresshold = 0.3175133f;

		public const float analSizeQueenProfundidadThresshold = 0.2645944f;

		public const float analSizeNormalProfundidadThresshold = 0.22049533f;

		public const float analSizeSmallProfundidadThresshold = 0.18374604f;

		public const float analSizeVerySmallProfundidadThresshold = 0.15312175f;

		public const float analSuperSizeQueenAnchuraThresshold = 0.052519996f;

		public const float analSizeQueenAnchuraThresshold = 0.04545f;

		public const float analSizeNormalAnchuraThresshold = 0.0404f;

		public const float analSizeSmallAnchuraThresshold = 0.030299999f;

		public const float analSizeVerySmallAnchuraThresshold = 0.0202f;

		private static readonly float[] analWorldProfundidades = new float[5] { 0.3175133f, 0.2645944f, 0.22049533f, 0.18374604f, 0.15312175f };

		private static readonly float[] analWorldAnchuras = new float[5] { 0.052519996f, 0.04545f, 0.0404f, 0.030299999f, 0.0202f };

		private static readonly float[] analProfundidadesOffsetsResult = new float[5];

		private static readonly float[] analAnchurasOffsetsResult = new float[5];

		public static InterpretacionDeAnus Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IEstadisticasDeHoleInterpretadorHelper holeHelper, IHoleRangesParaInterpretadores rangosDefaults, IHoleRangesParaInterpretadores rangosHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (holeHelper == null)
			{
				throw new ArgumentNullException("holeHelper", "holeHelper null reference.");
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
			return new InterpretacionDeAnus
			{
				size = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Anus, 0)),
				opening = InterHelper.GetParaGenesNoCentrados<Interpretacion.Opening>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusDesgaste, 0), 0.2f),
				profundidad = AnoSizeProfundidad(holeHelper),
				anchura = AnoSizeAnchura(holeHelper),
				difficulty = 
				{
					painSensitivity = InterHelper.GetSensibilidad(rangosDefaults.analPainSensibilidad_MinWorldRango_Tactil, rangosDefaults.analPainSensibilidad_MinWorldRango_Coital, rangosHelper.analPainSensibilidad_MinWorldRango_Tactil, rangosHelper.analPainSensibilidad_MinWorldRango_Coital, inverted: false),
					pleasureSensitivity = InterHelper.GetSensibilidadConDistance(rangosDefaults.analPleasureSensibilidad_MinWorldRango_Tactil, rangosDefaults.analPleasureSensibilidad_MinWorldRango_Coital, rangosHelper.analPleasureSensibilidad_MinWorldRango_Tactil, rangosHelper.analPleasureSensibilidad_MinWorldRango_Coital, rangosDefaults.analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosDefaults.analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, rangosHelper.analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosHelper.analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, inverted: false),
					painGain = InterHelper.GetGain(rangosDefaults.analPainGain_MaxGeneracion, rangosDefaults.analPainGain_MaxGeneracion_Coital, rangosHelper.analPainGain_MaxGeneracion, rangosHelper.analPainGain_MaxGeneracion_Coital),
					pleasureGain = InterHelper.GetGain(rangosDefaults.analPleasureGain_MaxGeneracion, rangosDefaults.analPleasureGain_MaxGeneracion_Coital, rangosHelper.analPleasureGain_MaxGeneracion, rangosHelper.analPleasureGain_MaxGeneracion_Coital),
					anoyanceGain = InterHelper.GetGain(rangosDefaults.analRageGain_MaxGeneracion, rangosDefaults.analRageGain_MaxGeneracion_Coital, rangosHelper.analRageGain_MaxGeneracion, rangosHelper.analRageGain_MaxGeneracion_Coital),
					maxPleasure = InterHelper.GetMaxValue(rangosDefaults.analPleasure_MaxValue_Tactil, rangosDefaults.analPleasure_MaxValue_Coital, rangosHelper.analPleasure_MaxValue_Tactil, rangosHelper.analPleasure_MaxValue_Coital),
					favorabilityRequirementVisual = InterHelper.GetFavorability(rangosDefaults.analVisualFavoravility, rangosHelper.analVisualFavoravility),
					favorabilityRequirementTactile = InterHelper.GetFavorability(rangosDefaults.analTactilFavoravility, rangosHelper.analTactilFavoravility),
					favorabilityRequirementExposure = InterHelper.GetFavorability(rangosDefaults.analExposureFavoravility, rangosHelper.analExposureFavoravility),
					favorabilityRequirementCoital = InterHelper.GetFavorability(rangosDefaults.analCoitalFavoravility, rangosHelper.analCoitalFavoravility)
				}
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeAnus interpretacion)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Anus, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.size));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusDesgaste, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.opening, 0.2f));
		}

		private static Interpretacion.HoleDepth AnoSizeProfundidad(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.AnalProfundidadRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, analWorldProfundidades, analProfundidadesOffsetsResult);
			return InterHelper.GetProfundidadConOffsetDeEstados(analProfundidadesOffsetsResult);
		}

		private static Interpretacion.Tightness AnoSizeAnchura(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.AnalAnchuraRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, analWorldAnchuras, analAnchurasOffsetsResult);
			return InterHelper.GetTightnessConOffsetDeEstados(analAnchurasOffsetsResult);
		}
	}
}
