using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Jobs;
using UnityEngine;

namespace Assets.SystemasConstraints._Implementacion
{
	public class SystemasDeConstraintsScheduler : MonoBehaviour
	{
		public bool globalizar;

		[SerializeField]
		private Singleton[] m_systemasPre;

		[SerializeField]
		private Singleton[] m_systemas;

		private ISystemaSchedulable[] m_systemasSchedulablesPre;

		private ISystemaSchedulable[] m_systemasSchedulables;

		protected virtual void Awake()
		{
			if (globalizar)
			{
				if (base.transform.parent != null)
				{
					base.transform.SetParent(null, worldPositionStays: true);
				}
				Object.DontDestroyOnLoad(this);
			}
		}

		private void Start()
		{
			Cast(ref m_systemasSchedulablesPre, m_systemasPre);
			Cast(ref m_systemasSchedulables, m_systemas);
		}

		private static void Cast(ref ISystemaSchedulable[] casted, Singleton[] sorce)
		{
			List<ISystemaSchedulable> list = new List<ISystemaSchedulable>(sorce.Length);
			for (int i = 0; i < sorce.Length; i++)
			{
				if (sorce[i] is ISystemaSchedulable item)
				{
					list.Add(item);
				}
			}
			casted = list.ToArray();
		}

		private static JobHandle Schedule(ISystemaSchedulable[] systemas)
		{
			JobHandle jobHandle = default(JobHandle);
			for (int i = 0; i < systemas.Length; i++)
			{
				jobHandle = systemas[i].Schedule(jobHandle);
			}
			return jobHandle;
		}

		private static void Complete(ISystemaSchedulable[] systemas)
		{
			for (int i = 0; i < systemas.Length; i++)
			{
				systemas[i].Complete();
			}
		}

		public void SchedulePre()
		{
			Schedule(m_systemasSchedulablesPre);
		}

		public void CompletePre()
		{
			Complete(m_systemasSchedulablesPre);
		}

		public void Schedule()
		{
			Schedule(m_systemasSchedulables);
		}

		public void Complete()
		{
			Complete(m_systemasSchedulables);
		}
	}
}
