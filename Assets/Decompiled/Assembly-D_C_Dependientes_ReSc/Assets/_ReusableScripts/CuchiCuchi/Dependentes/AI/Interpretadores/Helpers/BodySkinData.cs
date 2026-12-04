using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class BodySkinData : SkinRangesDataBase, IBodySkinRangesParaInterpretadores, IRangesParaInterpretadores, IBodySkinInterpretadorHelper
	{
		[Header("Body Skin")]
		public float currentSkinTanWeigth;

		public float currentSkinUniformity;

		public Color fingerNails;

		public Color toeNails;

		protected override IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccion => ParteDelCuerpoHumanoHelper.partesDeInteraccionCuerpoFemenino;

		float IBodySkinInterpretadorHelper.currentSkinTanWeigth => currentSkinTanWeigth;

		float IBodySkinInterpretadorHelper.currentSkinUniformity => currentSkinUniformity;

		Color IBodySkinInterpretadorHelper.fingerNailsSinModificaciones => fingerNails;

		Color IBodySkinInterpretadorHelper.toeNailsSinModificaciones => toeNails;

		public override void Generate(HelperDeInterpretadorBase helper)
		{
			base.Generate(helper);
			MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto currentConjunto = helper.controlladorDeFemalePiel.currentConjunto;
			currentSkinTanWeigth = (currentConjunto?.tanWeigth).GetValueOrDefault() * 0.8f + (currentConjunto?.varWeigth).GetValueOrDefault() * 0.2f;
			currentSkinUniformity = 1f - ((currentConjunto?.qualityWeigth).GetValueOrDefault() * 0.75f + (currentConjunto?.varWeigth).GetValueOrDefault() * 0.25f);
			fingerNails = helper.controlladorDeFemalePiel.colorDeFingerNails.colorCalculadoAlphaNormalizado;
			toeNails = helper.controlladorDeFemalePiel.colorDeToeNails.colorCalculadoAlphaNormalizado;
		}
	}
}
