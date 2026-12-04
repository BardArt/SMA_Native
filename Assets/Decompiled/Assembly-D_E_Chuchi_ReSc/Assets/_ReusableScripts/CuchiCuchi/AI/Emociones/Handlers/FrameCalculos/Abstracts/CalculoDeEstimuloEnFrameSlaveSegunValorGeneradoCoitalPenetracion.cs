namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts
{
	public abstract class CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalPenetracion<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante> : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalEspecifica<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TMaster : ICalculadorDeEstimuloOnCalculoCallbacksCoitalPenetracion<T_ICalculoDeEstimuloEntrante> where T_ICalculoDeEstimuloResultado : class, IClearable, ICalculoDeEstimuloCoitalHoleSimple, new() where T_ICalculoDeEstimuloEntrante : class, IClearable, ICalculoDeEstimuloCoitalHole, new()
	{
		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			TMaster val = base.master;
			val.calculadoDeEstimuloPorPenetracion += Master_calculadoDeEstimuloPor;
			val = base.master;
			val.calculadoTotalDeFramePorPenetracion += Master_calculadoTotalDeFramePor;
		}

		private void Master_calculadoTotalDeFramePor(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			Verificar(generadoNoLimitado);
		}

		private void Master_calculadoDeEstimuloPor(T_ICalculoDeEstimuloEntrante calculo, float generado, ICalculadorDeEstimulo sender)
		{
			Comparar(calculo, generado);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (base.master != null)
			{
				TMaster val = base.master;
				val.calculadoDeEstimuloPorPenetracion -= Master_calculadoDeEstimuloPor;
				val = base.master;
				val.calculadoTotalDeFramePorPenetracion -= Master_calculadoTotalDeFramePor;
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
