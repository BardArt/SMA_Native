using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Respiracion
{
	public class RespiracionEngineExalacionBocaAlGagging : CustomUpdatedMonobehaviourBase
	{
		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private TipoDeOralSex m_lastState;

		[ReadOnlyUI]
		[SerializeField]
		private ModoDeRespiracion m_enviado;

		private IBocaHole m_hole;

		public override int updateEvent1Index => 6;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = this.GetComponentEnRoot<IBocaHole>();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			m_RespiracionEngine.inalacionOverride += M_RespiracionEngine_inalacionOverride;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastState = TipoDeOralSex.None;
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
			if (m_lastState != m_hole.currentOralSexTipo)
			{
				m_lastState = m_hole.currentOralSexTipo;
				if (m_lastState == TipoDeOralSex.conGarganta || m_lastState == TipoDeOralSex.conEsofago)
				{
					m_RespiracionEngine.ForzarVaciado();
				}
			}
		}

		private void M_RespiracionEngine_inalacionOverride(ref ModoDeRespiracion modo, RespiracionEngine sender)
		{
			if (m_hole.currentOralSexTipo == TipoDeOralSex.conGarganta || m_hole.currentOralSexTipo == TipoDeOralSex.conEsofago)
			{
				m_enviado = (modo = ModoDeRespiracion.boca);
			}
		}
	}
}
