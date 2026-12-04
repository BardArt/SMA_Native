using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class FixedCoolDown
	{
		[Tooltip("CoolDown time in secons")]
		[Range(0f, 3600f)]
		public float m_seconds;

		[ReadOnlyUI]
		[SerializeField]
		private float lastUseTime = float.NegativeInfinity;

		public bool isOn => Time.time - lastUseTime < m_seconds;

		public FixedCoolDown(float coolDownInSeconds)
		{
			m_seconds = coolDownInSeconds;
		}

		public FixedCoolDown(int cadence)
		{
			m_seconds = 1f / (float)cadence;
		}

		public void Apply()
		{
			lastUseTime = Time.time;
		}
	}
}
