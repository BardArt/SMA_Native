using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores.Clases
{
	[Obsolete("devidir en varios", true)]
	public class InterpretadorDePersonalidad
	{
		public const float vaginalSuperSizeQueenProfundidadThresshold = 0.19999999f;

		public const float vaginalSizeQueenProfundidadThresshold = 0.14999999f;

		public const float vaginalSizeNormalProfundidadThresshold = 0.099999994f;

		public const float vaginalSizeSmallProfundidadThresshold = 0.08f;

		public const float vaginalSizeVerySmallProfundidadThresshold = 0.06f;

		public const float analSuperSizeQueenProfundidadThresshold = 0.19999999f;

		public const float analSizeQueenProfundidadThresshold = 0.14999999f;

		public const float analSizeNormalProfundidadThresshold = 0.099999994f;

		public const float analSizeSmallProfundidadThresshold = 0.08f;

		public const float analSizeVerySmallProfundidadThresshold = 0.06f;

		public const float oralSuperSizeQueenProfundidadThresshold = 0.19999999f;

		public const float oralSizeQueenProfundidadThresshold = 0.14999999f;

		public const float oralSizeNormalProfundidadThresshold = 0.099999994f;

		public const float oralSizeSmallProfundidadThresshold = 0.08f;

		public const float oralSizeVerySmallProfundidadThresshold = 0.06f;

		public const float vaginalSuperSizeQueenAnchuraThresshold = 0.049999997f;

		public const float vaginalSizeQueenAnchuraThresshold = 0.04f;

		public const float vaginalSizeNormalAnchuraThresshold = 0.03f;

		public const float vaginalSizeSmallAnchuraThresshold = 0.0266f;

		public const float vaginalSizeVerySmallAnchuraThresshold = 0.0224f;

		public const float analSuperSizeQueenAnchuraThresshold = 0.049999997f;

		public const float analSizeQueenAnchuraThresshold = 0.04f;

		public const float analSizeNormalAnchuraThresshold = 0.03f;

		public const float analSizeSmallAnchuraThresshold = 0.0266f;

		public const float analSizeVerySmallAnchuraThresshold = 0.0224f;

		public const float oralSuperSizeQueenAnchuraThresshold = 0.049999997f;

		public const float oralSizeQueenAnchuraThresshold = 0.04f;

		public const float oralSizeNormalAnchuraThresshold = 0.03f;

		public const float oralSizeSmallAnchuraThresshold = 0.0266f;

		public const float oralSizeVerySmallAnchuraThresshold = 0.0224f;

		public const float vaginalAceptanceMod = 0.5f;

		public const float analAceptanceMod = 0.45f;

		public const float oralAceptanceMod = 0.55f;

		public const float beingWatchedAceptanceMod = 0.55f;

		public const float beingWatchedPrivatesAceptanceMod = 0.45f;

		public const float beingTouchedAceptanceMod = 0.55f;

		public const float beingTouchedPrivatesAceptanceMod = 0.45f;

		public const float undressAceptanceMod = 0.55f;

		public const float undressPrivatesAceptanceMod = 0.45f;

		private static readonly float[] vaginalProfundidades = new float[5] { 0.19999999f, 0.14999999f, 0.099999994f, 0.08f, 0.06f };

		private static readonly float[] analProfundidades = new float[5] { 0.19999999f, 0.14999999f, 0.099999994f, 0.08f, 0.06f };

		private static readonly float[] oralProfundidades = new float[5] { 0.19999999f, 0.14999999f, 0.099999994f, 0.08f, 0.06f };

		private static readonly float[] vaginalAnchuras = new float[5] { 0.049999997f, 0.04f, 0.03f, 0.0266f, 0.0224f };

		private static readonly float[] analAnchuras = new float[5] { 0.049999997f, 0.04f, 0.03f, 0.0266f, 0.0224f };

		private static readonly float[] oralAnchuras = new float[5] { 0.049999997f, 0.04f, 0.03f, 0.0266f, 0.0224f };

		private static readonly float[] vaginalProfundidadesOffsetsResult = new float[5];

		private static readonly float[] analProfundidadesOffsetsResult = new float[5];

		private static readonly float[] oralProfundidadesOffsetsResult = new float[5];

		private static readonly float[] vaginalAnchurasOffsetsResult = new float[5];

		private static readonly float[] analAnchurasOffsetsResult = new float[5];

		private static readonly float[] oralAnchurasOffsetsResult = new float[5];

		[Obsolete("devidir en varios", true)]
		public static InterpretacionDePersonalidad_DELETE Interpretar(IPersonalidadInterpretadorHelperOLD helper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			return new InterpretacionDePersonalidad_DELETE
			{
				vaginalConsent = VagConsent(helper),
				analConsent = AnalConsent(helper),
				oralConsent = OralConsent(helper),
				watchedConsent = WatchedConsent(helper),
				watchedPrivatesConsent = WatchedPrivatesConsent(helper),
				touchedConsent = TouchedConsent(helper),
				touchedPrivatesConsent = TouchedPrivatesConsent(helper),
				undressedConsent = UndressedConsent(helper),
				undressedPrivatesConsent = UndressedPrivatesConsent(helper)
			};
		}

		private static Interpretacion.Capacidad VagConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.VaginalConsentOffset(0.5f));
		}

		private static Interpretacion.Capacidad AnalConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.AnalConsentOffset(0.45f));
		}

		private static Interpretacion.Capacidad OralConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.OralConsentOffset(0.55f));
		}

		private static Interpretacion.Capacidad WatchedConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.BeingWatchedConsentOffset(0.55f));
		}

		private static Interpretacion.Capacidad WatchedPrivatesConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.BeingWatchedInPrivatesConsentOffset(0.45f));
		}

		private static Interpretacion.Capacidad TouchedConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.BeingTouchedConsentOffset(0.55f));
		}

		private static Interpretacion.Capacidad TouchedPrivatesConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.BeingTouchedInPrivatesConsentOffset(0.45f));
		}

		private static Interpretacion.Capacidad UndressedConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.UndressConsentOffset(0.55f));
		}

		private static Interpretacion.Capacidad UndressedPrivatesConsent(IPersonalidadInterpretadorHelperOLD helper)
		{
			return GetCapacidadConOffset(helper.UndressPrivatesConsentOffset(0.45f));
		}

		private static Interpretacion.Capacidad GetCapacidadConOffset(float offset)
		{
			if (offset >= 1.5f)
			{
				return Interpretacion.Capacidad.veryHigh;
			}
			if (offset >= 1.25f)
			{
				return Interpretacion.Capacidad.high;
			}
			if (offset >= 1f)
			{
				return Interpretacion.Capacidad.medium;
			}
			if (offset >= 0.8f)
			{
				return Interpretacion.Capacidad.low;
			}
			return Interpretacion.Capacidad.veryLow;
		}

		private static Interpretacion.Size GetCapacidadConOffsetDeEstados(float[] results)
		{
			if (results[0] < 1f)
			{
				return Interpretacion.Size.veryLarge;
			}
			if (results[1] < 1f)
			{
				return Interpretacion.Size.large;
			}
			if (results[2] < 1f)
			{
				return Interpretacion.Size.normal;
			}
			if (results[3] < 1f)
			{
				return Interpretacion.Size.small;
			}
			return Interpretacion.Size.verySmall;
		}

		private static Interpretacion.Size VagSizeProfundidad(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.VaginalProfundidadOffset(0.5f, vaginalProfundidades, vaginalProfundidadesOffsetsResult);
			return GetCapacidadConOffsetDeEstados(vaginalProfundidadesOffsetsResult);
		}

		private static Interpretacion.Size AnoSizeProfundidad(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.AnalProfundidadOffset(0.45f, analProfundidades, analProfundidadesOffsetsResult);
			return GetCapacidadConOffsetDeEstados(analProfundidadesOffsetsResult);
		}

		private static Interpretacion.Size BocaSizeProfundidad(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.OralProfundidadOffset(0.55f, oralProfundidades, oralProfundidadesOffsetsResult);
			return GetCapacidadConOffsetDeEstados(oralProfundidadesOffsetsResult);
		}

		private static Interpretacion.Size VagSizeAnchura(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.VaginalAnchuraOffset(0.5f, vaginalAnchuras, vaginalAnchurasOffsetsResult);
			return GetCapacidadConOffsetDeEstados(vaginalAnchurasOffsetsResult);
		}

		private static Interpretacion.Size AnoSizeAnchura(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.AnalAnchuraOffset(0.45f, analAnchuras, analAnchurasOffsetsResult);
			return GetCapacidadConOffsetDeEstados(analAnchurasOffsetsResult);
		}

		private static Interpretacion.Size BocaSizeAnchura(IPersonalidadInterpretadorHelperOLD helper)
		{
			helper.OralAnchuraOffset(0.55f, oralAnchuras, oralAnchurasOffsetsResult);
			return GetCapacidadConOffsetDeEstados(oralAnchurasOffsetsResult);
		}
	}
}
