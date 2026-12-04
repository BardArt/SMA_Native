using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct RangeValue
	{
		[SerializeField]
		private float m_min;

		[SerializeField]
		private float m_max;

		public float min
		{
			get
			{
				if (m_min > m_max)
				{
					return m_max;
				}
				return m_min;
			}
		}

		public float max
		{
			get
			{
				if (m_max < m_min)
				{
					return m_min;
				}
				return m_max;
			}
		}

		public float promedio => (min + max) / 2f;

		public RangeValue(float max)
		{
			m_min = 0f;
			m_max = max;
		}

		public RangeValue(float min, float max)
		{
			m_min = min;
			m_max = max;
		}

		public void Cap(float min = 0f, float max = 100f)
		{
			if (m_min < min)
			{
				m_min = min;
			}
			if (m_max > max)
			{
				m_max = max;
			}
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

		public bool PorDebajo(float value)
		{
			return value < min;
		}

		public bool PorEncima(float value)
		{
			return value > max;
		}

		public bool InRange(float value)
		{
			if (value <= max)
			{
				return value >= min;
			}
			return false;
		}

		public void Increase(float value)
		{
			if (value != 1f)
			{
				m_min *= value;
				m_max *= value;
			}
		}

		public void Expandir(float value)
		{
			if (value != 1f)
			{
				float num = promedio;
				float num2 = max - num;
				m_min = num - num2 * value;
				m_max = num + num2 * value;
			}
		}

		public static RangeValue operator *(float d, RangeValue a)
		{
			float num = a.promedio;
			float num2 = a.max - num;
			return new RangeValue(num - num2 * d, num + num2 * d);
		}

		public static RangeValue operator *(RangeValue a, float d)
		{
			float num = a.promedio;
			float num2 = a.max - num;
			return new RangeValue(num - num2 * d, num + num2 * d);
		}

		public float CalculeMod(float value, RangeValueCaculeModConfig config)
		{
			return CalculeMod(value, config.promedio, config.returnZeroIfOutOfRange, config.minMod, config.maxMod);
		}

		public float CalculeMod(float value, float promeDio = 0.5f, bool returnZeroIfOutOfRange = true, float minMod = 0f, float maxMod = 1f)
		{
			float num = ((promeDio != 0.5f) ? Mathf.Lerp(min, max, promeDio) : promedio);
			float t = minMod;
			if (value < min || value > max)
			{
				if (!returnZeroIfOutOfRange)
				{
					return minMod;
				}
				return 0f;
			}
			if (value == num)
			{
				return maxMod;
			}
			if (value < num)
			{
				t = Mathf.InverseLerp(min, num, value);
			}
			if (value > num)
			{
				t = 1f - Mathf.InverseLerp(num, max, value);
			}
			return Mathf.Lerp(minMod, maxMod, t);
		}
	}
}
