using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoNalgas1 : DiccionarioDeStrings<DiccionarioDeConjuntoNalgas1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] anus => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral>.nombres;
	}
}
