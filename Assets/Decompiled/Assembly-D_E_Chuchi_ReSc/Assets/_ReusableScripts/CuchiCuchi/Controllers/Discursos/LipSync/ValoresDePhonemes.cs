using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public class ValoresDePhonemes
	{
		private DiccionaryEnum<Phoneme, ValorDePhoneme> m_dic;

		[SerializeField]
		private List<ValorDePhoneme> m_lista;

		public IReadOnlyDictionary<int, ValorDePhoneme> dicc => m_dic;

		public IReadOnlyList<ValorDePhoneme> valores => m_lista;

		public ValoresDePhonemes()
		{
			ICollection enumValoresObject = typeof(Phoneme).GetEnumValoresObject();
			m_dic = new DiccionaryEnum<Phoneme, ValorDePhoneme>(enumValoresObject.Count, (Phoneme k) => (int)k);
			m_lista = new List<ValorDePhoneme>(enumValoresObject.Count);
			foreach (Phoneme item in enumValoresObject)
			{
				ValorDePhoneme valorDePhoneme = new ValorDePhoneme(item);
				m_dic.Add(item, valorDePhoneme);
				m_lista.Add(valorDePhoneme);
			}
		}

		public void CopiarSmooth(ValoresDePhonemes source, float deltaTime, float velocidad)
		{
			if (source == null || source == this)
			{
				throw new InvalidOperationException();
			}
			float maxDelta = deltaTime * velocidad;
			for (int i = 0; i < source.m_lista.Count; i++)
			{
				ValorDePhoneme valorDePhoneme = source.m_lista[i];
				ValorDePhoneme valorDePhoneme2 = m_lista[i];
				valorDePhoneme2.valor = Mathf.MoveTowards(valorDePhoneme2.valor, valorDePhoneme.valor, maxDelta);
			}
		}

		public void NormalizarDesde(ValoresDePhonemes source)
		{
			if (source == null || source == this)
			{
				throw new InvalidOperationException();
			}
			float num = 0f;
			for (int i = 0; i < source.m_lista.Count; i++)
			{
				ValorDePhoneme valorDePhoneme = source.m_lista[i];
				m_lista[i].valor = valorDePhoneme.valor;
				num += valorDePhoneme.valor;
			}
			if (num != 0f)
			{
				for (int j = 0; j < source.m_lista.Count; j++)
				{
					m_lista[j].valor /= num;
				}
			}
		}
	}
}
