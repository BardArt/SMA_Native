using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct PercentageRange
	{
		[SerializeField]
		private float m_min;

		[SerializeField]
		private float m_max;

		public float min
		{
			get
			{
				float value = ((!(m_min > m_max)) ? m_min : m_max);
				return Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float max
		{
			get
			{
				float value = ((!(m_max < m_min)) ? m_max : m_min);
				return Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float promedio => (min + max) / 2f;

		public PercentageRange(float max)
		{
			m_min = 0f;
			m_max = Mathf.Clamp(max, 0f, 100f);
		}

		public PercentageRange(float min, float max)
		{
			m_min = Mathf.Clamp(min, 0f, 100f);
			m_max = Mathf.Clamp(max, 0f, 100f);
		}

		public bool PorDebajo(float value)
		{
			return value < min;
		}

		public bool PorEncima(float value)
		{
			return value > max;
		}

		public void Increase(float value)
		{
			m_min *= value;
			m_max *= value;
		}

		public void Expandir(float value)
		{
			float num = promedio;
			float num2 = m_max - num;
			m_min = num - num2 * value;
			m_max = num + num2 * value;
		}

		public void CapMin(float cap)
		{
			if (m_min < cap)
			{
				m_min = cap;
			}
		}

		public void CapMax(float cap)
		{
			if (m_max > cap)
			{
				m_max = cap;
			}
		}

		public static PercentageRange operator *(float d, PercentageRange a)
		{
			PercentageRange result = new PercentageRange(a.m_min, a.m_max);
			result.Expandir(d);
			return result;
		}

		public static PercentageRange operator *(PercentageRange a, float d)
		{
			PercentageRange result = new PercentageRange(a.m_min, a.m_max);
			result.Expandir(d);
			return result;
		}

		public RangeValue UnClamped()
		{
			return new RangeValue(m_min, m_max);
		}

		public bool InRange(float value)
		{
			if (value <= max)
			{
				return value >= min;
			}
			return false;
		}

		public bool InRangeUnClamped(float value)
		{
			if (value <= m_max)
			{
				return value >= m_min;
			}
			return false;
		}
	}
}
