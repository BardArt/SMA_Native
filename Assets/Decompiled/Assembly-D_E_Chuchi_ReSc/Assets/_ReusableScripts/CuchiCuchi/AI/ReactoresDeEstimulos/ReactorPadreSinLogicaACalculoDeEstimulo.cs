using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorPadreSinLogicaACalculoDeEstimulo<TCalculo> : ReactorACalculoDeEstimuloBase<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		protected override bool puedeReaccionarANullos => true;

		public sealed override bool ReaccionarACalculo(TCalculo calculo)
		{
			return Reaccionar(calculo);
		}

		public sealed override bool ReaccionarACalculos(IReadOnlyList<TCalculo> calculos)
		{
			return Reaccionar(calculos);
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			return ReaccionarCalculo(arg as TCalculo);
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			if (!(arg is TCalculo val))
			{
				return true;
			}
			if (val is ICalculoDeEstimuloReaccionable { reaccionable: false })
			{
				return false;
			}
			if (val.tipo == TipoDeCalculoDeEstimulo.None)
			{
				Debug.LogWarning("calcilo de estimulo des de tipo None", (Object)val.producidoPor);
			}
			return CalculoEsValido(val);
		}

		protected override float CoolDownModificadorParaCalculo(TCalculo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(TCalculo calculo)
		{
			return 1f;
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.coolDownGeneral = 0f;
			baseConfig.probabilidadPorSegundo = 100f;
			padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona = false;
			padreConfig.reaccionarPropioSiAlgunHijoReacciona = false;
		}

		protected sealed override bool ReaccionarCalculo(TCalculo calculo)
		{
			return false;
		}

		protected sealed override bool PadrePuedeReaccionar(ReactorPadre padre, TCalculo calculo, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}
	}
}
