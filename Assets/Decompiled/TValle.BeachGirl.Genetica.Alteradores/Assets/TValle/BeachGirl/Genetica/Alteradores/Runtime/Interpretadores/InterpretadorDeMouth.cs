using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeMouth
	{
		public const float physcisOralSize = 0.35f;

		public const float oralSuperSizeQueenProfundidadThresshold = 0.50904f;

		public const float oralSizeQueenProfundidadThresshold = 0.4242f;

		public const float oralSizeNormalProfundidadThresshold = 0.35349998f;

		public const float oralSizeSmallProfundidadThresshold = 0.29458332f;

		public const float oralSizeVerySmallProfundidadThresshold = 0.2454861f;

		public const float oralSuperSizeQueenAnchuraThresshold = 0.052519996f;

		public const float oralSizeQueenAnchuraThresshold = 0.04545f;

		public const float oralSizeNormalAnchuraThresshold = 0.0404f;

		public const float oralSizeSmallAnchuraThresshold = 0.030299999f;

		public const float oralSizeVerySmallAnchuraThresshold = 0.0202f;

		private static readonly float[] oralWorldProfundidades = new float[5] { 0.50904f, 0.4242f, 0.35349998f, 0.29458332f, 0.2454861f };

		private static readonly float[] oralWorldAnchuras = new float[5] { 0.052519996f, 0.04545f, 0.0404f, 0.030299999f, 0.0202f };

		private static readonly float[] oralProfundidadesOffsetsResult = new float[5];

		private static readonly float[] oralAnchurasOffsetsResult = new float[5];

		public const float defaultVisualFavoravility = 0.99f;

		public const float defaultTactilFavoravility = 0.99f;

		public const float defaultExposureFavoravility = 0.99f;

		public const float defaultCoitalFavoravility = 0.99f;

		public static InterpretacionDeMouth Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IEstadisticasDeHoleInterpretadorHelper holeHelper, IHoleRangesParaInterpretadores rangosDefaults, IHoleRangesParaInterpretadores rangosHelper, IFacialSkinInterpretadorHelper facialHelper)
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
			if (facialHelper == null)
			{
				throw new ArgumentNullException("facialHelper", "facialHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeMouth
			{
				width = InterHelper.GetParaGenesDefault<Interpretacion.Amplitude>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Width, 0)),
				angle = InterHelper.GetParaGenesDefault<Interpretacion.AngleDirection>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Angle, 0, inverted: true)),
				cornerAngle = InterHelper.GetParaGenesDefault<Interpretacion.AngleDirection>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Corner_Of_The_Mouth, 0)),
				curves = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Curves, 0)),
				heart = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lips_Heart, 0)),
				edgeDefine = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Edge_Define, 0)),
				topPeak = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Top_Peak, 0)),
				upperCurves = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Curves, 0)),
				upperLipMiddleThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Middle_Fill, 0)),
				upperLipThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Tone, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Size, 0, 0, inverted1: true)),
				lowerLipThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Tone, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Size, 0, 0, inverted1: true)),
				lowerLipWidth = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Width, 0)),
				lowerDepth = InterHelper.GetParaGenesDefault<Interpretacion.Depth>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Depth, 0, inverted: true)),
				grooveDepth = InterHelper.GetParaGenesDefault<Interpretacion.Depth>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Depth, 0)),
				grooveAngle = InterHelper.GetParaGenesDefault<Interpretacion.AngleDirection>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Angle, 0)),
				grooveTone = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Tone, 0)),
				grooveWidth = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Width, 0)),
				lipstick = InterHelper.InterpretarColorAlpha(facialHelper.lipstickColorSinModificaciones),
				profundidad = BocaSizeProfundidad(holeHelper),
				anchura = BocaSizeAnchura(holeHelper),
				difficulty = 
				{
					painSensitivity = InterHelper.GetSensibilidad(rangosDefaults.oralPainSensibilidad_MinWorldRango_Tactil, rangosDefaults.oralPainSensibilidad_MinWorldRango_Coital, rangosHelper.oralPainSensibilidad_MinWorldRango_Tactil, rangosHelper.oralPainSensibilidad_MinWorldRango_Coital, inverted: false),
					pleasureSensitivity = InterHelper.GetSensibilidadConDistance(rangosDefaults.oralPleasureSensibilidad_MinWorldRango_Tactil, rangosDefaults.oralPleasureSensibilidad_MinWorldRango_Coital, rangosHelper.oralPleasureSensibilidad_MinWorldRango_Tactil, rangosHelper.oralPleasureSensibilidad_MinWorldRango_Coital, rangosDefaults.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosDefaults.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, rangosHelper.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil, rangosHelper.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital, inverted: false),
					painGain = InterHelper.GetGain(rangosDefaults.oralPainGain_MaxGeneracion, rangosDefaults.oralPainGain_MaxGeneracion_Coital, rangosHelper.oralPainGain_MaxGeneracion, rangosHelper.oralPainGain_MaxGeneracion_Coital),
					pleasureGain = InterHelper.GetGain(rangosDefaults.oralPleasureGain_MaxGeneracion, rangosDefaults.oralPleasureGain_MaxGeneracion_Coital, rangosHelper.oralPleasureGain_MaxGeneracion, rangosHelper.oralPleasureGain_MaxGeneracion_Coital),
					anoyanceGain = InterHelper.GetGain(rangosDefaults.oralRageGain_MaxGeneracion, rangosDefaults.oralRageGain_MaxGeneracion_Coital, rangosHelper.oralRageGain_MaxGeneracion, rangosHelper.oralRageGain_MaxGeneracion_Coital),
					maxPleasure = InterHelper.GetMaxValue(rangosDefaults.oralPleasure_MaxValue_Tactil, rangosDefaults.oralPleasure_MaxValue_Coital, rangosHelper.oralPleasure_MaxValue_Tactil, rangosHelper.oralPleasure_MaxValue_Coital),
					favorabilityRequirementVisual = InterHelper.GetFavorability(rangosDefaults.oralVisualFavoravility, rangosHelper.oralVisualFavoravility),
					favorabilityRequirementTactile = InterHelper.GetFavorability(rangosDefaults.oralTactilFavoravility, rangosHelper.oralTactilFavoravility),
					favorabilityRequirementExposure = InterHelper.GetFavorability(rangosDefaults.oralExposureFavoravility, rangosHelper.oralExposureFavoravility),
					favorabilityRequirementCoital = InterHelper.GetFavorability(rangosDefaults.oralCoitalFavoravility, rangosHelper.oralCoitalFavoravility)
				}
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeMouth interpretacion, out Color lipstickColor)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Width, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.width));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Angle, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.angle), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Corner_Of_The_Mouth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.cornerAngle));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Mouth_Curves, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.curves));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lips_Heart, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.heart));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Edge_Define, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.edgeDefine));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Top_Peak, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.topPeak));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Curves, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperCurves));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Middle_Fill, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperLipMiddleThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Tone, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperLipThickness), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Size, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperLipThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Tone, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lowerLipThickness), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Size, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lowerLipThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Width, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lowerLipWidth));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Lower_Depth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lowerDepth), inverted: true);
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Depth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.grooveDepth));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Angle, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.grooveAngle));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Tone, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.grooveTone));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Groove_Width, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.grooveWidth));
			lipstickColor = InterHelper.InterpretarColorAlpha_Inverse(interpretacion.lipstick);
		}

		private static Interpretacion.HoleDepth BocaSizeProfundidad(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.OralProfundidadRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, oralWorldProfundidades, oralProfundidadesOffsetsResult);
			return InterHelper.GetProfundidadConOffsetDeEstados(oralProfundidadesOffsetsResult);
		}

		private static Interpretacion.Tightness BocaSizeAnchura(IEstadisticasDeHoleInterpretadorHelper helper)
		{
			helper.OralAnchuraRangoDeSufrimiento(out var offsetGetter, out var rangoLocalCoitalPene, out var holeScale);
			InterHelper.OffsetMany(offsetGetter, rangoLocalCoitalPene, holeScale, oralWorldAnchuras, oralAnchurasOffsetsResult);
			return InterHelper.GetTightnessConOffsetDeEstados(oralAnchurasOffsetsResult);
		}
	}
}
