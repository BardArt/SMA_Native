using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface ISenosInterpretadorHelper
	{
		float currentSubjectiveAureolaSize { get; }

		float currentSubjectiveNippleSize { get; }

		float minBrightness { get; }

		float maxBrightness { get; }

		Color colorDePezonesSinModificaciones { get; }
	}
}
