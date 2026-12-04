using System;
using System.Collections.Generic;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("devidir en varios", true)]
	public interface IPersonalidadInterpretadorHelperOLD
	{
		void VaginalProfundidadOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		void AnalProfundidadOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		void OralProfundidadOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		void VaginalAnchuraOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		void AnalAnchuraOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		void OralAnchuraOffset(float aceptanceMod, IReadOnlyList<float> penetrationDistances, IList<float> offsetResult);

		float VaginalConsentOffset(float aceptanceMod);

		float AnalConsentOffset(float aceptanceMod);

		float OralConsentOffset(float aceptanceMod);

		float BeingWatchedConsentOffset(float aceptanceMod);

		float BeingWatchedInPrivatesConsentOffset(float aceptanceMod);

		float BeingTouchedConsentOffset(float aceptanceMod);

		float BeingTouchedInPrivatesConsentOffset(float aceptanceMod);

		float UndressConsentOffset(float aceptanceMod);

		float UndressPrivatesConsentOffset(float aceptanceMod);
	}
}
