using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.FrameCalculos
{
	public class FearPorDesHieloDependientes : FearPorDesHielo
	{
		private DesHieloPorCambioDeEmocionesDependientes m_DesHieloPorCambioDeEmocionesDependientes;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DesHieloPorCambioDeEmocionesDependientes = m_deshielo.GetComponentInChildren<DesHieloPorCambioDeEmocionesDependientes>();
			if (m_DesHieloPorCambioDeEmocionesDependientes == null)
			{
				throw new ArgumentNullException("m_DesHieloPorCambioDeEmocionesDependientes", "m_DesHieloPorCambioDeEmocionesDependientes null reference.");
			}
		}

		protected override void ProcesarCalculosDeDeshielo(ref float generadoNoLimitadoNested, ref float generadoLimitadoNested)
		{
			base.ProcesarCalculosDeDeshielo(ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			FearPorDesHielo.CalculateFear(this, m_DesHieloPorCambioDeEmocionesDependientes, m_Fear, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_calculosEnFrameMasFuerteADebil, m_deshielo, m_ConsentNecesario, m_ConsentCorrupted, config, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
		}
	}
}
