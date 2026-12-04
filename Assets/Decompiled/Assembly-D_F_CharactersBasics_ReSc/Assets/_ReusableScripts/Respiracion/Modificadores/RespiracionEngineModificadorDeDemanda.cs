using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public abstract class RespiracionEngineModificadorDeDemanda : RespiracionEngineModificador
	{
		[SerializeField]
		protected ModificadorDeFloat m_mod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_mod = m_RespiracionEngine.demandaDeOxigenoModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_mod.TryRemoverDeOwner();
		}
	}
}
