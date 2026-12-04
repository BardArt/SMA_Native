using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Materiales
{
	public abstract class ColeccionDeMaterialesGenerica<TColeccion, TMapa, TData> : AsyncSingleton<TColeccion> where TColeccion : ColeccionDeMaterialesGenerica<TColeccion, TMapa, TData> where TMapa : MapaDeMaterialesGenerica<TData> where TData : MaterialData
	{
		[SerializeField]
		protected List<TMapa> m_mapas = new List<TMapa>();

		[Obsolete("", true)]
		private Dictionary<long, TData> m_dataDeMaterialID = new Dictionary<long, TData>();

		private Dictionary<string, TData> m_dataDeMaterialPorID = new Dictionary<string, TData>();

		private List<TData> m_dataDeMateriales = new List<TData>();

		private Dictionary<string, TMapa> m_mapaDeMaterial = new Dictionary<string, TMapa>();

		public static ICollection<string> ids => AsyncSingleton<TColeccion>.instance.m_dataDeMaterialPorID.Keys;

		public static ICollection<string> labels => AsyncSingleton<TColeccion>.instance.m_dataDeMaterialPorID.Values.Select((TData v) => v.stringDisplayId).ToArray();

		[Obsolete("", true)]
		public IReadOnlyDictionary<long, TData> dataDeMaterialID => m_dataDeMaterialID;

		public IReadOnlyDictionary<string, TData> dataDeMaterialPorID => m_dataDeMaterialPorID;

		public IReadOnlyList<TData> dataDeMateriales => m_dataDeMateriales;

		public IReadOnlyDictionary<string, TMapa> mapaDeMaterial => m_mapaDeMaterial;

		protected override void InitSyncData(bool esEditorTime)
		{
			m_dataDeMaterialPorID.Clear();
			m_dataDeMateriales.Clear();
			m_mapaDeMaterial.Clear();
			foreach (TMapa mapa in m_mapas)
			{
				foreach (TData materiale in mapa.materiales)
				{
					if (!materiale.IsPreInitValid())
					{
						Debug.LogError("item de ropa no es pre init valido name: " + materiale.nombreCorto + " Id: " + materiale.stringDisplayId);
						continue;
					}
					if (!materiale.iniciado)
					{
						materiale.Init();
					}
					if (!materiale.IsPostInitValid())
					{
						Debug.LogError("item de ropa no es post init valido name: " + materiale.nombreCorto + " Id: " + materiale.stringDisplayId);
						continue;
					}
					m_dataDeMateriales.Add(materiale);
					m_mapaDeMaterial.Add(materiale.stringId, mapa);
				}
			}
			for (int num = m_dataDeMateriales.Count - 1; num >= 0; num--)
			{
				TData val = m_dataDeMateriales[num];
				if (m_dataDeMaterialPorID.ContainsKey(val.stringId))
				{
					Debug.LogError("item de ropa con id repetido id: " + val.stringId + "  name: " + val.nombreCompleto);
					m_dataDeMateriales.RemoveAt(num);
				}
				else
				{
					m_dataDeMaterialPorID.Add(val.stringId, val);
				}
			}
		}

		public TData ObtenerData(string materialID)
		{
			if (string.IsNullOrWhiteSpace(materialID))
			{
				return null;
			}
			if (!m_dataDeMaterialPorID.TryGetValue(materialID, out var value))
			{
				Debug.LogWarning("material de id " + materialID + ", fallo, material no esta en singleton de IDs");
				return null;
			}
			return value;
		}
	}
}
