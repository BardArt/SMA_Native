using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class VisionDesdeMainInFrame : EstimuloInFrame
	{
		private ICharVisionInformer m_visionInformer;

		[ReadOnlyUI]
		[SerializeField]
		private List<EstimuloVisual> m_estimulosEnframes = new List<EstimuloVisual>();

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> m_result;

		private Func<EstimuloVisual> instanciasGetter;

		private PoolDeInteraccionEstimulante<EstimuloVisual> m_pool = new PoolDeInteraccionEstimulante<EstimuloVisual>();

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> frameVistas => m_result;

		public IReadOnlyList<EstimuloVisual> frameVistasList => m_estimulosEnframes;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_visionInformer = m_character.GetComponentInChildren<ICharVisionInformer>();
			if (m_visionInformer == null)
			{
				throw new ArgumentNullException("m_visionInformer", "m_visionInformer null reference.");
			}
			m_result = new DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual>((ParteQuePuedeEstimular e) => (int)e);
			instanciasGetter = m_pool.GetItem;
		}

		protected override void OnUpdateEstimulo(EmocionesFemeninas emos)
		{
			if (m_result.Count > 0)
			{
				for (int i = 0; i < m_estimulosEnframes.Count; i++)
				{
					m_pool.ReturnItem(m_estimulosEnframes[i]);
				}
				m_result.Clear();
				m_estimulosEnframes.Clear();
			}
			Character current = MainChar.current;
			if (!(current == null))
			{
				m_visionInformer.EstimulosRecibidosPor(current, instanciasGetter, m_result, m_estimulosEnframes);
			}
		}
	}
}
