using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Mapas.Singletones
{
	[CreateAssetMenu(fileName = "MapasDeModificacionDeRandomizadoDeAparienciaFemenina", menuName = "Objetos/Genetica/Randomizado/Singletones/Mapas Mods Apariencia Femenina")]
	public class MapasDeModificacionDeRandomizadoDeAparienciaFemenina : MapaSingleton<MapasDeModificacionDeRandomizadoDeAparienciaFemenina>
	{
		public bool activado = true;

		[CoolArrayItem]
		public List<MapaDeModificacionDeRandomizadoBase> mapas = new List<MapaDeModificacionDeRandomizadoBase>();

		protected override void OnJuegoLanzado()
		{
		}
	}
}
