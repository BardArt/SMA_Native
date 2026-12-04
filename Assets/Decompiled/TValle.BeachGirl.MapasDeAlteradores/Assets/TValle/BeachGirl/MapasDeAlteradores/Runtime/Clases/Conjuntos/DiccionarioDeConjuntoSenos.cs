using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoSenos : DiccionarioDeStrings<DiccionarioDeConjuntoSenos>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral>.nombres;
	}
}
