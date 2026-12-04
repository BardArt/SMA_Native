using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Apa
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltColorsHair", menuName = "Objetos/Genetica/Randomizado/Apariencia/Mapas de Alteradores Fisicos Colores Hair")]
	public class MapaRamModFem_AltColorsHair : MapaDeModificacionDeRandomizadoParaAltGenericoConIndex
	{
		protected override IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			throw new NotSupportedException("Color es liitado en post prosesado");
		}
	}
}
