using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public static class PiscinaDeGenesAvanzarGeneracionHelper
	{
		private static List<ISujeto> m_ListaDeSujetos_TEMP = new List<ISujeto>();

		private static List<ISujeto> m_viejos_TEMP_OTHER = new List<ISujeto>();

		public static void AvanzarUnaGeneracionDesdeOtherInPlace(Func<ISujeto> randomProducerDelegate, PiscinaDeGenesDeSujetos own, PiscinaDeGenesDeSujetos other, bool detectarGemelos)
		{
			try
			{
				if (randomProducerDelegate == null)
				{
					throw new ArgumentNullException("randomProducerDelegate", "randomProducerDelegate null reference.");
				}
				FixFitness(other.ObtenerGruposDeSujetos(), detectarGemelos);
				other.LoadSujetosALista(m_viejos_TEMP_OTHER);
				own.LoadSujetosALista(m_ListaDeSujetos_TEMP);
				PiscinaDeSujetosReproduccionHelperV2.AvanzarUnaGeneracionSinConjuntos(own, other.CountGrupos, randomProducerDelegate, m_viejos_TEMP_OTHER, m_ListaDeSujetos_TEMP);
				own.ClearSujetos();
				own.AddSujetos(m_ListaDeSujetos_TEMP);
				own.GenerarGrupos(detectarGemelos);
			}
			finally
			{
				m_viejos_TEMP_OTHER.Clear();
				m_ListaDeSujetos_TEMP.Clear();
			}
		}

		public static void AvanzarUnaGeneracionDesdeOtherInPlace(Func<ISujeto> randomProducerDelegate, PiscinaDeGenesDeSujetos own, PiscinaDeGenesDeSujetos other, IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntos, bool detectarGemelos)
		{
			try
			{
				FixFitness(other.ObtenerGruposDeSujetos(), detectarGemelos);
				other.LoadSujetosALista(m_viejos_TEMP_OTHER);
				own.LoadSujetosALista(m_ListaDeSujetos_TEMP);
				PiscinaDeSujetosReproduccionHelperV2.AvanzarUnaGeneracion(own, other.CountGrupos, randomProducerDelegate, m_viejos_TEMP_OTHER, m_ListaDeSujetos_TEMP, conjuntos);
				own.ClearSujetos();
				own.AddSujetos(m_ListaDeSujetos_TEMP);
				own.GenerarGrupos(detectarGemelos);
			}
			finally
			{
				m_viejos_TEMP_OTHER.Clear();
				m_ListaDeSujetos_TEMP.Clear();
			}
		}

		public static void FixFitness(IGruposDeSujetos grupos, bool detectarGemelos)
		{
			foreach (IGrupoDeSujetos grupo in grupos.grupos)
			{
				ISujeto main = grupo.main;
				IReadOnlyCollection<ISujeto> gemelos = grupo.gemelos;
				if (gemelos == null || gemelos.Count == 0)
				{
					continue;
				}
				foreach (ISujeto item in gemelos)
				{
					foreach (IConjuntoDeGenes conjunto in main.conjuntos)
					{
						if (item.conjuntoPorNombre.TryGetValue(conjunto.conjuntoName, out var value) && value.fitnes <= 0f)
						{
							if (detectarGemelos)
							{
								value.fitnes = Mathf.Clamp01(conjunto.fitnes - UnityEngine.Random.Range(0f, conjunto.fitnes * 0.1f));
							}
							else
							{
								value.fitnes = Mathf.Clamp01(conjunto.fitnes * UnityEngine.Random.Range(0.01f, 0.1f));
							}
						}
					}
				}
			}
		}
	}
}
