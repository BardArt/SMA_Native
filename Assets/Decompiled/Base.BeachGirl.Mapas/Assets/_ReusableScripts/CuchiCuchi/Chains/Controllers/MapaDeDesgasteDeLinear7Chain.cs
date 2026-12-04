using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chains.Controllers
{
	[CreateAssetMenu(fileName = "MapaDeDesgasteDeLinear7Chain", menuName = "Mapas/Desgaste Maps/Mapa De Desgaste De Linear7 Chain")]
	public class MapaDeDesgasteDeLinear7Chain : ScriptableObject
	{
		[Serializable]
		public class Modificadores
		{
			private List<float> m_mods;

			[Range(0f, 1f)]
			public float _000 = 1f;

			[Range(0f, 1f)]
			public float _001 = 1f;

			[Range(0f, 1f)]
			public float _002 = 1f;

			[Range(0f, 1f)]
			public float _003 = 1f;

			[Range(0f, 1f)]
			public float _004 = 1f;

			[Range(0f, 1f)]
			public float _005 = 1f;

			[Range(0f, 1f)]
			public float _006 = 1f;

			[Range(0f, 1f)]
			public float _Back = 1f;

			public List<float> mods
			{
				get
				{
					if (m_mods == null || m_mods.Count != 8)
					{
						m_mods = new List<float> { _000, _001, _002, _003, _004, _005, _006 };
					}
					return m_mods;
				}
			}
		}

		public Modificadores modificadores = new Modificadores();
	}
}
