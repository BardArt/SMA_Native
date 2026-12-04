using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class CoolDown
	{
		[Range(0f, 3600f)]
		[SerializeField]
		private float m_default;

		[SerializeField]
		private float m_lastUseTime = float.NegativeInfinity;

		[SerializeField]
		private Modificable m_current = new Modificable();

		public float @default => m_default;

		public bool isOn => Time.time - m_lastUseTime < current;

		public float left
		{
			get
			{
				float num = m_lastUseTime + current - Time.time;
				if (!(num > 0f))
				{
					return 0f;
				}
				return num;
			}
		}

		public float current => m_current.total;

		public float lastUseTime => m_lastUseTime;

		public float mod => 1f - Mathf.InverseLerp(m_lastUseTime, m_lastUseTime + current, Time.time);

		public CoolDown()
		{
		}

		public CoolDown(float defaultTime)
		{
			m_default = Mathf.Abs(defaultTime);
		}

		public CoolDown(float defaultTime, float randomMod)
		{
			if (randomMod <= 0f || randomMod >= 1f)
			{
				throw new InvalidOperationException();
			}
			randomMod = Mathf.Abs(randomMod);
			m_default = Mathf.Abs(UnityEngine.Random.Range(defaultTime - defaultTime * randomMod, defaultTime + defaultTime * randomMod));
		}

		public void SetDefault(float defaultTime)
		{
			m_default = Mathf.Abs(defaultTime);
		}

		public void SetDefault(float defaultTime, float randomMod)
		{
			randomMod = Mathf.Abs(randomMod);
			m_default = Mathf.Abs(UnityEngine.Random.Range(defaultTime - defaultTime * randomMod, defaultTime + defaultTime * randomMod));
		}

		public bool IsOn(float mod = 1f)
		{
			return Time.time - m_lastUseTime < current * mod;
		}

		public void ApplyRandomMod(float maxMod = 1f)
		{
			m_lastUseTime = Time.time;
			maxMod = Mathf.Clamp01(maxMod);
			m_current.@base = UnityEngine.Random.Range(m_default - m_default * maxMod, m_default + m_default * maxMod);
		}

		public void ApplyNext(float next)
		{
			m_lastUseTime = Time.time;
			m_current.@base = next;
		}

		public void ApplyNextModed(float next, float mod)
		{
			m_lastUseTime = Time.time;
			m_current.@base = next * mod;
		}

		public void ApplyNextRandomMod(float next, float maxMod)
		{
			m_lastUseTime = Time.time;
			m_current.@base = UnityEngine.Random.Range(next - next * maxMod, next + next * maxMod);
		}

		public void ApplyMod(float mod)
		{
			m_lastUseTime = Time.time;
			m_current.@base = m_default * mod;
		}

		public void Apply()
		{
			m_lastUseTime = Time.time;
			m_current.@base = m_default;
		}

		public void OverrideLastTimeUse(float time)
		{
			m_lastUseTime = time;
		}

		public void Reset()
		{
			m_lastUseTime = 0f - current;
		}

		public void Clear()
		{
			m_default = 0f;
			m_lastUseTime = float.NegativeInfinity;
			m_current.@base = 0f;
			m_current.moded = 0f;
			m_current.percentModed = 0f;
		}
	}
}
