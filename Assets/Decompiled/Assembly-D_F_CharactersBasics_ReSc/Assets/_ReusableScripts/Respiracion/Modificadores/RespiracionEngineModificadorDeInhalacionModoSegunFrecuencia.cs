namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public class RespiracionEngineModificadorDeInhalacionModoSegunFrecuencia : RespiracionEngineModificadorDeModoSegunFrecuencia
	{
		public ModoDeRespiracion enviado;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			defaultFreqToBocaV2 = 7f;
		}

		protected override void IgualQue(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.inhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.inhalacionModo = ModoDeRespiracion.boca);
				enviado = modoDeRespiracion;
			}
		}

		protected override void PorDebajo(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.inhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.inhalacionModo = ModoDeRespiracion.nasal);
				enviado = modoDeRespiracion;
			}
		}

		protected override void PorEncima(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.inhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.inhalacionModo = ModoDeRespiracion.boca);
				enviado = modoDeRespiracion;
			}
		}
	}
}
