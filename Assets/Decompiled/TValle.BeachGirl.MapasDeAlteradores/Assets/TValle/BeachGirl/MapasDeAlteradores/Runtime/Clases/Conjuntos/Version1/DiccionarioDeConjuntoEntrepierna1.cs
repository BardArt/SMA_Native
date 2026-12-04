using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoEntrepierna1 : DiccionarioDeStrings<DiccionarioDeConjuntoEntrepierna1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] vagina => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral>.nombres;

		[AddToDiccionarioDeStrings]
		public static string[] gap => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosEntrepiernaGap>.nombres;
	}
}
