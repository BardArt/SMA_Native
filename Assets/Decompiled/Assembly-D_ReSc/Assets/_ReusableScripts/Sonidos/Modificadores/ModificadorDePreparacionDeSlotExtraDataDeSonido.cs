namespace Assets._ReusableScripts.Sonidos.Modificadores
{
	public abstract class ModificadorDePreparacionDeSlotExtraDataDeSonido : CustomUpdatedMonobehaviourBase
	{
		private ReproductorDeSonidos m_reproductor;

		public ReproductorDeSonidos reproductor => m_reproductor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reproductor = GetComponent<ReproductorDeSonidos>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reproductor.preparandoSlotDeSonidoExtraData += OnPreparandoSlotDeSonidoExtraData;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_reproductor != null)
			{
				m_reproductor.preparandoSlotDeSonidoExtraData -= OnPreparandoSlotDeSonidoExtraData;
			}
		}

		protected abstract void OnPreparandoSlotDeSonidoExtraData(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot, ref object extraData, object sender);
	}
}
