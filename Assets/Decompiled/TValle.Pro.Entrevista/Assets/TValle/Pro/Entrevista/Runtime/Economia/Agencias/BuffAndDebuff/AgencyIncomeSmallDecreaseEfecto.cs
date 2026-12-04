using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyIncomeSmallDecreaseEfecto : AgencyIncomeChangeEfecto<AgencyIncomeSmallDecreaseEfecto>
	{
		protected override float amount => -1f;
	}
}
