using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoBoca : DiccionarioDeStrings<DiccionarioDeConjuntoBoca>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] labios => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] inferior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosInferior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] ranura => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] superior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] materiales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] sonidos => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaSonido>.nombres;
	}
}
