using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct PercentageInv
	{
		[SerializeField]
		private float m_valueInv;

		private float m_value => 0f - m_valueInv;

		public float value
		{
			get
			{
				if (m_value < 0f)
				{
					return 0f;
				}
				if (m_value > 100f)
				{
					return 100f;
				}
				return m_value;
			}
		}

		public float mod => value / 100f;

		public float total => value;

		public PercentageInv(float value)
		{
			m_valueInv = 0f - value;
		}

		public static implicit operator PercentageInv(float d)
		{
			return new PercentageInv(d);
		}

		public static implicit operator PercentageInv(int d)
		{
			return new PercentageInv(d);
		}
	}
}
