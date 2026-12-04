using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class DeseosData : IDeseosInterpretadorHelper
	{
		public float facialInitial;

		public float crotchInitial;

		public float assInitial;

		public float facialGain;

		public float crotchGain;

		public float assGain;

		public float deseoByVisual;

		public float deseoByVerbal;

		public float deseoByTouch;

		public float deseoByExposure;

		public float deseoByCoital;

		float IDeseosInterpretadorHelper.facialInitial => facialInitial;

		float IDeseosInterpretadorHelper.crotchInitial => crotchInitial;

		float IDeseosInterpretadorHelper.assInitial => assInitial;

		float IDeseosInterpretadorHelper.facialGain => facialGain;

		float IDeseosInterpretadorHelper.crotchGain => crotchGain;

		float IDeseosInterpretadorHelper.assGain => assGain;

		float IDeseosInterpretadorHelper.deseoByVisual => deseoByVisual;

		float IDeseosInterpretadorHelper.deseoByVerbal => deseoByVerbal;

		float IDeseosInterpretadorHelper.deseoByTouch => deseoByTouch;

		float IDeseosInterpretadorHelper.deseoByExposure => deseoByExposure;

		float IDeseosInterpretadorHelper.deseoByCoital => deseoByCoital;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			MapaDeDeseos deseos = helper.personalidad.currentPersonalidad.deseos;
			facialInitial = deseos.valoresIniciales.labios;
			crotchInitial = deseos.valoresIniciales.entrepierna;
			assInitial = deseos.valoresIniciales.trasero;
			facialGain = helper.deseos.GetGainDeLabios();
			crotchGain = helper.deseos.GetGainDeEntrepierna();
			assGain = helper.deseos.GetGainDeNalgas();
			deseoByVisual = deseos.initialSensibilidades.visuales;
			deseoByVerbal = deseos.initialSensibilidades.verbales;
			deseoByTouch = deseos.initialSensibilidades.tactiles;
			deseoByExposure = deseos.initialSensibilidades.exposicion;
			deseoByCoital = deseos.initialSensibilidades.coitales;
		}
	}
}
