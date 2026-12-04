using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Informers
{
	public class CharMovimientosDeBonesInformer : CustomUpdatedMonobehaviourBase, ICharGuiadoDeBonesInformer, ICharManipulacionDeBonesInformer
	{
		private BoneGuiable[] m_guiables;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_guiables = this.GetComponentsEnRoot<BoneGuiable>();
		}

		void ICharGuiadoDeBonesInformer.EstimulosRecibidosDe(Character productor, ICharMovimientoDeBonesInformerInstanceGetter<EstimuloPorManipulacionDeBone> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> result)
		{
			if (!(productor == null))
			{
				if (result == null)
				{
					throw new ArgumentNullException("result", "result null reference.");
				}
				if (instanciasGetter == null)
				{
					throw new ArgumentNullException("instanciasGetter", "instanciasGetter null reference.");
				}
				LoadGuiadasDe(m_guiables, productor, instanciasGetter, result);
			}
		}

		void ICharManipulacionDeBonesInformer.EstimulosRecibidosDe(Character productor, ICharMovimientoDeBonesInformerInstanceGetter<EstimuloPorManipulacionDeBone> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> result)
		{
			if (!(productor == null))
			{
				if (result == null)
				{
					throw new ArgumentNullException("result", "result null reference.");
				}
				if (instanciasGetter == null)
				{
					throw new ArgumentNullException("instanciasGetter", "instanciasGetter null reference.");
				}
				LoadManipuladasDe(m_guiables, productor, instanciasGetter, result);
			}
		}

		private static void LoadGuiadasDe(BoneGuiable[] guiables, Character productor, ICharMovimientoDeBonesInformerInstanceGetter<EstimuloPorManipulacionDeBone> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> result)
		{
			for (int i = 0; i < guiables.Length; i++)
			{
				if (guiables[i].siendoGuiadoEnBonesPorCharacter.ContieneEstimuloV3<EstimuloPorManipulacionDeBone>(productor, out var estimulo))
				{
					ParteQuePuedeEstimular key = productor.ParteQuePuedeEstimularDeTransform(estimulo.transformEstimulante);
					if (result.TryGetValue(key, out var value))
					{
						value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
						continue;
					}
					EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone = instanciasGetter();
					estimulo.CopiarA(estimuloPorManipulacionDeBone, convinarPartesEstimuladas: false);
					result.Add(key, estimuloPorManipulacionDeBone);
				}
			}
		}

		private static void LoadManipuladasDe(BoneGuiable[] guiables, Character productor, ICharMovimientoDeBonesInformerInstanceGetter<EstimuloPorManipulacionDeBone> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> result)
		{
			for (int i = 0; i < guiables.Length; i++)
			{
				if (guiables[i].siendoManipuladoEnBonesPorCharacter.ContieneEstimuloV3<EstimuloPorManipulacionDeBone>(productor, out var estimulo))
				{
					ParteQuePuedeEstimular key = productor.ParteQuePuedeEstimularDeTransform(estimulo.transformEstimulante);
					if (result.TryGetValue(key, out var value))
					{
						value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
						continue;
					}
					EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone = instanciasGetter();
					estimulo.CopiarA(estimuloPorManipulacionDeBone, convinarPartesEstimuladas: false);
					result.Add(key, estimuloPorManipulacionDeBone);
				}
			}
		}
	}
}
