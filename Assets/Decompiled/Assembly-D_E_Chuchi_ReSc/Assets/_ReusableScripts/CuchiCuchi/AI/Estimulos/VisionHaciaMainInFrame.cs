using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class VisionHaciaMainInFrame : EstimuloInFrame
	{
		public bool debugLog;

		private ICharVisionInformer m_visionInformer;

		private DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> m_result;

		private Func<EstimuloVisual> instanciasGetter;

		private PoolDeInteraccionEstimulante<EstimuloVisual> m_pool = new PoolDeInteraccionEstimulante<EstimuloVisual>();

		public DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> frameVistas => m_result;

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
				foreach (KeyValuePair<int, EstimuloVisual> item in m_result)
				{
					m_pool.ReturnItem(item.Value);
				}
				m_result.Clear();
			}
			Character current2 = MainChar.current;
			if (current2 == null)
			{
				return;
			}
			m_visionInformer.EstimulosDadoA(current2, instanciasGetter, m_result);
			IReadOnlyList<ICharacter> slavesDe = Singleton<CharacteresActivos>.instance.GetSlavesDe(current2);
			if (slavesDe != null)
			{
				for (int i = 0; i < slavesDe.Count; i++)
				{
					m_visionInformer.EstimulosDadoA(slavesDe[i], instanciasGetter, m_result);
				}
			}
			if (!debugLog)
			{
				return;
			}
			foreach (KeyValuePair<int, EstimuloVisual> item2 in m_result)
			{
				Debug.Log("Estimulante: " + ((ParteQuePuedeEstimular)item2.Key/*cast due to .constrained prefix*/).ToString() + " Estimulada: " + string.Join(", ", item2.Value.partesDelCuerpoHumanoEstimuladas.Select((ParteDelCuerpoHumano p) => p.ToString())));
			}
		}
	}
}
