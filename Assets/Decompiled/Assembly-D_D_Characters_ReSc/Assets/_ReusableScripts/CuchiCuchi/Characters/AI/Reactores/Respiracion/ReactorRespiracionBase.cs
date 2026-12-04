using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.Respiracion;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Respiracion
{
	public abstract class ReactorRespiracionBase<TCalculo> : ReactorACalculoDeEstimulo<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		protected RespiracionEngine m_RespiracionEngine;

		protected Personalidad m_Personalidad;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}
	}
}
