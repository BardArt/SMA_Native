using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoEntrepierna : DiccionarioDeStrings<DiccionarioDeConjuntoEntrepierna>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral>.nombres;
	}
}
