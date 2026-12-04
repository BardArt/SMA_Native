using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.OjosExpresion
{
	public abstract class ReacctorConExpresionDeOjos<TCalculo> : ReactorACalculoDeEstimuloConParaReactor<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		protected OjosExpresionController m_OjosExpresionController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_OjosExpresionController = this.GetComponentEnCharacter<OjosExpresionController>();
			if (m_OjosExpresionController == null)
			{
				throw new ArgumentNullException("m_OjosExpresionController", "m_OjosExpresionController null reference.");
			}
		}
	}
}
