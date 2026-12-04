using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public abstract class OralSexScore : AutoSexScore<IBocaHole>
	{
		public override Deseos.ThresholdPositivo deseosThresholdPositivo => m_Deseos.thresholdsPositivos.labios;

		public override Deseos.ThresholdNegativo deseosThresholdNegativo => m_Deseos.thresholdsNegativo.labios;

		public override ParteDelCuerpoHumano paraEstimulado => ParteDelCuerpoHumano.bocaInterno;

		public override float currentDeseoPercentage => m_Deseos.valores.labiosPercentage;

		protected override TraitHumano trait => TraitHumano.leGustaChupar;
	}
}
