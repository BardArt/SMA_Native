using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyIncomeChangeArg : ArgumentoDeEfecto<AgencyIncomeChangeArg>
	{
		public string agenciaID;
	}
}
