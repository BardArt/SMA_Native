using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public class RespEngModPuedeRespirar : RespiracionEngineModificador
	{
		[SerializeField]
		protected ModificadorDeBool m_puede;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_puede = m_RespiracionEngine.puedeRespirarAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_puede.TryRemoverDeOwner();
		}
	}
}
