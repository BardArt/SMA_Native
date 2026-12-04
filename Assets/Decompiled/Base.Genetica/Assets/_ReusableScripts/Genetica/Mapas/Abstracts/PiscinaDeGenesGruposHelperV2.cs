using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public static class PiscinaDeGenesGruposHelperV2
	{
		private static ResultadoDeGrupos<ISujeto> m_GruposResultadoTemp = new ResultadoDeGrupos<ISujeto>();

		private static Dictionary<ISujeto, HashSetList<ISujeto>> m_GruposDePoolTemp = new Dictionary<ISujeto, HashSetList<ISujeto>>();

		private static List<ISujeto> m_ListaDeSujetos_TEMP = new List<ISujeto>();

		private static Dictionary<ISujeto, Dictionary<object, GeneItem>> m_genesNuevosDeSujeto_TEMP = new Dictionary<ISujeto, Dictionary<object, GeneItem>>();

		private static HashSet<ISujeto> m_detectadosTemp = new HashSet<ISujeto>();

		public static void GenerarGrupos(bool detectarGemelos, PiscinaDeGenesDeSujetos own, PiscinaDeGenesConfig.DeteccionDeGemelosConfig deteccionDeGemelosConfig)
		{
			try
			{
				own.LoadSujetosALista(m_ListaDeSujetos_TEMP);
				if (detectarGemelos)
				{
					for (int i = 0; i < m_ListaDeSujetos_TEMP.Count; i++)
					{
						ISujeto sujeto = m_ListaDeSujetos_TEMP[i];
						Dictionary<object, GeneItem> dictionary = new Dictionary<object, GeneItem>();
						sujeto.Decodificar(dictionary);
						m_genesNuevosDeSujeto_TEMP.Add(sujeto, dictionary);
					}
					PiscinaDeGenesGemelosHelperV2.DeteccionDeGemelos(m_ListaDeSujetos_TEMP, m_genesNuevosDeSujeto_TEMP, deteccionDeGemelosConfig, m_detectadosTemp, m_GruposDePoolTemp);
				}
				else
				{
					foreach (ISujeto item in m_ListaDeSujetos_TEMP)
					{
						m_GruposDePoolTemp.Add(item, null);
					}
				}
				own.ClearGrupos();
				PoblarGrupos();
				own.AddGrupos(m_GruposResultadoTemp);
			}
			finally
			{
				m_GruposDePoolTemp.Clear();
				m_ListaDeSujetos_TEMP.Clear();
				m_genesNuevosDeSujeto_TEMP.Clear();
				m_detectadosTemp.Clear();
				m_GruposResultadoTemp.Clear();
			}
		}

		private static void PoblarGrupos()
		{
			IResultadoDeGruposAdder<ISujeto> gruposResultadoTemp = m_GruposResultadoTemp;
			gruposResultadoTemp.ClearGrupos();
			foreach (KeyValuePair<ISujeto, HashSetList<ISujeto>> item in m_GruposDePoolTemp)
			{
				ResultadoDeGrupos<ISujeto>.Grupo grupo;
				if (!m_GruposResultadoTemp.grupos.ContainsKey(item.Key))
				{
					grupo = new ResultadoDeGrupos<ISujeto>.Grupo();
					grupo.main = item.Key;
					grupo.gemelos = new List<ISujeto>();
					gruposResultadoTemp.Add(item.Key, grupo);
				}
				else
				{
					grupo = m_GruposResultadoTemp.grupos[item.Key];
				}
				if (item.Value != null && item.Value.Count > 0)
				{
					grupo.gemelos.AddRange(item.Value);
				}
			}
		}
	}
}
