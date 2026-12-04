namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts
{
	public abstract class CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalProfunda<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante> : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalEspecifica<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TMaster : ICalculadorDeEstimuloOnCalculoCallbacksCoitalProfundidad<T_ICalculoDeEstimuloEntrante> where T_ICalculoDeEstimuloResultado : class, IClearable, ICalculoDeEstimuloCoitalHoleProfundaV2, new() where T_ICalculoDeEstimuloEntrante : class, IClearable, ICalculoDeEstimuloCoitalHole, new()
	{
		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			TMaster val = base.master;
			val.calculadoDeEstimuloPorProfundidad += Master_calculadoDeEstimuloPorProfundidad;
			val = base.master;
			val.calculadoTotalDeFramePorProfundidad += Master_calculadoTotalDeFramePorProfundidad;
		}

		private void Master_calculadoTotalDeFramePorProfundidad(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			Verificar(generadoNoLimitado);
		}

		private void Master_calculadoDeEstimuloPorProfundidad(T_ICalculoDeEstimuloEntrante calculo, float generado, ICalculadorDeEstimulo sender)
		{
			Comparar(calculo, generado);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (base.master != null)
			{
				TMaster val = base.master;
				val.calculadoDeEstimuloPorProfundidad -= Master_calculadoDeEstimuloPorProfundidad;
				val = base.master;
				val.calculadoTotalDeFramePorProfundidad -= Master_calculadoTotalDeFramePorProfundidad;
			}
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
