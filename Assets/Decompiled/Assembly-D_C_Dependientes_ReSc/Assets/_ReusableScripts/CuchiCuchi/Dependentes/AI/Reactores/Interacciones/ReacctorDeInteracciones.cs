using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public abstract class ReacctorDeInteracciones<TCalculo> : ReactorACalculoDeEstimulo<TCalculo> where TCalculo : class, ICalculoDeInteracionEstimulante
	{
		[NonSerialized]
		[Obsolete("Quitar de aca", true)]
		public ReacctorDeInteraccionesConfig interaccionesConfig = new ReacctorDeInteraccionesConfig();

		protected IInteractionController m_InteractionEffectorController;

		protected IPuppetManipulable m_manipulable;

		protected InteraccionesBasicasDeFemale m_InteraccionesBasicasDeFemale;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionEffectorController = this.GetComponentEnCharacter<IInteractionController>();
			m_InteraccionesBasicasDeFemale = this.GetComponentEnCharacter<InteraccionesBasicasDeFemale>();
			if (m_InteractionEffectorController == null)
			{
				throw new ArgumentNullException("m_InteractionEffectorController", "m_InteractionEffectorController null reference.");
			}
			if (m_InteraccionesBasicasDeFemale == null)
			{
				throw new ArgumentNullException("m_InteraccionesBasicasDeFemale", "m_InteraccionesBasicasDeFemale null reference.");
			}
			m_manipulable = this.GetComponentEnRoot<IPuppetManipulable>();
			if (m_manipulable == null)
			{
				throw new ArgumentNullException("m_manipulable", "m_manipulable null reference.");
			}
		}

		protected override bool CalculoEsValido(TCalculo calculo)
		{
			return !m_manipulable.siendoManipulado;
		}
	}
}
