using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoOther1 : DiccionarioDeStrings<DiccionarioDeConjuntoOther1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] condicionesMedicas => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas>.nombres;
	}
}
