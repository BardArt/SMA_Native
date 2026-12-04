using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoRostro : DiccionarioDeStrings<DiccionarioDeConjuntoRostro>
	{
		[AddToDiccionarioDeStrings]
		public static string[] edad => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCaraEdad>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] cejasForma => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCejasForma>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] cejasGeneral => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCejasGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] cejasMateriales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCejasMateriales>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] cheeks => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] mejillas => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] chin => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] jaw => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral>.nombres;
	}
}
