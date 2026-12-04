using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Apa
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltDeAtributosFisicosPrincipales", menuName = "Objetos/Genetica/Randomizado/Apariencia/Mapas de Alteradores Fisicos Principales")]
	public class MapaRamModFem_AltDeAtributosFisicosPrincipales : MapaDeModificacionDeRandomizadoParaAltGenericoConIndex
	{
		protected override IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new List<Randomizado.DataAvanzada>
			{
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 0, 0.15f, 8f, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 0, 0.15f, 8f, 1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 1, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 2, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_L, 3, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 1, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 2, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Nalga_R, 3, 0.5f, 6f, 6f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Nalga_L, 2, 0.25f, 12f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Nalga_R, 2, 0.25f, 12f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L, 0, 0.35f, 4f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_L, 0, 0.35f, 4f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R, 0, 0.35f, 4f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_R, 0, 0.35f, 4f, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_L, 0, 0.33f, 3.8f, 1.1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Seno_R, 0, 0.33f, 3.8f, 1.1f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scala_Puppet, 0, 0.4f, 4f, 2.2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BODY_fat, 0, 0.5f, 2.3f, 7f, 1f)
			};
		}
	}
}
