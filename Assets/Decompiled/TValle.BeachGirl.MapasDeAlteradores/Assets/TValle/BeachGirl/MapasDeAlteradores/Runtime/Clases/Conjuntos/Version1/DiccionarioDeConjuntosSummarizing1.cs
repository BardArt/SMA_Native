using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntosSummarizing1 : DiccionarioDeStrings<DiccionarioDeConjuntosSummarizing1>
	{
		[AddToDiccionarioDeStrings]
		public static IReadOnlyList<string> general => MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance.summarizing.listaDeNombres;
	}
}
