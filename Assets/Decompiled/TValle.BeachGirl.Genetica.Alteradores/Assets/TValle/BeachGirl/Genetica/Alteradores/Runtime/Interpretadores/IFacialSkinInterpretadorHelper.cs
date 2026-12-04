using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IFacialSkinInterpretadorHelper
	{
		float currentEyeShadowWeigth { get; }

		float currentCheeksMakeUpWeigth { get; }

		Color lipstickColorSinModificaciones { get; }
	}
}
