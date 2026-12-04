namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public abstract class RespiracionEngineModificadorDeModoSegunFrecuencia : RespiracionEngineModificador
	{
		public float defaultFreqToBocaV2 = 3f;

		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		public ModificableDeFloat modificable => m_modificable;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_RespiracionEngine.updated += M_RespiracionEngine_updated;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			float num = m_modificable.ModificarValor(defaultFreqToBocaV2);
			if (sender.currentFrecuenciaDeRespiracion < num)
			{
				PorDebajo(deltaTime, sender);
			}
			else if (sender.currentFrecuenciaDeRespiracion > num)
			{
				PorEncima(deltaTime, sender);
			}
			else
			{
				IgualQue(deltaTime, sender);
			}
		}

		protected abstract void PorDebajo(float deltaTime, RespiracionEngine sender);

		protected abstract void IgualQue(float deltaTime, RespiracionEngine sender);

		protected abstract void PorEncima(float deltaTime, RespiracionEngine sender);
	}
}
