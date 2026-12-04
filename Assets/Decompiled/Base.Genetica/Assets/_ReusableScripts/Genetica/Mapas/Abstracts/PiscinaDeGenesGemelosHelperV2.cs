using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public static class PiscinaDeGenesGemelosHelperV2
	{
		private static PiscinaDeGenesConfig.DeteccionDeGemelosConfig m_deteccionDeGemelosConfigTemp;

		private static Dictionary<ISujeto, Dictionary<object, GeneItem>> m_genesDeSujetosTemp;

		private static HashSet<ISujeto> m_detectadosTemp;

		private static Dictionary<ISujeto, HashSetList<ISujeto>> m_gruposResultadoTemp;

		private static Func<ISujeto, ISujeto, bool> m_isCollision;

		private static Action<ISujeto, ISujeto> m_onCollision;

		private static Func<ISujeto, ISujeto, bool> isCollision
		{
			get
			{
				if (m_isCollision == null)
				{
					m_isCollision = IsCollision;
				}
				return m_isCollision;
			}
		}

		private static Action<ISujeto, ISujeto> onCollision
		{
			get
			{
				if (m_onCollision == null)
				{
					m_onCollision = OnCollision;
				}
				return m_onCollision;
			}
		}

		public static void DeteccionDeGemelos(List<ISujeto> sujetos, Dictionary<ISujeto, Dictionary<object, GeneItem>> genesDeSujetos, PiscinaDeGenesConfig.DeteccionDeGemelosConfig deteccionDeGemelosConfig, HashSet<ISujeto> detectadosResultado, Dictionary<ISujeto, HashSetList<ISujeto>> gruposResultado)
		{
			if (deteccionDeGemelosConfig == null || !deteccionDeGemelosConfig.detectar)
			{
				return;
			}
			if (sujetos == null)
			{
				sujetos = genesDeSujetos.Keys.ToList();
			}
			if (sujetos.Count != genesDeSujetos.Count)
			{
				throw new InvalidOperationException();
			}
			try
			{
				gruposResultado.Clear();
				detectadosResultado.Clear();
				m_gruposResultadoTemp = gruposResultado;
				m_detectadosTemp = detectadosResultado;
				m_deteccionDeGemelosConfigTemp = deteccionDeGemelosConfig;
				m_genesDeSujetosTemp = genesDeSujetos;
				foreach (ISujeto sujeto in sujetos)
				{
					m_gruposResultadoTemp.Add(sujeto, new HashSetList<ISujeto>());
				}
				sujetos.CheckColisionDESC(isCollision, onCollision);
			}
			finally
			{
				m_gruposResultadoTemp = null;
				m_deteccionDeGemelosConfigTemp = null;
				m_genesDeSujetosTemp = null;
				m_detectadosTemp = null;
			}
		}

		private static bool IsCollision(ISujeto a, ISujeto b)
		{
			if (m_detectadosTemp.Contains(a) || m_detectadosTemp.Contains(b))
			{
				return false;
			}
			Dictionary<object, GeneItem> dictionary = m_genesDeSujetosTemp[a];
			Dictionary<object, GeneItem> genesB = m_genesDeSujetosTemp[b];
			Dictionary<object, GeneItem>.KeyCollection keys = dictionary.Keys;
			return SonGemelos(dictionary, genesB, keys, m_deteccionDeGemelosConfigTemp);
		}

		private static bool SonGemelos(Dictionary<object, GeneItem> genesA, Dictionary<object, GeneItem> genesB, ICollection<object> identificadores, PiscinaDeGenesConfig.DeteccionDeGemelosConfig deteccionDeGemelosConfig)
		{
			float num = 0f;
			foreach (object identificadore in identificadores)
			{
				if (genesB.TryGetValue(identificadore, out var value) && genesA[identificadore].EsIgualA(ref value, deteccionDeGemelosConfig.umbralGeneEsIgual, out var score))
				{
					num += score;
				}
			}
			float num2 = identificadores.Count;
			return num / num2 * 100f >= deteccionDeGemelosConfig.porcentajeGenesSonIguales;
		}

		private static void OnCollision(ISujeto a, ISujeto b)
		{
			Debug.Log("Sujetos son gemelos: " + a.name + ", " + b.name);
			m_detectadosTemp.Add(b);
			try
			{
				m_gruposResultadoTemp[a].Add(b);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("exepcion ahead");
				throw ex;
			}
			m_gruposResultadoTemp.Remove(b);
		}
	}
}
