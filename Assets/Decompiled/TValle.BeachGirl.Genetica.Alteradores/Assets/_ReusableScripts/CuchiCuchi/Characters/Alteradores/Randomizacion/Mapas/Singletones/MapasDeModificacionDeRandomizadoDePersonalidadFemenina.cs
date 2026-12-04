using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Mapas.Singletones
{
	[CreateAssetMenu(fileName = "MapasDeModificacionDeRandomizadoDePersonalidadFemenina", menuName = "Objetos/Genetica/Randomizado/Singletones/Mapas Mods Personalidad Femenina")]
	public class MapasDeModificacionDeRandomizadoDePersonalidadFemenina : MapaSingleton<MapasDeModificacionDeRandomizadoDePersonalidadFemenina>
	{
		[CoolArrayItem]
		public List<MapaDeModificacionDeRandomizadoBase> mapas = new List<MapaDeModificacionDeRandomizadoBase>();

		protected override void OnJuegoLanzado()
		{
		}
	}
}
