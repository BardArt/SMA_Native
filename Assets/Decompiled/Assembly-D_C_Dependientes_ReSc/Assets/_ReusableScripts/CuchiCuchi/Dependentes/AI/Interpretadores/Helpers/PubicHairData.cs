using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class PubicHairData : IPubicHairInterpretadorHelper
	{
		public float currentDensity;

		public Color color;

		float IPubicHairInterpretadorHelper.currentDensity => currentDensity;

		Color IPubicHairInterpretadorHelper.colorSinModificaciones => color;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			currentDensity = Mathf.Clamp01((helper.controlladorDeFemalePubesApariencia.currentConjunto?.densidadSubjetiva).GetValueOrDefault());
			color = helper.controlladorDeFemalePubesApariencia.colorDePubesSinModificaciones;
		}
	}
}
