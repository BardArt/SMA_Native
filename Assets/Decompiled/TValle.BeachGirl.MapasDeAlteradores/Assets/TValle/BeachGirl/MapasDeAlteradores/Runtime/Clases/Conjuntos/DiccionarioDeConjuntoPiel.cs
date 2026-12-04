using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoPiel : DiccionarioDeStrings<DiccionarioDeConjuntoPiel>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral>.nombres;
	}
}
