using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public class EnvolturaDeProbabilidadDePalabra
	{
		[ReadOnlyUI]
		[SerializeField]
		private PalabraConSexo m_palabra;

		[SerializeField]
		private float m_normalizedChance;

		[SerializeField]
		private int m_index;

		[SerializeField]
		private float m_chanceRangeInferior;

		public PalabraConSexo palabra => m_palabra;

		public int index => m_index;

		public float chanceRangeInferior => m_chanceRangeInferior;

		public float chanceRangeSuperior => m_chanceRangeInferior + m_normalizedChance;

		public EnvolturaDeProbabilidadDePalabra(PalabraConSexo palabra)
		{
			m_palabra = palabra;
		}

		public void Init(float provTotal, int index, IList<EnvolturaDeProbabilidadDePalabra> anteriores)
		{
			if (m_palabra == null)
			{
				throw new ArgumentNullException("m_palabra", "m_palabra null reference.");
			}
			m_palabra.FixChance();
			if (provTotal <= 0f)
			{
				throw new InvalidOperationException();
			}
			m_index = index;
			m_normalizedChance = m_palabra.chance / provTotal;
			if (anteriores == null)
			{
				throw new ArgumentNullException("anteriores", "anteriores null reference.");
			}
			m_chanceRangeInferior = 0f;
			for (int i = 0; i < anteriores.Count; i++)
			{
				m_chanceRangeInferior += anteriores[i].m_normalizedChance;
			}
			if (chanceRangeSuperior > 1f)
			{
				m_chanceRangeInferior = 1f - m_normalizedChance;
			}
			if (chanceRangeInferior >= 1f)
			{
				throw new InvalidOperationException();
			}
			m_palabra.Init();
		}
	}
}
