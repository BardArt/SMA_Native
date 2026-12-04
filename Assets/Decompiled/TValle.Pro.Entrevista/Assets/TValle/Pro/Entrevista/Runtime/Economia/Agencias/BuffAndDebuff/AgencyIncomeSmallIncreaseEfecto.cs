using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyIncomeSmallIncreaseEfecto : AgencyIncomeChangeEfecto<AgencyIncomeSmallIncreaseEfecto>
	{
		protected override float amount => 1f;
	}
}
