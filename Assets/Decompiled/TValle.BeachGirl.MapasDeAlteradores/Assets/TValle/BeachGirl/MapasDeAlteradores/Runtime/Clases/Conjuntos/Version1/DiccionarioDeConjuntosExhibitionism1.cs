using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntosExhibitionism1 : DiccionarioDeStrings<DiccionarioDeConjuntosExhibitionism1>
	{
		[AddToDiccionarioDeStrings]
		public static IReadOnlyList<string> general => MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance.exhibitionism.listaDeNombres;
	}
}
