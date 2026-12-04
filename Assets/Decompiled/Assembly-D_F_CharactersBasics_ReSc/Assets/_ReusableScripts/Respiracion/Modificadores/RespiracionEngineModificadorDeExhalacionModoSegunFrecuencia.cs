namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public class RespiracionEngineModificadorDeExhalacionModoSegunFrecuencia : RespiracionEngineModificadorDeModoSegunFrecuencia
	{
		public ModoDeRespiracion enviado;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			defaultFreqToBocaV2 = 5f;
		}

		protected override void IgualQue(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.exhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.exhalacionModo = ModoDeRespiracion.boca);
				enviado = modoDeRespiracion;
			}
		}

		protected override void PorDebajo(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.exhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.exhalacionModo = ModoDeRespiracion.nasal);
				enviado = modoDeRespiracion;
			}
		}

		protected override void PorEncima(float deltaTime, RespiracionEngine sender)
		{
			if (sender.cambioDeEstadoA.HasValue && sender.cambioDeEstadoA.Value == TipoDeRespiracion.exhalacion)
			{
				ModoDeRespiracion modoDeRespiracion = (m_RespiracionEngine.exhalacionModo = ModoDeRespiracion.boca);
				enviado = modoDeRespiracion;
			}
		}
	}
}
