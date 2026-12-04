using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.AI.Informers
{
	public class FemaleCharDesvestiduraInformer : CustomUpdatedMonobehaviourBase, ICharDesvestiduraInformer, ICharPeticionDesvestiduraInformer
	{
		private EstimulosPorQuitarPrendasDeRopa m_Estimulos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Estimulos = this.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>();
			if (m_Estimulos == null)
			{
				throw new ArgumentNullException("m_Estimulos", "m_Estimulos null reference.");
			}
		}

		void ICharDesvestiduraInformer.EstimulosRecibidosDe(Character productor, ICharDesvestiduraInformerInstanceGetter<EstimuloPorDesvestir> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> result)
		{
			if (productor == null)
			{
				return;
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (instanciasGetter == null)
			{
				throw new ArgumentNullException("instanciasGetter", "instanciasGetter null reference.");
			}
			if (!(m_Estimulos == null) && m_Estimulos.isActiveAndEnabled && m_Estimulos.siendoDesvestidoPorCharacter != null && m_Estimulos.siendoDesvestidoPorCharacter.ContieneEstimuloV3<EstimuloPorDesvestir>(productor, out var estimulo))
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimular.manos;
				if (result.TryGetValue(key, out var value))
				{
					value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
					return;
				}
				EstimuloPorDesvestir estimuloPorDesvestir = instanciasGetter();
				estimulo.CopiarA(estimuloPorDesvestir, convinarPartesEstimuladas: false);
				result.Add(key, estimuloPorDesvestir);
			}
		}

		void ICharPeticionDesvestiduraInformer.EstimulosRecibidosDe(Character productor, ICharDesvestiduraInformerInstanceGetter<EstimuloPorDesvestir> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> result)
		{
			if (productor == null)
			{
				return;
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (instanciasGetter == null)
			{
				throw new ArgumentNullException("instanciasGetter", "instanciasGetter null reference.");
			}
			if (!(m_Estimulos == null) && m_Estimulos.isActiveAndEnabled && m_Estimulos.siendoPedidoDesvestirPorCharacter != null && m_Estimulos.siendoPedidoDesvestirPorCharacter.ContieneEstimuloV3<EstimuloPorDesvestir>(productor, out var estimulo))
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimular.boca;
				if (result.TryGetValue(key, out var value))
				{
					value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
					return;
				}
				EstimuloPorDesvestir estimuloPorDesvestir = instanciasGetter();
				estimulo.CopiarA(estimuloPorDesvestir, convinarPartesEstimuladas: false);
				result.Add(key, estimuloPorDesvestir);
			}
		}
	}
}
