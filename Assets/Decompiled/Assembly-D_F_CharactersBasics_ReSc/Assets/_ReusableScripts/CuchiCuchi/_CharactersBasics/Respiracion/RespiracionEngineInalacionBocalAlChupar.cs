using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Respiracion
{
	public class RespiracionEngineInalacionBocalAlChupar : CustomUpdatedMonobehaviourBase
	{
		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_lastState;

		[ReadOnlyUI]
		[SerializeField]
		private ModoDeRespiracion m_enviado;

		private ICharacterChupador m_char;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_char = this.GetComponentEnRoot<ICharacterChupador>();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			m_RespiracionEngine.inalacionOverride += M_RespiracionEngine_inalacionOverride;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastState = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_RespiracionEngine)
			{
				m_RespiracionEngine.inalacionOverride -= M_RespiracionEngine_inalacionOverride;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_lastState != m_char.presionEstaAislada)
			{
				m_lastState = m_char.presionEstaAislada;
				if (m_lastState)
				{
					m_RespiracionEngine.ForzarLlenado();
				}
			}
		}

		private void M_RespiracionEngine_inalacionOverride(ref ModoDeRespiracion modo, RespiracionEngine sender)
		{
			if (m_char.presionEstaAislada)
			{
				m_enviado = (modo = ModoDeRespiracion.boca);
			}
		}
	}
}
