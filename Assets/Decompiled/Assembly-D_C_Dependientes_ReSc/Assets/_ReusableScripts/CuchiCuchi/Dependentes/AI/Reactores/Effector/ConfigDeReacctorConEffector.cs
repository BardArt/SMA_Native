using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	[Serializable]
	public class ConfigDeReacctorConEffector
	{
		public bool invertirNormales = true;

		[Tooltip("no es el general , sino q es por tipo")]
		public float effectorsTipoCoolDownTime = 0.55f;

		public float effectorDefaultLocalDistance = 0.045f;

		[Range(0f, 1f)]
		public float effectorDefaultLocalDistanceRandomRangeModV2 = 0.2f;

		public float effectorDefaultDuration = 1.5f;

		[Range(0f, 1f)]
		public float effectorDefaultDurationRandomRangeModV2 = 0.2f;
	}
}
