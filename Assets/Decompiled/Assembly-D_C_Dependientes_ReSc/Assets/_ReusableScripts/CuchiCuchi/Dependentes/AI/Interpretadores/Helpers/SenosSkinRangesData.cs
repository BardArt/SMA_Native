using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class SenosSkinRangesData : SkinRangesDataBase, ISenosRangesParaInterpretadores, IRangesParaInterpretadores, ISenosInterpretadorHelper
	{
		public Color colorDePezones;

		public float currentSubjectiveAureolaSize;

		public float currentSubjectiveNippleSize;

		protected override IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccion => ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos;

		Color ISenosInterpretadorHelper.colorDePezonesSinModificaciones => colorDePezones;

		float ISenosInterpretadorHelper.minBrightness => 0.3f;

		float ISenosInterpretadorHelper.maxBrightness => 0.75f;

		float ISenosInterpretadorHelper.currentSubjectiveAureolaSize => currentSubjectiveAureolaSize;

		float ISenosInterpretadorHelper.currentSubjectiveNippleSize => currentSubjectiveNippleSize;

		public override void Generate(HelperDeInterpretadorBase helper)
		{
			base.Generate(helper);
			colorDePezones = helper.controlladorDeFemalePiel.colorDePezonesSinModificaciones;
			currentSubjectiveAureolaSize = helper.controlladorDeFemalePiel.currentConjuntoDePezones.radioAureolaSubjetivo;
			currentSubjectiveNippleSize = helper.controlladorDeFemalePiel.currentConjuntoDePezones.sizePezonSubjetivo;
		}
	}
}
