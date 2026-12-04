using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones
{
	public class CambiosDePoseByMainInFrame : EstimuloInFrame
	{
		private ICharCambioDePoseInformer m_ICharInformer;

		private ICharPeticionDeCambioDePoseInformer m_ICharPeticionInformer;

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> m_result;

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> m_resultPeticiones;

		private ICharCambioDePoseInformerInstanceGetter<EstimuloPorCambiarPose> instanciasGetter;

		private PoolDeInteraccionEstimulante<EstimuloPorCambiarPose> m_pool = new PoolDeInteraccionEstimulante<EstimuloPorCambiarPose>();

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> enFrame => m_result;

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> enFramePeticiones => m_resultPeticiones;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ICharInformer = m_character.GetComponentInChildren<ICharCambioDePoseInformer>();
			if (m_ICharInformer == null)
			{
				throw new ArgumentNullException("m_ICharInformer", "m_ICharInformer null reference.");
			}
			m_ICharPeticionInformer = m_character.GetComponentInChildren<ICharPeticionDeCambioDePoseInformer>();
			if (m_ICharPeticionInformer == null)
			{
				throw new ArgumentNullException("m_ICharPeticionInformer", "m_ICharPeticionInformer null reference.");
			}
			m_result = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose>((ParteQuePuedeEstimular e) => (int)e);
			m_resultPeticiones = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose>((ParteQuePuedeEstimular e) => (int)e);
			instanciasGetter = m_pool.GetItem;
		}

		protected override void OnUpdateEstimulo(EmocionesFemeninas emos)
		{
			if (m_result.Count > 0)
			{
				foreach (KeyValuePair<int, EstimuloPorCambiarPose> item in m_result)
				{
					m_pool.ReturnItem(item.Value);
				}
				m_result.Clear();
			}
			if (m_resultPeticiones.Count > 0)
			{
				foreach (KeyValuePair<int, EstimuloPorCambiarPose> resultPeticione in m_resultPeticiones)
				{
					m_pool.ReturnItem(resultPeticione.Value);
				}
				m_resultPeticiones.Clear();
			}
			Character current3 = MainChar.current;
			if (!(current3 == null))
			{
				m_ICharInformer.EstimulosRecibidosDe(current3, instanciasGetter, m_result);
				m_ICharPeticionInformer.EstimulosRecibidosDe(current3, instanciasGetter, m_resultPeticiones);
			}
		}
	}
}
