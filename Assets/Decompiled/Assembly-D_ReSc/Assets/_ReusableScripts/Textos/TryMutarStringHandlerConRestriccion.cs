namespace Assets._ReusableScripts.Textos
{
	public delegate bool TryMutarStringHandlerConRestriccion(string original, bool primeraEsMayuscula, RestriccionDeEdad maskDeRestriccion, Sexo sexRestriction, out string resultado);
}
