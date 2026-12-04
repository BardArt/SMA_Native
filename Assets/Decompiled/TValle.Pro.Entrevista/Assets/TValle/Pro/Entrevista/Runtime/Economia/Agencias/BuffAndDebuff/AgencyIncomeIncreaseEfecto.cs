using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyIncomeIncreaseEfecto : AgencyIncomeChangeEfecto<AgencyIncomeIncreaseEfecto>
	{
		protected override float amount => 5f;
	}
}
