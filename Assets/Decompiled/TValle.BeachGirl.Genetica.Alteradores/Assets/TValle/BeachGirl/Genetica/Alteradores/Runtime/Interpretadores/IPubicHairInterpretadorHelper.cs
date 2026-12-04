using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IPubicHairInterpretadorHelper
	{
		float currentDensity { get; }

		Color colorSinModificaciones { get; }
	}
}
