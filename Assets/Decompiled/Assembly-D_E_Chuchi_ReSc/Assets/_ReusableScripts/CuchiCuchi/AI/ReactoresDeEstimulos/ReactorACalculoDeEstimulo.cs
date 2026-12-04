using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorACalculoDeEstimulo<TCalculo> : ReactorACalculoDeEstimuloBase<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		protected override bool puedeReaccionarANullos => false;

		public sealed override bool ReaccionarACalculo(TCalculo calculo)
		{
			if (calculo == null)
			{
				return false;
			}
			return Reaccionar(calculo);
		}

		public sealed override bool ReaccionarACalculos(IReadOnlyList<TCalculo> calculos)
		{
			if (calculos == null || calculos.Count == 0)
			{
				return false;
			}
			return Reaccionar(calculos);
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			return ReaccionarCalculo((TCalculo)arg);
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			if (!(arg is TCalculo val))
			{
				return false;
			}
			if (val is ICalculoDeEstimuloReaccionable { reaccionable: false })
			{
				return false;
			}
			if (val.tipo == TipoDeCalculoDeEstimulo.None)
			{
				Debug.LogWarning("calcilo de estimulo des de tipo None", (Object)val.producidoPor);
			}
			bool num = CondicionesSeCumplen(val);
			bool flag = CalculoEsValido(val);
			return num && flag;
		}
	}
}
