using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoEyes1 : DiccionarioDeStrings<DiccionarioDeConjuntoEyes1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] forma => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosForma>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] iris => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosIris>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] parpadosGeneral => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] parpadosInferior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosInferior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] parpadosSuperior => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosSuperior>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] eyelashes => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosEyelashes>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] materiales => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales>.nombres;
	}
}
