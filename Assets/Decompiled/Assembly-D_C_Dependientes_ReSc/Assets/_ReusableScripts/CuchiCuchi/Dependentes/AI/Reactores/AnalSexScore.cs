using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public abstract class AnalSexScore : AutoSexScore<IAnusHole>
	{
		public override Deseos.ThresholdPositivo deseosThresholdPositivo => m_Deseos.thresholdsPositivos.trasero;

		public override Deseos.ThresholdNegativo deseosThresholdNegativo => m_Deseos.thresholdsNegativo.trasero;

		public override ParteDelCuerpoHumano paraEstimulado => ParteDelCuerpoHumano.ano;

		public override float currentDeseoPercentage => m_Deseos.valores.traseroPercentage;

		protected override TraitHumano trait => TraitHumano.leGustaHacerEjercicioNoNatural;
	}
}
