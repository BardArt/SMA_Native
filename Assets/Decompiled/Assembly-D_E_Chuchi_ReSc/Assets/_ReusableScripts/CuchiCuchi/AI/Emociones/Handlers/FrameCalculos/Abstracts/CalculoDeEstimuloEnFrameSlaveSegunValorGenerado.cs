namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts
{
	public abstract class CalculoDeEstimuloEnFrameSlaveSegunValorGenerado<TMaster, T_ICalculoDeEstimulo> : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoBase<TMaster, T_ICalculoDeEstimulo, T_ICalculoDeEstimulo> where TMaster : ICalculadorDeEstimuloOnCalculoCallbacks<T_ICalculoDeEstimulo> where T_ICalculoDeEstimulo : class, IClearable, ICalculoDeEstimuloConEstado, new()
	{
		public bool procesarPreCalculados = true;

		public bool procesarPostCalculados = true;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			TMaster val = base.master;
			val.preCalculadoDeEstimulo += M_masterCalculador_preCalculadoDeEstimulo;
			val = base.master;
			val.postCalculadoDeEstimulo += M_masterCalculador_postCalculadoDeEstimulo;
			val = base.master;
			val.generadoFrame += Master_calculadoTotalDeFrame;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (base.master != null)
			{
				TMaster val = base.master;
				val.preCalculadoDeEstimulo -= M_masterCalculador_preCalculadoDeEstimulo;
				val = base.master;
				val.postCalculadoDeEstimulo -= M_masterCalculador_postCalculadoDeEstimulo;
				val = base.master;
				val.generadoFrame -= Master_calculadoTotalDeFrame;
			}
		}

		private void M_masterCalculador_preCalculadoDeEstimulo(T_ICalculoDeEstimulo calculo, float generado, ICalculadorDeEstimulo sender)
		{
			if (procesarPreCalculados)
			{
				Comparar(calculo, generado);
			}
		}

		private void M_masterCalculador_postCalculadoDeEstimulo(T_ICalculoDeEstimulo calculo, float generado, ICalculadorDeEstimulo sender)
		{
			if (procesarPostCalculados)
			{
				Comparar(calculo, generado);
			}
		}

		private void Master_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			Verificar(generadoNoLimitado);
		}
	}
}
