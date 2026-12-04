using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[CreateAssetMenu(fileName = "TipoDeBuffStackable", menuName = "Objetos/Buff/MapaDeTiposDeBuffStackable")]
	public class MapaDeTiposDeBuffStackable : MapaSingletonDeValoresUnicos<MapaDeTiposDeBuffStackable>
	{
		[SerializeField]
		private List<string> m_tipos = new List<string>();

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.AddRange(m_tipos);
			fields.AddRange(m_tipos);
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
