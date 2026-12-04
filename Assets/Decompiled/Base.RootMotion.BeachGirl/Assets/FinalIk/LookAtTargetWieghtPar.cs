using System;
using UnityEngine;

namespace Assets.FinalIk
{
	[Serializable]
	public class LookAtTargetWieghtPar
	{
		public float weight;

		[SerializeField]
		private LookAtTarget m_LookAtTarget;

		public LookAtTarget LookAtTarget => m_LookAtTarget;

		public void Clear()
		{
			m_LookAtTarget.Clear();
			weight = 0f;
		}
	}
}
