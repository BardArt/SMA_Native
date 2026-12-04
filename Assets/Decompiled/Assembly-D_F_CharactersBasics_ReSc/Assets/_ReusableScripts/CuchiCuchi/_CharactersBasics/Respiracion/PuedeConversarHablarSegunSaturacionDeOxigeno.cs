using System;
using Assets._ReusableScripts.Respiracion;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Respiracion
{
	public class PuedeConversarHablarSegunSaturacionDeOxigeno : CustomMonobehaviour, ICharacterPuedeHablar
	{
		private RespiracionEngine m_RespiracionEngine;

		public bool PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return !m_RespiracionEngine.ahogado;
		}

		public bool PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return !m_RespiracionEngine.ahogado;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
		}
	}
}
