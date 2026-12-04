using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoCabello : DiccionarioDeStrings<DiccionarioDeConjuntoCabello>
	{
		[AddToDiccionarioDeStrings]
		public static string[] forma => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] materiales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloMateriales>.nombres;
	}
}
