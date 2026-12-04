using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeVag
	{
		public const float physcisVagSize = 0.1752038f;

		public const float vaginalSuperSizeQueenProfundidadThresshold = 0.2548164f;

		public const float vaginalSizeQueenProfundidadThresshold = 0.21234702f;

		public const float vaginalSizeNormalProfundidadThresshold = 0.17695583f;

		public const float vaginalSizeSmallProfundidadThresshold = 0.14746319f;

		public const float vaginalSizeVerySmallProfundidadThresshold = 0.122885995f;

		public const float vaginalSuperSizeQueenAnchuraThresshold = 0.052519996f;

		public const float vaginalSizeQueenAnchuraThresshold = 0.04545f;

		public const float vaginalSizeNormalAnchuraThresshold = 0.0404f;

		public const float vaginalSizeSmallAnchuraThresshold = 0.030299999f;

		public const float vaginalSizeVerySmallAnchuraThresshold = 0.0202f;

		private static readonly float[] vaginalWorldProfundidades = new float[5] { 0.2548164f, 0.21234702f, 0.17695583f, 0.14746319f, 0.122885995f };

		private static readonly float[] vaginalWorldAnchuras = new float[5] { 0.052519996f, 0.04545f, 0.0404f, 0.030299999f, 0.0202f };

		private static readonly float[] vaginalProfundidadesOffsetsResult = new float[5];

		private static readonly float[] vaginalAnchurasOffsetsResult = new float[5];

		public const float maxDesgastePorApertura = 0.666f;

		public const float desgasteGeneWMiddle = 0.45f;

		public static InterpretacionDeVag Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IEstadisticasDeHoleInterpretadorHelper holeHelper, IHoleRangesParaInterpretadores rangosDefaults, IHoleRangesParaInterpretadores rangosHelper)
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
			return new InterpretacionDeVag
			{
				lipsOpening = InterHelper.GetParaGenesNoCentrados<Interpretacion.Opening>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagDesgaste, 0), 0.45f),
				outerLabiaThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagLabia, 0)),
				outerLabiaFat = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagLabia, 1)),
				clitLength = InterHelper.GetParaGenesDefault<Interpretacion.Length>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BaseClitoris, 0)),
				clitExtrude = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PuntaClitoris, 0)),
				innerLabiaThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradoresD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoAltos, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoBajos, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroAltos, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroBajos, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroMedios, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoMedios, 0, 0, 0, 0, 0, 0)),
				profundidad = VagSizeProfundidad(holeHelper),
				anchura = VagSizeAnchura(holeHelper),
				difficulty = 
				{
					painSensitivity = InterHelper.GetSensibilidad(rangosDefaults.vaginalPainSensibilidad_MinWorldRango_Tactil, rangosDefaults.vaginalPainSensibilidad_MinWorldRango_Coital, rangosHelper.vaginalPainSensibilidad_MinWorldRango_Tactil, rangosHelper.vaginalPainSensibilidad_MinWorldRango_Coital, inverted: false),
					pleasureSensitivity = InterHelper.GetSensibilidadConDistance(rangosDefaults.vaginalPleasureSensibilidad_MinWorldRango_Tactil, rangosDefaults.vaginalPleasureSensibilidad_MinWorldRango_Coital, rangosHelper.vaginalPleasureSensibilidad_MinWorldRango_Tactil, rangosHelper.vaginalPleasureSensibilidad_MinWorldRango_Coital, rangosDefaults.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosDefaults.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, rangosHelper.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosHelper.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, inverted: false),
					painGain = InterHelper.GetGain(rangosDefaults.vaginalPainGain_MaxGeneracion, rangosDefaults.vaginalPainGain_MaxGeneracion_Coital, rangosHelper.vaginalPainGain_MaxGeneracion, rangosHelper.vaginalPainGain_MaxGeneracion_Coital),
					pleasureGain = InterHelper.GetGain(rangosDefaults.vaginalPleasureGain_MaxGeneracion, rangosDefaults.vaginalPleasureGain_MaxGeneracion_Coital, rangosHelper.vaginalPleasureGain_MaxGeneracion, rangosHelper.vaginalPleasureGain_MaxGeneracion_Coital),
					anoyanceGain = InterHelper.GetGain(rangosDefaults.vaginalRageGain_MaxGeneracion, rangosDefaults.vaginalRageGain_MaxGeneracion_Coital, rangosHelper.vaginalRageGain_MaxGeneracion, rangosHelper.vaginalRageGain_MaxGeneracion_Coital),
					maxPleasure = InterHelper.GetMaxValue(rangosDefaults.vaginalPleasure_MaxValue_Tactil, rangosDefaults.vaginalPleasure_MaxValue_Coital, rangosHelper.vaginalPleasure_MaxValue_Tactil, rangosHelper.vaginalPleasure_MaxValue_Coital),
					favorabilityRequirementVisual = InterHelper.GetFavorability(rangosDefaults.vaginalVisualFavoravility, rangosHelper.vaginalVisualFavoravility),
					favorabilityRequirementTactile = InterHelper.GetFavorability(rangosDefaults.vaginalTactilFavoravility, rangosHelper.vaginalTactilFavoravility),
					favorabilityRequirementExposure = InterHelper.GetFavorability(rangosDefaults.vaginalExposureFavoravility, rangosHelper.vaginalExposureFavoravility),
					favorabilityRequirementCoital = InterHelper.GetFavorability(rangosDefaults.vaginalCoitalFavoravility, rangosHelper.vaginalCoitalFavoravility)
				}
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeVag interpretacion)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagDesgaste, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.lipsOpening, 0.45f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagLabia, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.outerLabiaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_VagLabia, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.outerLabiaFat));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BaseClitoris, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.clitLength));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PuntaClitoris, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.clitExtrude));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoAltos, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoBajos, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroAltos, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroBajos, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroMedios, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoMedios, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.innerLabiaThickness));
		}

		private static Interpretacion.HoleDepth VagSizeProfundidad(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.VaginalProfundidadRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, vaginalWorldProfundidades, vaginalProfundidadesOffsetsResult);
			return InterHelper.GetProfundidadConOffsetDeEstados(vaginalProfundidadesOffsetsResult);
		}

		private static Interpretacion.Tightness VagSizeAnchura(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.VaginalAnchuraRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, vaginalWorldAnchuras, vaginalAnchurasOffsetsResult);
			return InterHelper.GetTightnessConOffsetDeEstados(vaginalAnchurasOffsetsResult);
		}
	}
}
