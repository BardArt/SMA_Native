using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	public abstract class AgenciasArg<T> : ArgumentoDeEfecto<T> where T : AgenciasArg<T>
	{
		public List<string> agenciasID;
	}
}
