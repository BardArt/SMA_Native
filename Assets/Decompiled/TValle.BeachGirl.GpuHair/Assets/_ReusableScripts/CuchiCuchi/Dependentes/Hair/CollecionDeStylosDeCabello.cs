using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public sealed class CollecionDeStylosDeCabello : Singleton<CollecionDeStylosDeCabello>
	{
		[SerializeField]
		private EstiloDeCabelloGpu m_styloLargo;

		[SerializeField]
		private EstiloDeCabelloGpu m_styloCorto;

		[Header("Ojo: no modificar orden,a no ser q sea necesario")]
		[SerializeField]
		[CoolArrayItem(reorderable = false)]
		private List<EstiloDeCabelloGpu> m_stylos = new List<EstiloDeCabelloGpu>();

		public EstiloDeCabelloGpu styloLargo => m_styloLargo;

		public EstiloDeCabelloGpu styloCorto => m_styloCorto;

		public IReadOnlyList<EstiloDeCabelloGpu> stylos => m_stylos;

		public int Count => m_stylos.Count;

		public EstiloDeCabelloGpu this[int index]
		{
			get
			{
				if (!m_stylos.ContieneIndex(index))
				{
					return null;
				}
				return m_stylos[index];
			}
		}

		public int IndexOf(EstiloDeCabelloGpu style)
		{
			return m_stylos.IndexOf(style);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				if (m_styloCorto == null)
				{
					throw new ArgumentNullException("m_styloCorto", "m_styloCorto null reference.");
				}
				if (m_styloLargo == null)
				{
					throw new ArgumentNullException("m_styloLargo", "m_styloLargo null reference.");
				}
			}
		}
	}
}
