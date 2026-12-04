using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class FacialSkinData : SkinRangesDataBase, IFacialSkinRangesParaInterpretadores, IRangesParaInterpretadores, IFacialSkinInterpretadorHelper, IEyesInterpretadorHelper, ICejasInterpretadorHelper
	{
		public float currentEyeShadowWeigth;

		public float currentCheeksMakeUpWeigth;

		public Color lipstickColor;

		public Color irisColorL;

		public Color irisColorR;

		public Color cejasColor;

		protected override IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccion => ParteDelCuerpoHumanoHelper.partesDeInteraccionRostro;

		float IFacialSkinInterpretadorHelper.currentEyeShadowWeigth => currentEyeShadowWeigth;

		float IFacialSkinInterpretadorHelper.currentCheeksMakeUpWeigth => currentCheeksMakeUpWeigth;

		Color IFacialSkinInterpretadorHelper.lipstickColorSinModificaciones => lipstickColor;

		Color IEyesInterpretadorHelper.irisColorLSinModificaciones => irisColorL;

		Color IEyesInterpretadorHelper.irisColorRSinModificaciones => irisColorR;

		Color ICejasInterpretadorHelper.colorDeCejasSinModificaciones => cejasColor;

		public override void Generate(HelperDeInterpretadorBase helper)
		{
			base.Generate(helper);
			MapaSingletonDeFemaleMakeUp.MakeUpItem currentMakeUp = helper.controlladorDeFemaleMakeUp.currentMakeUp;
			currentEyeShadowWeigth = (currentMakeUp?.eyeShadowWeigth).GetValueOrDefault();
			currentCheeksMakeUpWeigth = (currentMakeUp?.cheeksWeigth).GetValueOrDefault();
			lipstickColor = helper.controlladorDeFemalePiel.colorDeLabiosSinModificaciones;
			irisColorL = helper.controlladorDeEyeAdvanceColores.colorDeOjoL.colorCalculadoAlphaNormalizado;
			irisColorR = helper.controlladorDeEyeAdvanceColores.colorDeOjoR.colorCalculadoAlphaNormalizado;
			cejasColor = helper.ControlladorDeFemaleCejasApariencia.colorDeCejasSinModificaciones;
		}
	}
}
