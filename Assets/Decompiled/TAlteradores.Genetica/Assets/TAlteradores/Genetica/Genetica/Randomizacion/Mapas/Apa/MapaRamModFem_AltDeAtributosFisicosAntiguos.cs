using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TAlteradores.Genetica.Genetica.Randomizacion.Mapas.Apa
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltDeAtributosFisicosAntiguos", menuName = "Objetos/Genetica/Randomizado/Apariencia/Mapas de Alteradores Fisicos Antiguos")]
	public class MapaRamModFem_AltDeAtributosFisicosAntiguos : MapaDeModificacionDeRandomizadoParaAltGenericoConIndex
	{
		protected override IList<Randomizado.DataAvanzada> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new List<Randomizado.DataAvanzada>
			{
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cabeza, 0, 4f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagDesgaste, 0, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusDesgaste, 0, 2f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Round, 0, 6f, 1f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cuello, 0, 4f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Cuello, 0, 4f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Rotador_Vag, 0, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Anus, 0, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Anus, 1, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Rotador_Anus, 0, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Upper_Eyelashes_Length, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lower_Eyelashes_Length, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 2, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 2, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_R, 0, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_L, 0, 1.5f, 1.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Controller_VagAperturaVirtual, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scale_Uterus, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixSize, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_CervixProyeccion, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_UterusThickness, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal000Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal001Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal002Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal003Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal004Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanal005Thickness, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds1, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalVFolds2, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds1, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BirthCanalHFolds2, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Controller_AnusAperturaVirtual, 0, 3f, 3f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Intestines, 0, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar1, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar2, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_IntestinesVar3, 0, 0.5f, 0.5f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 2, 4f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Cejas, 1, 1f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Cejas, 2, 4f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Cejas, 3, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Labios, 1, 1f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Labios, 2, 4f, 1f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Labios, 3, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_L, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_L, 2, 4f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_R, 1, 2f, 2f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Iris_R, 2, 4f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_StyloDeCabello, 1, 1f, 4f),
				new Randomizado.DataAvanzada(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_StyloDeCabello, 2, 4f, 1f)
			};
		}
	}
}
