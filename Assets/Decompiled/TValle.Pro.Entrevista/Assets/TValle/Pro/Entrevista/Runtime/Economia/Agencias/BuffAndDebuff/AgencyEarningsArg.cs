using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyEarningsArg : ArgumentoDeEfecto<AgencyEarningsArg>
	{
		public float income;

		[Range(1f, 10f)]
		public float bonusMod;

		[Range(0.01f, 1f)]
		public float antiBonusMod;

		public int bonuses;

		public int antiBonuses;
	}
}
