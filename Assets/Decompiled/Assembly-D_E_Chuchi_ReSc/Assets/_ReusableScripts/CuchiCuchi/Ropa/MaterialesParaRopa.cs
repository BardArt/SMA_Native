using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Materiales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[ProveedorMaterialesDeRopaID("ids", "labels")]
	public sealed class MaterialesParaRopa : ColeccionDeMaterialesGenerica<MaterialesParaRopa, MapaDeMaterialesParaRopa, MaterialParaRopaData>
	{
		[NonSerialized]
		private Dictionary<string, IReadOnlyList<MaterialParaRopaData>> m_materialesDePrenda = new Dictionary<string, IReadOnlyList<MaterialParaRopaData>>();

		[SerializeField]
		private LongKeyStringValueDictionary m_conversorDeIDs = new LongKeyStringValueDictionary();

		public IReadOnlyDictionary<string, IReadOnlyList<MaterialParaRopaData>> materialesDePrenda => m_materialesDePrenda;

		protected override IEnumerator PreInitData()
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				yield return null;
			}
		}

		protected override void InitSyncData(bool esEditorTime)
		{
			base.InitSyncData(esEditorTime);
			RopaParaAvatarUnificado ropaParaAvatarUnificado = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			foreach (MapaDeMaterialesParaRopa mapa in m_mapas)
			{
				foreach (MaterialParaRopaData materiale in mapa.materiales)
				{
					int num = 0;
					foreach (string item in materiale.paraPrendasID)
					{
						if (string.IsNullOrWhiteSpace(item))
						{
							Debug.LogError("material: " + materiale.stringDisplayId + " prenda id es invalida", mapa);
						}
						else if (!ropaParaAvatarUnificado.Contiene(item))
						{
							Debug.LogError("material: " + materiale.stringDisplayId + " para ropa " + item + ", no existe data para esta id de ropa", mapa);
						}
						else
						{
							num++;
						}
					}
					if (num == 0)
					{
						Debug.LogError("material: " + materiale.stringDisplayId + " no es para ninguna prenda de ropa", mapa);
					}
				}
			}
			m_materialesDePrenda.Clear();
			foreach (MaterialParaRopaData dataDeMateriale in base.dataDeMateriales)
			{
				foreach (string item2 in dataDeMateriale.paraPrendasID)
				{
					if (!m_materialesDePrenda.TryGetValue(item2, out var value))
					{
						value = new List<MaterialParaRopaData>();
						m_materialesDePrenda.Add(item2, value);
					}
					((List<MaterialParaRopaData>)value).Add(dataDeMateriale);
				}
			}
		}

		public void InyectMap(MapaDeMaterialesParaRopa map)
		{
			if (map == null)
			{
				throw new ArgumentNullException("map", "map null reference.");
			}
			m_mapas.Add(map);
		}

		[Obsolete("", true)]
		public void ObtenerDataDeMaterialesParaPrendaID(string ropaID, ICollection<MaterialParaRopaData> result)
		{
			for (int i = 0; i < base.dataDeMateriales.Count; i++)
			{
				MaterialParaRopaData materialParaRopaData = base.dataDeMateriales[i];
				if (materialParaRopaData.EsParaRopaId(ropaID))
				{
					result.Add(materialParaRopaData);
				}
			}
		}

		public string ConvertirID(long materialID)
		{
			if (!m_conversorDeIDs.TryGetValue(materialID, out var value))
			{
				Debug.LogWarning("no se pudo convertir id antigua: " + materialID + " a id nueva");
				return null;
			}
			return value;
		}

		public void LoadPosiblesMaterialesDePrenda(string prendaID, List<List<MaterialParaRopaData>> resultadoListaPorIndex, SimplePoolDeCollection<List<MaterialParaRopaData>, MaterialParaRopaData> opcionalPool = null)
		{
			if (resultadoListaPorIndex == null)
			{
				throw new ArgumentNullException("resultadoListaPorIndex", "resultadoListaPorIndex null reference.");
			}
			if (opcionalPool != null)
			{
				for (int i = 0; i < resultadoListaPorIndex.Count; i++)
				{
					opcionalPool.ReturnItem(resultadoListaPorIndex[i]);
				}
			}
			resultadoListaPorIndex.Clear();
			MapaDeRopa.RopaData ropaData = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(prendaID);
			if (ropaData == null || !m_materialesDePrenda.TryGetValue(prendaID, out var value))
			{
				return;
			}
			int num = Mathf.Clamp(ropaData.cantidadDeMateriales, 0, 100);
			for (int j = 0; j < num; j++)
			{
				List<MaterialParaRopaData> list = ((opcionalPool == null) ? new List<MaterialParaRopaData>() : opcionalPool.GetItem());
				for (int k = 0; k < value.Count; k++)
				{
					MaterialParaRopaData materialParaRopaData = value[k];
					if (materialParaRopaData.indexes.Contains(j))
					{
						list.Add(materialParaRopaData);
					}
				}
				if (list.Count == 0)
				{
					Debug.LogError("Prenda " + prendaID + " mat slot " + list?.ToString() + " has no mats", this);
				}
				resultadoListaPorIndex.Add(list);
			}
			if (resultadoListaPorIndex.Count == 0)
			{
				Debug.LogError("Prenda " + prendaID + " has no mats", this);
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Test All Pendas",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			foreach (KeyValuePair<string, IReadOnlyList<MaterialParaRopaData>> materialesDePrendum in m_materialesDePrenda)
			{
				Debug.LogWarning("___Checking PRENDA " + materialesDePrendum.Key);
				foreach (MaterialParaRopaData item in materialesDePrendum.Value)
				{
					Debug.LogWarning("____Checking MATERIAL " + item.stringId);
					if (item.IsPostInitValid())
					{
						Debug.LogWarning("is valid");
					}
					else
					{
						Debug.LogError("is not valid", base.mapaDeMaterial[item.stringId]);
					}
					if (item.address != null)
					{
						Debug.LogWarning("has addres");
					}
					else
					{
						Debug.LogError("has no addres", base.mapaDeMaterial[item.stringId]);
					}
					if (item.chanceMaterial > 0f)
					{
						Debug.LogWarning("has chance");
					}
					else
					{
						Debug.LogWarning("has no chance", base.mapaDeMaterial[item.stringId]);
					}
					if (item.indexes.Count > 0)
					{
						Debug.LogWarning("has indexes");
					}
					else
					{
						Debug.LogError("has no indexes", base.mapaDeMaterial[item.stringId]);
					}
					if (item.indexes.Distinct().Count() == item.indexes.Count)
					{
						Debug.LogWarning("has no indexes duplicated");
					}
					else
					{
						Debug.LogError("has duplicated indexes", base.mapaDeMaterial[item.stringId]);
					}
					Debug.LogWarning("____" + item.stringId + " was checked");
				}
				List<List<MaterialParaRopaData>> resultadoListaPorIndex = new List<List<MaterialParaRopaData>>();
				LoadPosiblesMaterialesDePrenda(materialesDePrendum.Key, resultadoListaPorIndex);
				Debug.LogWarning("___" + materialesDePrendum.Key + " was checked");
			}
		}
	}
}
