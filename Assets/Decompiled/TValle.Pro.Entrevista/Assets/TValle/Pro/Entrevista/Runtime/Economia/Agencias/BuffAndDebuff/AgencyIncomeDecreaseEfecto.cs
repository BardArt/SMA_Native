using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyIncomeDecreaseEfecto : AgencyIncomeChangeEfecto<AgencyIncomeDecreaseEfecto>
	{
		protected override float amount => -5f;
	}
}
