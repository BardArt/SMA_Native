using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[CreateAssetMenu(fileName = "MapaDeTiposDeBuffStackableMaxCount", menuName = "Objetos/Buff/MapaDeTiposDeBuffStackableMaxCount")]
	public class MapaDeTiposDeBuffStackableMaxCount : MapaSingleton<MapaDeTiposDeBuffStackableMaxCount>
	{
		[Serializable]
		public class MaxCounts
		{
			public List<string> nombres = new List<string>();

			public List<int> data = new List<int>();

			[NonSerialized]
			private Dictionary<string, int> m_dataDeNombre;

			public IReadOnlyDictionary<string, int> dataDeNombre
			{
				get
				{
					if (m_dataDeNombre == null || m_dataDeNombre.Count == 0)
					{
						Init();
					}
					return m_dataDeNombre;
				}
			}

			private void Init()
			{
				m_dataDeNombre = new Dictionary<string, int>(nombres.Count);
				int num = Mathf.Min(nombres.Count, data.Count);
				for (int i = 0; i < num; i++)
				{
					m_dataDeNombre.Add(nombres[i], data[i]);
				}
			}
		}

		[FixedListV2(typeof(ProveedorDeStacksTipoIdsAttribute), "nombres", "data")]
		[SerializeField]
		private MaxCounts m_maxCounts = new MaxCounts();

		protected override void OnJuegoLanzado()
		{
			for (int i = 0; i < m_maxCounts.data.Count; i++)
			{
				if (m_maxCounts.data[i] == 0)
				{
					Debug.LogError("max count de stack tipo: " + m_maxCounts.nombres[i] + " es zero");
				}
			}
		}

		public int GetMaxCountDeTipo(string tipoID)
		{
			if (m_maxCounts.dataDeNombre.TryGetValue(tipoID, out var value))
			{
				return value;
			}
			return -1;
		}
	}
}
