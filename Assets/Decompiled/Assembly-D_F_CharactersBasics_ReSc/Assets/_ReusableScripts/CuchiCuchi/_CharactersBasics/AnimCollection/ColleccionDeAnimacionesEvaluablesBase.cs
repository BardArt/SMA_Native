using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.AnimCollection
{
	[Obsolete("", true)]
	public abstract class ColleccionDeAnimacionesEvaluablesBase<Tsingle, Titem> : Singleton<Tsingle> where Tsingle : ColleccionDeAnimacionesEvaluablesBase<Tsingle, Titem> where Titem : AnimacionEvaluableItemBase
	{
		[SerializeField]
		private List<EvaluadorDeAnimacionBase> m_evaluadores = new List<EvaluadorDeAnimacionBase>();

		[SerializeField]
		private List<Titem> m_animaciones = new List<Titem>();

		private Comparison<(int, float)> m_comparison;

		private List<(int, float)> m_animsIndexScores = new List<(int, float)>();

		protected override void InitData(bool esEditorTime)
		{
			m_comparison = ((int, float) x, (int, float) y) => y.Item2.CompareTo(x.Item2);
			for (int num = 0; num < m_animaciones.Count; num++)
			{
				Titem val = m_animaciones[num];
				Titem valueOrDefault = m_animaciones.GetValueOrDefault(num - 1);
				Titem valueOrDefault2 = m_animaciones.GetValueOrDefault(num + 1);
				int num2 = ((val.canLerp && valueOrDefault != null && valueOrDefault.canLerp) ? (num - 1) : num);
				int num3 = ((val.canLerp && valueOrDefault2 != null && valueOrDefault2.canLerp) ? (num + 1) : num);
				val.calculedValue = Mathf.InverseLerp(0f, m_animaciones.Count - 1, num);
				val.minCalculedValue = Mathf.InverseLerp(0f, m_animaciones.Count - 1, num2);
				val.maxCalculedValue = Mathf.InverseLerp(0f, m_animaciones.Count - 1, num3);
				val.minCalculedValue = Mathf.Lerp(val.minCalculedValue, val.calculedValue, 0.5f);
				val.maxCalculedValue = Mathf.Lerp(val.maxCalculedValue, val.calculedValue, 0.5f);
			}
		}

		public AnimacionEvaluableItemBase ObtenerParaCharacter(Character character)
		{
			if (m_animaciones.Count == 0)
			{
				throw new InvalidOperationException();
			}
			try
			{
				for (int i = 0; i < m_animaciones.Count; i++)
				{
					m_animsIndexScores.Add((i, 0f));
				}
				m_animsIndexScores.Shuffle();
				for (int j = 0; j < m_animsIndexScores.Count; j++)
				{
					int item = m_animsIndexScores[j].Item1;
					Titem val = m_animaciones[item];
					float num = 0f;
					for (int k = 0; k < m_evaluadores.Count; k++)
					{
						EvaluadorDeAnimacionBase evaluadorDeAnimacionBase = m_evaluadores[k];
						num += evaluadorDeAnimacionBase.Score(val, character);
					}
					m_animsIndexScores[j] = (item, UnityEngine.Random.Range(Mathf.Lerp(0f, num, val.probabilidad / 100f), num));
				}
				m_animsIndexScores.Sort(m_comparison);
				return m_animaciones[m_animsIndexScores[0].Item1];
			}
			finally
			{
				m_animsIndexScores.Clear();
			}
		}
	}
}
