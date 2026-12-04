using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Globales
{
	public class MapasDeSonidosDeExpresionesVerbalesSexuales : Singleton<MapasDeSonidosDeExpresionesVerbalesSexuales>
	{
		[Serializable]
		public class PersonalidadData
		{
			[SerializeField]
			private int m_personalidadID;

			[SerializeField]
			private List<MapaDataEmocional> m_mapasGasp;

			[SerializeField]
			private List<ExpresionVerbalData> m_mapasOrgasmo;

			private List<ExpresionVerbalData> m_mapasOrgasmoAleatorioOrden;

			private List<MapaData> m_mapasGaspPlacer;

			private List<MapaData> m_mapasGaspDolor;

			private List<MapaData> m_mapasGaspPlacerAleatorioOrden;

			private List<MapaData> m_mapasGaspDolorAleatorioOrden;

			public int personalidadID => m_personalidadID;

			public IReadOnlyList<MapaData> mapasGaspPlacer => m_mapasGaspPlacer;

			public IReadOnlyList<MapaData> mapasGaspDolor => m_mapasGaspDolor;

			public IReadOnlyList<ExpresionVerbalData> mapasOrgasmo => m_mapasOrgasmo;

			public ExpresionVerbalData ObtenerMapaDeOrgasmo(ExpresionVerbalData ultimo = null)
			{
				m_mapasOrgasmoAleatorioOrden.Shuffle();
				ExpresionVerbalData result = null;
				ExpresionVerbalData expresionVerbalData = null;
				for (int i = 0; i < m_mapasOrgasmoAleatorioOrden.Count; i++)
				{
					ExpresionVerbalData expresionVerbalData2 = m_mapasOrgasmoAleatorioOrden[i];
					result = expresionVerbalData2;
					if (expresionVerbalData2 != ultimo)
					{
						expresionVerbalData = expresionVerbalData2;
						break;
					}
				}
				if (expresionVerbalData != null)
				{
					return expresionVerbalData;
				}
				return result;
			}

			public ExpresionVerbalData TryObtenerMapaPlacer(float emocionValor, ExpresionVerbalData ultimo = null, ExpresionVerbalData penultimo = null)
			{
				m_mapasGaspPlacerAleatorioOrden.Shuffle();
				ExpresionVerbalData result = null;
				ExpresionVerbalData expresionVerbalData = null;
				for (int i = 0; i < m_mapasGaspPlacerAleatorioOrden.Count; i++)
				{
					MapaData mapaData = m_mapasGaspPlacerAleatorioOrden[i];
					if (emocionValor >= mapaData.minEmocionValue && emocionValor <= mapaData.maxEmocionValue)
					{
						result = mapaData.mapa;
						if (mapaData.mapa != ultimo && mapaData.mapa != penultimo)
						{
							expresionVerbalData = mapaData.mapa;
							break;
						}
					}
				}
				if (expresionVerbalData != null)
				{
					return expresionVerbalData;
				}
				return result;
			}

			public ExpresionVerbalData TryObtenerMapaDolor(float emocionValor, ExpresionVerbalData ultimo = null)
			{
				m_mapasGaspDolorAleatorioOrden.Shuffle();
				ExpresionVerbalData result = null;
				ExpresionVerbalData expresionVerbalData = null;
				for (int i = 0; i < m_mapasGaspDolorAleatorioOrden.Count; i++)
				{
					MapaData mapaData = m_mapasGaspDolorAleatorioOrden[i];
					if (emocionValor >= mapaData.minEmocionValue && emocionValor <= mapaData.maxEmocionValue)
					{
						result = mapaData.mapa;
						if (mapaData.mapa != ultimo)
						{
							expresionVerbalData = mapaData.mapa;
							break;
						}
					}
				}
				if (expresionVerbalData != null)
				{
					return expresionVerbalData;
				}
				return result;
			}

			public void Init()
			{
				m_mapasGaspPlacer = new List<MapaData>();
				m_mapasGaspDolor = new List<MapaData>();
				m_mapasGaspPlacerAleatorioOrden = new List<MapaData>();
				m_mapasGaspDolorAleatorioOrden = new List<MapaData>();
				m_mapasOrgasmoAleatorioOrden = new List<ExpresionVerbalData>(m_mapasOrgasmo.Distinct());
				if (m_mapasOrgasmo.Count != m_mapasOrgasmoAleatorioOrden.Count)
				{
					Debug.LogError("cantidad de orgasmos es diferente");
				}
				HashSet<ExpresionVerbalData> hashSet = new HashSet<ExpresionVerbalData>();
				for (int i = 0; i < m_mapasGasp.Count; i++)
				{
					MapaDataEmocional mapaDataEmocional = m_mapasGasp[i];
					if (mapaDataEmocional?.mapaData?.mapa == null)
					{
						Debug.LogError("Mapa es nullo en index: " + i + " en personalidad: " + m_personalidadID);
						continue;
					}
					if (!hashSet.Add(mapaDataEmocional.mapaData.mapa))
					{
						Debug.LogError("Mapa esta repetido: " + mapaDataEmocional.mapaData.mapa.name, mapaDataEmocional.mapaData.mapa);
						continue;
					}
					m_mapasGaspPlacer.Add(mapaDataEmocional.mapaData);
					m_mapasGaspPlacerAleatorioOrden.Add(mapaDataEmocional.mapaData);
					if (mapaDataEmocional.puedeSerDolor)
					{
						MapaData mapaData = new MapaData();
						mapaData.minEmocionValue = 0f;
						mapaData.maxEmocionValue = 100f;
						mapaData.mapa = mapaDataEmocional.mapaData.mapa;
						m_mapasGaspDolor.Add(mapaData);
						m_mapasGaspDolorAleatorioOrden.Add(mapaData);
					}
				}
			}
		}

		[Serializable]
		public class MapaDataEmocional
		{
			public bool puedeSerDolor;

			[HideInInspector]
			[Obsolete]
			public bool esPreOrgasmo;

			public MapaData mapaData;
		}

		[Serializable]
		public class MapaData
		{
			[Range(0f, 100f)]
			public float minEmocionValue;

			[Range(0f, 100f)]
			public float maxEmocionValue = 100f;

			public ExpresionVerbalData mapa;
		}

		[Header("NO cambiar el orden de las personalidades, ya que se alterarian las voces de las modelos en save")]
		[SerializeField]
		private List<PersonalidadData> m_mapas;

		public IReadOnlyList<PersonalidadData> mapas => m_mapas;

		protected override void DoAwake()
		{
			base.DoAwake();
			for (int i = 0; i < m_mapas.Count; i++)
			{
				m_mapas[i].Init();
			}
		}

		public ExpresionVerbalData TryObtenerMapaPlacer(int personalidadIndex, float emocionValor, ExpresionVerbalData ultimo = null, ExpresionVerbalData penultimo = null)
		{
			if (!m_mapas.ContieneIndex(personalidadIndex))
			{
				return null;
			}
			return m_mapas[personalidadIndex].TryObtenerMapaPlacer(emocionValor, ultimo, penultimo);
		}

		public ExpresionVerbalData TryObtenerMapaDolor(int personalidadIndex, float emocionValor, ExpresionVerbalData ultimo = null)
		{
			if (!m_mapas.ContieneIndex(personalidadIndex))
			{
				return null;
			}
			return m_mapas[personalidadIndex].TryObtenerMapaDolor(emocionValor, ultimo);
		}

		public ExpresionVerbalData ObtenerMapaDeOrgasmo(int personalidadIndex, ExpresionVerbalData ultimo = null)
		{
			if (!m_mapas.ContieneIndex(personalidadIndex))
			{
				return null;
			}
			return m_mapas[personalidadIndex].ObtenerMapaDeOrgasmo(ultimo);
		}
	}
}
