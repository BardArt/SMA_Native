using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Informers
{
	public class CharCambiosDePoseInformer : CustomUpdatedMonobehaviourBase, ICharPeticionDeCambioDePoseInformer, ICharCambioDePoseInformer
	{
		private PeticionEstadoDeInteraccionesConAI m_Peticiones;

		private CambiarEstadoDeInteraccionesConAI m_Cambios;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Peticiones = this.GetComponentEnRoot<PeticionEstadoDeInteraccionesConAI>();
			if (m_Peticiones == null)
			{
				throw new ArgumentNullException("m_Peticiones", "m_Peticiones null reference.");
			}
			m_Cambios = this.GetComponentEnRoot<CambiarEstadoDeInteraccionesConAI>();
			if (m_Cambios == null)
			{
				throw new ArgumentNullException("m_Cambios", "m_Cambios null reference.");
			}
		}

		void ICharCambioDePoseInformer.EstimulosRecibidosDe(Character productor, ICharCambioDePoseInformerInstanceGetter<EstimuloPorCambiarPose> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> result)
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
				if (!(m_Cambios == null) && m_Cambios.isActiveAndEnabled)
				{
					LoadEstimulosDe(m_Cambios.siendoCambiadoEjecutarPosePorCharacterConManos, productor, instanciasGetter, result);
					LoadEstimulosDe(m_Cambios.siendoCambiadoEjecutarPosePorCharacterConVoz, productor, instanciasGetter, result);
				}
			}
		}

		private static void LoadEstimulosDe(SiendoCambiadoDePosePorCharacter<CambiarEstadoDeInteraccionesConAI> estimuladoPor, Character productor, ICharCambioDePoseInformerInstanceGetter<EstimuloPorCambiarPose> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> result)
		{
			if (estimuladoPor != null && estimuladoPor.ContieneEstimuloV3<EstimuloPorCambiarPose>(productor, out var estimulo))
			{
				ParteQuePuedeEstimular key = productor.ParteQuePuedeEstimularDeTransform(estimulo.transformEstimulante);
				if (result.TryGetValue(key, out var value))
				{
					value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
					return;
				}
				EstimuloPorCambiarPose estimuloPorCambiarPose = instanciasGetter();
				estimulo.CopiarA(estimuloPorCambiarPose, convinarPartesEstimuladas: false);
				result.Add(key, estimuloPorCambiarPose);
			}
		}

		void ICharPeticionDeCambioDePoseInformer.EstimulosRecibidosDe(Character productor, ICharCambioDePoseInformerInstanceGetter<EstimuloPorCambiarPose> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> result)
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
			if (!(m_Peticiones == null) && m_Peticiones.isActiveAndEnabled && m_Peticiones.siendoPedidoEjecutarPosePorCharacter != null && m_Peticiones.siendoPedidoEjecutarPosePorCharacter.ContieneEstimuloV3<EstimuloPorCambiarPose>(productor, out var estimulo))
			{
				ParteQuePuedeEstimular key = ParteQuePuedeEstimular.boca;
				if (result.TryGetValue(key, out var value))
				{
					value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
					return;
				}
				EstimuloPorCambiarPose estimuloPorCambiarPose = instanciasGetter();
				estimulo.CopiarA(estimuloPorCambiarPose, convinarPartesEstimuladas: false);
				result.Add(key, estimuloPorCambiarPose);
			}
		}
	}
}
