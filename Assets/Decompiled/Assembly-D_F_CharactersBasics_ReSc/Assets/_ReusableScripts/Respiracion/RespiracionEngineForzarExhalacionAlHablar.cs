using UnityEngine;

namespace Assets._ReusableScripts.Respiracion
{
	public class RespiracionEngineForzarExhalacionAlHablar : CustomUpdatedMonobehaviourBase
	{
		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_lastHablandoState;

		private ICharacterHablador m_hablador;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastHablandoState = false;
		}

		public override void OnUpdateEvent1()
		{
			if (m_lastHablandoState != m_hablador.estaHablando)
			{
				m_lastHablandoState = m_hablador.estaHablando;
				if (m_lastHablandoState)
				{
					m_RespiracionEngine.ForzarVaciado();
				}
			}
		}
	}
}
