using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1
{
	public class DiccionarioDeConjuntoLegs1 : DiccionarioDeStrings<DiccionarioDeConjuntoLegs1>
	{
		[AddToDiccionarioDeStrings]
		public static string[] general => DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosLegs>.nombres;
	}
}
