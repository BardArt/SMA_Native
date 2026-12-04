using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts
{
	[Obsolete("Hacer igual q profundidad", true)]
	public abstract class CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoital<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante> : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoBase<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TMaster : ICalculadorDeEstimuloOnCalculoCallbacksCoitales<T_ICalculoDeEstimuloEntrante> where T_ICalculoDeEstimuloResultado : class, IClearable, ICalculoDeEstimuloCoitalHoleSimple, new() where T_ICalculoDeEstimuloEntrante : class, IClearable, ICalculoDeEstimuloCoitalHole, new()
	{
		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.coital;

		[Obsolete("", true)]
		ICalculoDeEstimuloCoitalHole ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>.calculoMasFuerte
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			TMaster val = base.master;
			val.calculadoDeEstimulo += M_masterCalculador_calculadoDeEstimulo;
			val = base.master;
			val.generadoFrame += Master_calculadoTotalDeFrame;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (base.master != null)
			{
				TMaster val = base.master;
				val.calculadoDeEstimulo -= M_masterCalculador_calculadoDeEstimulo;
				val = base.master;
				val.generadoFrame -= Master_calculadoTotalDeFrame;
			}
		}

		private void Master_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			Verificar(generadoNoLimitado);
		}

		private void M_masterCalculador_calculadoDeEstimulo(T_ICalculoDeEstimuloEntrante calculo, float generado, ICalculadorDeEstimulo sender)
		{
			Comparar(calculo, generado);
		}

		private void M_masterCalculador_calculadoTotalDeFrame(float generadoTotal, ICalculadorDeEstimulo sender)
		{
			Verificar(generadoTotal);
		}

		[Obsolete("", true)]
		public abstract ICalculoDeEstimuloCoital GetCalculos();

		public abstract bool TryInstantiateCalculo(out ICalculoDeEstimuloCoitalHole calculo);

		ICalculoDeEstimuloCoitalHole ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return (ICalculoDeEstimuloCoitalHole)GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloCoitalHole ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>.GetCalculoEnFrame(int index)
		{
			return (ICalculoDeEstimuloCoitalHole)GetCalculoEnFrame(index);
		}

		[Obsolete("", true)]
		public abstract void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloCoitalHole> resultado);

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
