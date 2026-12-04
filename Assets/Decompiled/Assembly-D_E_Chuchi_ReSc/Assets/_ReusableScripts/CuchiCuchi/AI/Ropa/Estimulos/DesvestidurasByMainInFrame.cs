using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos
{
	public class DesvestidurasByMainInFrame : EstimuloInFrame
	{
		private ICharDesvestiduraInformer m_ICharDesvestiduraInformer;

		private ICharPeticionDesvestiduraInformer m_ICharPeticionDesvestiduraInformer;

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> m_resultDesvestiduras;

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> m_resultPeticiones;

		private ICharDesvestiduraInformerInstanceGetter<EstimuloPorDesvestir> instanciasGetter;

		private PoolDeInteraccionEstimulante<EstimuloPorDesvestir> m_pool = new PoolDeInteraccionEstimulante<EstimuloPorDesvestir>();

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> frameDesvestirudas => m_resultDesvestiduras;

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> framePeticionesDeDesvestirudas => m_resultPeticiones;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ICharDesvestiduraInformer = m_character.GetComponentInChildren<ICharDesvestiduraInformer>();
			if (m_ICharDesvestiduraInformer == null)
			{
				throw new ArgumentNullException("m_ICharDesvestiduraInformer", "m_ICharDesvestiduraInformer null reference.");
			}
			m_ICharPeticionDesvestiduraInformer = m_character.GetComponentInChildren<ICharPeticionDesvestiduraInformer>();
			if (m_ICharPeticionDesvestiduraInformer == null)
			{
				throw new ArgumentNullException("m_ICharPeticionDesvestiduraInformer", "m_ICharPeticionDesvestiduraInformer null reference.");
			}
			m_resultDesvestiduras = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir>((ParteQuePuedeEstimular e) => (int)e);
			m_resultPeticiones = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir>((ParteQuePuedeEstimular e) => (int)e);
			instanciasGetter = m_pool.GetItem;
		}

		protected override void OnUpdateEstimulo(EmocionesFemeninas emos)
		{
			if (m_resultDesvestiduras.Count > 0)
			{
				foreach (KeyValuePair<int, EstimuloPorDesvestir> resultDesvestidura in m_resultDesvestiduras)
				{
					m_pool.ReturnItem(resultDesvestidura.Value);
				}
				m_resultDesvestiduras.Clear();
			}
			if (m_resultPeticiones.Count > 0)
			{
				foreach (KeyValuePair<int, EstimuloPorDesvestir> resultPeticione in m_resultPeticiones)
				{
					m_pool.ReturnItem(resultPeticione.Value);
				}
				m_resultPeticiones.Clear();
			}
			Character current3 = MainChar.current;
			if (!(current3 == null))
			{
				m_ICharDesvestiduraInformer.EstimulosRecibidosDe(current3, instanciasGetter, m_resultDesvestiduras);
				m_ICharPeticionDesvestiduraInformer.EstimulosRecibidosDe(current3, instanciasGetter, m_resultPeticiones);
			}
		}
	}
}
