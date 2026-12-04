using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Apa
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltDeAtributosFisicosSegundarios", menuName = "Objetos/Genetica/Randomizado/Apariencia/Mapas de Alteradores Fisicos Segundarios")]
	public class MapaRamModFem_AltDeAtributosFisicosSegundarios : MapaDeModificacionDeRandomizadoParaAltGenericoConIndex
	{
		protected override IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new List<Randomizado.DataAvanzada>
			{
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Encojedor_CerdasDeCabello, 0, 1f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Interpolador_CabelloTip, 0, 3f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar1, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar2, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar3, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds1, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds1, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds2, 0, 1f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds2, 0, 1f, 2f)
			};
		}
	}
}
