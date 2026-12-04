using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Nombres.Body;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoHair1 : DiccionarioDeStrings<DiccionarioDeConjuntoHair1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] forma => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] materiales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloMateriales>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] pubesForma => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosPubesForma>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] pubesMateriales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosPubesMateriales>.nombres;
	}
}
