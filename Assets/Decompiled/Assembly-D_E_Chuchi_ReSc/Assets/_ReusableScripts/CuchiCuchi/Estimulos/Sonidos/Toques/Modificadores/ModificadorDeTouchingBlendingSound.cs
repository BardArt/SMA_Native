using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public abstract class ModificadorDeTouchingBlendingSound : CustomUpdatedMonobehaviourBase
	{
		private IReproductorDeBlendingSonidoDeToques m_Registrandor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Registrandor = GetComponent<IReproductorDeBlendingSonidoDeToques>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Registrandor.registrandoToqueExtraData += onRegistrandoExtraData;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_Registrandor != null)
			{
				m_Registrandor.registrandoToqueExtraData -= onRegistrandoExtraData;
			}
		}

		private void onRegistrandoExtraData(EstimuloTactil toque, SonidoProductor other, SonidoBlendingExtraData extraData, object sender)
		{
			OnRegistrandoExtraData(toque, other, extraData, sender);
		}

		protected abstract void OnRegistrandoExtraData(EstimuloTactil toque, SonidoProductor other, SonidoBlendingExtraData extraData, object sender);
	}
}
