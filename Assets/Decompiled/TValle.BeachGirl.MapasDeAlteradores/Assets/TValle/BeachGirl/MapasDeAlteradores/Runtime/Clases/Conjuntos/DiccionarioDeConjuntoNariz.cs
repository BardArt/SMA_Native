using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos
{
	[Obsolete("Es de version 0", true)]
	public class DiccionarioDeConjuntoNariz : DiccionarioDeStrings<DiccionarioDeConjuntoNariz>
	{
		[AddToDiccionarioDeStrings]
		public static string[] narizGeneral => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizfosas => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizInferior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizInferior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizMedio => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizPulpa => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizPunta => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizSuperior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] narizSonidos => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizSonido>.nombres;
	}
}
