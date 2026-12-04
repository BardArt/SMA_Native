using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt
{
	[Serializable]
	public class ConfigReactorLookAtBase
	{
		[Serializable]
		public class CoolDownTimes
		{
			public float evade = 12.5f;

			public float cambioDeMiradaMod = 1f;
		}

		[Serializable]
		public class Chances
		{
			[Range(0f, 10f)]
			public float lookAtEstimulePosition = 1f;

			[Range(0f, 10f)]
			public float chanceToEvade = 1f;
		}

		public CoolDownTimes coolDownTimes = new CoolDownTimes();

		public Chances chancesMods = new Chances();
	}
}
