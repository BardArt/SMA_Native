using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public abstract class RopaParaAvatarBase<T> : AsyncSingleton<T>, IRopaParaAvatar where T : RopaParaAvatarBase<T>
	{
		[SerializeField]
		protected List<MapaDeRopa> m_mapas = new List<MapaDeRopa>();

		[NonSerialized]
		[Obsolete("", true)]
		private Dictionary<int, MapaDeRopa.RopaData> m_ropaDisponible = new Dictionary<int, MapaDeRopa.RopaData>();

		[NonSerialized]
		private Dictionary<string, MapaDeRopa.RopaData> m_ropaDisponibleV2 = new Dictionary<string, MapaDeRopa.RopaData>();

		[NonSerialized]
		private Dictionary<MapaDeRopa.TipoDePrenda, IReadOnlyList<MapaDeRopa.RopaData>> m_prendasPorTipo = new Dictionary<MapaDeRopa.TipoDePrenda, IReadOnlyList<MapaDeRopa.RopaData>>();

		private Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> m_subPrendasDePrenda;

		private Dictionary<MapaDeRopa.RopaData, MapaDeRopa.RopaData> m_padreDePrenda;

		private Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> m_padresDePrenda;

		private static List<MapaDeRopa.RopaData> rootsTEMP = new List<MapaDeRopa.RopaData>();

		private static SimplePool<List<MapaDeRopa.RopaData>> m_poolDeHeraquia = new SimplePool<List<MapaDeRopa.RopaData>>();

		private static SimplePool<HashSetList<string>> m_poolDeSubPrendas = new SimplePool<HashSetList<string>>();

		private static Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> m_tempAcendencia = new Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>>();

		public static ICollection<string> ids => AsyncSingleton<T>.instance.m_ropaDisponibleV2.Keys;

		public static ICollection<string> labels => AsyncSingleton<T>.instance.m_ropaDisponibleV2.Values.Select((MapaDeRopa.RopaData v) => v.stringDisplayId).ToArray();

		public IReadOnlyDictionary<string, MapaDeRopa.RopaData> dataDeRopaPorID => m_ropaDisponibleV2;

		public IReadOnlyDictionary<MapaDeRopa.TipoDePrenda, IReadOnlyList<MapaDeRopa.RopaData>> prendasPorTipo => m_prendasPorTipo;

		public IReadOnlyDictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> subPrendasDePrenda => m_subPrendasDePrenda;

		[Obsolete("still works, but returns the first parent")]
		public IReadOnlyDictionary<MapaDeRopa.RopaData, MapaDeRopa.RopaData> padreDePrenda => m_padreDePrenda;

		public IReadOnlyDictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> padresDePrenda => m_padresDePrenda;

		protected override void InitSyncData(bool esEditorTime)
		{
			m_ropaDisponibleV2 = new Dictionary<string, MapaDeRopa.RopaData>();
			List<(MapaDeRopa.RopaData, MapaDeRopa)> list = new List<(MapaDeRopa.RopaData, MapaDeRopa)>();
			foreach (MapaDeRopa mapa in m_mapas)
			{
				foreach (MapaDeRopa.RopaData pieza in mapa.piezas)
				{
					if (!pieza.IsPreInitValid())
					{
						Debug.LogError("item de ropa no es pre init valido name: " + pieza.nombreCorto + " Id: " + pieza.stringId, mapa);
						continue;
					}
					if (!pieza.iniciado)
					{
						pieza.Init();
					}
					if (!pieza.IsPostInitValid())
					{
						Debug.LogError("item de ropa no es post init valido name: " + pieza.nombreCorto + " Id: " + pieza.stringId, mapa);
						continue;
					}
					FixCubreAndSex(mapa);
					list.Add((pieza, mapa));
				}
			}
			m_prendasPorTipo.Clear();
			foreach (MapaDeRopa.TipoDePrenda item2 in typeof(MapaDeRopa.TipoDePrenda).GetEnumValoresObject())
			{
				m_prendasPorTipo.Add(item2, new List<MapaDeRopa.RopaData>());
			}
			foreach (var item3 in list)
			{
				var (ropaData, _) = item3;
				if (m_ropaDisponibleV2.ContainsKey(ropaData.stringId))
				{
					Debug.LogError("item de ropa con id repetido id: " + ropaData.stringId + "  name: " + ropaData.nombreCompleto, item3.Item2);
					continue;
				}
				m_ropaDisponibleV2.Add(ropaData.stringId, ropaData);
				if (!m_prendasPorTipo.TryGetValue(ropaData.tipoDePrenda, out var value))
				{
					value = new List<MapaDeRopa.RopaData>();
					m_prendasPorTipo.Add(ropaData.tipoDePrenda, value);
				}
				((List<MapaDeRopa.RopaData>)value).Add(ropaData);
			}
			foreach (var item4 in list)
			{
				var (ropaData2, _) = item4;
				if (!string.IsNullOrWhiteSpace(ropaData2.idParaMaterialesString) && !m_ropaDisponibleV2.ContainsKey(ropaData2.idParaMaterialesString))
				{
					Debug.LogError("id para materiales no existe : " + item4.Item1.idParaMaterialesString + " name: " + item4.Item1.nombreCompleto, item4.Item2);
				}
				foreach (MapaDeRopa.RopaData.Interacciones interaccione in ropaData2.interacciones)
				{
					if (!m_ropaDisponibleV2.ContainsKey(interaccione.subPrendaIDString))
					{
						Debug.LogError("sub prenda id: " + item4.Item1.idParaMaterialesString + " de interaccion: " + interaccione.id.ToString() + " no existe, name: " + item4.Item1.nombreCompleto, item4.Item2);
					}
				}
			}
			m_subPrendasDePrenda = new Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>>();
			m_padreDePrenda = new Dictionary<MapaDeRopa.RopaData, MapaDeRopa.RopaData>();
			m_padresDePrenda = new Dictionary<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>>();
			foreach (var item5 in list)
			{
				MapaDeRopa.RopaData item = item5.Item1;
				if (!m_subPrendasDePrenda.TryGetValue(item, out var value2))
				{
					value2 = new List<MapaDeRopa.RopaData>();
					m_subPrendasDePrenda.Add(item, value2);
				}
				foreach (MapaDeRopa.RopaData.Interacciones interaccione2 in item.interacciones)
				{
					if (dataDeRopaPorID.TryGetValue(interaccione2.subPrendaIDString, out var value3))
					{
						m_padreDePrenda.TryAdd(value3, item);
						if (!m_padresDePrenda.TryGetValue(value3, out var value4))
						{
							value4 = new List<MapaDeRopa.RopaData>();
							m_padresDePrenda.Add(value3, value4);
						}
						if (!value4.Contains(item))
						{
							value4.Add(item);
						}
						if (!value2.Contains(value3))
						{
							value2.Add(value3);
						}
					}
				}
			}
		}

		protected void FixCubreAndSex(MapaDeRopa map)
		{
			if (map == null)
			{
				throw new ArgumentNullException("map", "map null reference.");
			}
			for (int i = 0; i < map.piezas.Count; i++)
			{
				MapaDeRopa.RopaData ropaData = map.piezas[i];
				RopaCubre cubreFlag = ropaData.cubreFlag;
				switch (ropaData.paraSexo)
				{
				case Sexo.masculino:
					cubreFlag &= ~(RopaCubre.labiosVaginales | RopaCubre.vaginaHole);
					break;
				case Sexo.femenino:
					cubreFlag &= ~(RopaCubre.pene | RopaCubre.testiculos);
					break;
				default:
					Debug.LogError("pieza de ropa: " + ropaData.stringDisplayId + " sexo es incorecto");
					continue;
				}
				ropaData.cubreFlag = cubreFlag;
			}
		}

		public bool Contiene(string ropaId)
		{
			if (string.IsNullOrWhiteSpace(ropaId))
			{
				return false;
			}
			return m_ropaDisponibleV2.ContainsKey(ropaId);
		}

		public bool PiezaEsMainPrenda(string ropaId)
		{
			if (string.IsNullOrWhiteSpace(ropaId))
			{
				return false;
			}
			if (!m_ropaDisponibleV2.TryGetValue(ropaId, out var value))
			{
				return false;
			}
			return !m_padresDePrenda.ContainsKey(value);
		}

		public MapaDeRopa.RopaData ObtenerData(string ropaId)
		{
			if (string.IsNullOrWhiteSpace(ropaId))
			{
				return null;
			}
			if (!m_ropaDisponibleV2.TryGetValue(ropaId, out var value))
			{
				Debug.LogWarning("ropa de id " + ropaId + ", fallo, pieza no esta en singleton de IDs");
				return null;
			}
			return value;
		}

		public MapaDeRopa.RopaData SeleccionarFirstSubPrenda(string ropaId, Predicate<MapaDeRopa.RopaData> selector)
		{
			MapaDeRopa.RopaData ropaData = ObtenerData(ropaId);
			if (ropaData == null)
			{
				return null;
			}
			return FindDeep(ropaData, this, selector);
		}

		public MapaDeRopa.RopaData SeleccionarBestSubPrenda(string ropaId, Predicate<MapaDeRopa.RopaData> selector)
		{
			MapaDeRopa.RopaData ropaData = ObtenerData(ropaId);
			if (ropaData == null)
			{
				return null;
			}
			MapaDeRopa.RopaData best = null;
			int bestScore = -1;
			FindBestDeep(ropaData, this, selector, ropaData.cubreFlag, ref best, ref bestScore);
			return best;
		}

		private static MapaDeRopa.RopaData FindDeep(MapaDeRopa.RopaData data, IRopaParaAvatar ropaParaAvatar, Predicate<MapaDeRopa.RopaData> selector)
		{
			if (selector(data))
			{
				return data;
			}
			for (int i = 0; i < data.interacciones.Count; i++)
			{
				MapaDeRopa.RopaData.Interacciones interacciones = data.interacciones[i];
				MapaDeRopa.RopaData ropaData = ropaParaAvatar.ObtenerData(interacciones.subPrendaIDString);
				if (ropaData != null)
				{
					MapaDeRopa.RopaData ropaData2 = FindDeep(ropaData, ropaParaAvatar, selector);
					if (ropaData2 != null)
					{
						return ropaData2;
					}
				}
			}
			return null;
		}

		private static void FindBestDeep(MapaDeRopa.RopaData data, IRopaParaAvatar ropaParaAvatar, Predicate<MapaDeRopa.RopaData> selector, RopaCubre originalFlags, ref MapaDeRopa.RopaData best, ref int bestScore)
		{
			if (selector(data))
			{
				int num = CountSharedFlags(originalFlags, data.cubreFlag);
				if (num > bestScore)
				{
					bestScore = num;
					best = data;
				}
			}
			for (int i = 0; i < data.interacciones.Count; i++)
			{
				MapaDeRopa.RopaData.Interacciones interacciones = data.interacciones[i];
				MapaDeRopa.RopaData ropaData = ropaParaAvatar.ObtenerData(interacciones.subPrendaIDString);
				if (ropaData != null)
				{
					FindBestDeep(ropaData, ropaParaAvatar, selector, originalFlags, ref best, ref bestScore);
				}
			}
		}

		private static int CountSharedFlags(RopaCubre a, RopaCubre b)
		{
			int num = (int)(a & b);
			int num2 = 0;
			while (num != 0)
			{
				num2 += num & 1;
				num >>= 1;
			}
			return num2;
		}

		[Obsolete("still works, but returns the first parent")]
		public MapaDeRopa.RopaData ObtenerRootData(string ropaId)
		{
			MapaDeRopa.RopaData ropaData = ObtenerData(ropaId);
			if (ropaData == null)
			{
				return null;
			}
			return obtenerRootData(ropaData);
		}

		[Obsolete("still works, but returns the first parent")]
		private MapaDeRopa.RopaData obtenerRootData(MapaDeRopa.RopaData data)
		{
			if (m_padreDePrenda.TryGetValue(data, out var value))
			{
				return obtenerRootData(value);
			}
			return data;
		}

		public MapaDeRopa.RopaData ObtenerFirstRootData(string ropaId)
		{
			try
			{
				ObtenerRootData(ropaId, rootsTEMP);
				if (rootsTEMP.Count == 0)
				{
					return null;
				}
				return rootsTEMP[0];
			}
			finally
			{
				rootsTEMP.Clear();
			}
		}

		public void ObtenerRootData(string ropaId, List<MapaDeRopa.RopaData> roots)
		{
			MapaDeRopa.RopaData ropaData = ObtenerData(ropaId);
			if (ropaData != null)
			{
				HashSet<MapaDeRopa.RopaData> hashSet = new HashSet<MapaDeRopa.RopaData>();
				hashSet.Add(ropaData);
				obtenerRootData(ropaData, hashSet);
				roots.AddRange(hashSet);
			}
		}

		private void obtenerRootData(MapaDeRopa.RopaData data, HashSet<MapaDeRopa.RopaData> todosLosPadres)
		{
			if (m_padresDePrenda.TryGetValue(data, out var value))
			{
				if (value.Count > 0)
				{
					todosLosPadres.Remove(data);
				}
				for (int i = 0; i < value.Count; i++)
				{
					todosLosPadres.Add(value[i]);
				}
				for (int j = 0; j < value.Count; j++)
				{
					obtenerRootData(value[j], todosLosPadres);
				}
			}
			else
			{
				todosLosPadres.Add(data);
			}
		}

		public void SeleccionarJerarquiaPadres(string padreRopaId, string hijoRopaId, IList<MapaDeRopa.RopaData> padres)
		{
			try
			{
				MapaDeRopa.RopaData ropaData = ObtenerData(padreRopaId);
				if (ropaData == null)
				{
					return;
				}
				MapaDeRopa.RopaData ropaData2 = ObtenerData(hijoRopaId);
				if (ropaData2 == null)
				{
					return;
				}
				GenerarAcendencia(ropaData, this);
				if (m_tempAcendencia.TryGetValue(ropaData2, out var value))
				{
					for (int i = 0; i < value.Count; i++)
					{
						padres.Add(value[i]);
					}
				}
			}
			finally
			{
				FinalizarDecendencia();
			}
		}

		private static void GenerarAcendencia(MapaDeRopa.RopaData data, IRopaParaAvatar ropaParaAvatar)
		{
			if (!m_tempAcendencia.TryGetValue(data, out var value))
			{
				value = m_poolDeHeraquia.GetItem();
				m_tempAcendencia.Add(data, value);
			}
			HashSetList<string> item = m_poolDeSubPrendas.GetItem();
			try
			{
				for (int i = 0; i < data.interacciones.Count; i++)
				{
					MapaDeRopa.RopaData.Interacciones interacciones = data.interacciones[i];
					item.Add(interacciones.subPrendaIDString);
				}
				for (int j = 0; j < item.Count; j++)
				{
					MapaDeRopa.RopaData ropaData = ropaParaAvatar.ObtenerData(item[j]);
					if (ropaData != null)
					{
						if (!m_tempAcendencia.TryGetValue(ropaData, out var value2))
						{
							value2 = m_poolDeHeraquia.GetItem();
							m_tempAcendencia.Add(ropaData, value2);
						}
						value2.AddRange(value);
						value2.Add(data);
						GenerarAcendencia(ropaData, ropaParaAvatar);
					}
				}
			}
			finally
			{
				item.Clear();
			}
		}

		private static void FinalizarDecendencia()
		{
			foreach (KeyValuePair<MapaDeRopa.RopaData, List<MapaDeRopa.RopaData>> tempAcendencium in m_tempAcendencia)
			{
				List<MapaDeRopa.RopaData> value = tempAcendencium.Value;
				value.Clear();
				m_poolDeHeraquia.ReturnItem(value);
			}
			m_tempAcendencia.Clear();
		}
	}
}
