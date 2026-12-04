using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public abstract class RespiracionEngineModForzadoDeMaximaFreq : RespiracionEngineModificador
	{
		[SerializeField]
		protected ModificadorDeFloat m_max;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_max = m_RespiracionEngine.forzadorDeFrecuenciaDeRespiracionModificableMax.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_max.TryRemoverDeOwner();
		}
	}
}
