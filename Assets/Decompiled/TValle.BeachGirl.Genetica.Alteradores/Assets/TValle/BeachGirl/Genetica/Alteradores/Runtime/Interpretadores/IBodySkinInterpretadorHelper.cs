using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IBodySkinInterpretadorHelper
	{
		float currentSkinTanWeigth { get; }

		float currentSkinUniformity { get; }

		Color fingerNailsSinModificaciones { get; }

		Color toeNailsSinModificaciones { get; }
	}
}
