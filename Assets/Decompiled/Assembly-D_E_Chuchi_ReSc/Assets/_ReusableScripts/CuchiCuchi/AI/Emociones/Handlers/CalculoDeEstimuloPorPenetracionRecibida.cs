using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPorPenetracionRecibida : CalculoDeEstimuloPorPenetracionRecibidaBase<CalculoDeEstimuloPorPenetracionHoleResultado, CalculoDeEstimuloPorPenetracionResultado>, ICalculadorDeEstimuloIgnoradorEnPartesHumanas, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[SerializeField]
		private List<ParteDelCuerpoHumano> ignorarSiEstaPenetrandoEn = new List<ParteDelCuerpoHumano>();

		public void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar)
		{
			if (ignorar)
			{
				if (!ignorarSiEstaPenetrandoEn.Contains(parte))
				{
					ignorarSiEstaPenetrandoEn.Add(parte);
				}
			}
			else
			{
				while (ignorarSiEstaPenetrandoEn.Contains(parte))
				{
					ignorarSiEstaPenetrandoEn.Remove(parte);
				}
			}
		}

		protected override bool ItemEsValido(PenetracionesByMainInFrame.Penetracion item, int index)
		{
			if (ignorarSiEstaPenetrandoEn.Contains(item.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana)))
			{
				return false;
			}
			return true;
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
