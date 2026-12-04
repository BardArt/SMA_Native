using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class HairData : IHairInterpretadorHelper
	{
		public float currentLengthWeigth;

		public Color color;

		float IHairInterpretadorHelper.currentLengthWeigth => currentLengthWeigth;

		Color IHairInterpretadorHelper.colorSinModificaciones => color;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			currentLengthWeigth = Mathf.InverseLerp(0f, 0.5f, (helper.controlladorDeCabelloGpu.currentStilo?.largo).GetValueOrDefault());
			color = helper.controlladorDeCabelloGpu.colorDeGpuHair.colorCalculadoAlphaNormalizado;
		}
	}
}
