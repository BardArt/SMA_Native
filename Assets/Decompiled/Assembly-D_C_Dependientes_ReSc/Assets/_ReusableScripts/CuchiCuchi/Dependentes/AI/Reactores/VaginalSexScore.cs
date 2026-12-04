using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public abstract class VaginalSexScore : AutoSexScore<IVagHole>
	{
		public override Deseos.ThresholdPositivo deseosThresholdPositivo => m_Deseos.thresholdsPositivos.entrepierna;

		public override Deseos.ThresholdNegativo deseosThresholdNegativo => m_Deseos.thresholdsNegativo.entrepierna;

		public override ParteDelCuerpoHumano paraEstimulado => ParteDelCuerpoHumano.vag;

		public override float currentDeseoPercentage => m_Deseos.valores.entrepiernaPercentage;

		protected override TraitHumano trait => TraitHumano.leGustaHacerEjercicio;
	}
}
