using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct Percentage
	{
		[SerializeField]
		private float m_value;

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

		public Percentage(float value)
		{
			m_value = value;
		}

		public static implicit operator Percentage(float d)
		{
			return new Percentage(d);
		}

		public static implicit operator Percentage(int d)
		{
			return new Percentage(d);
		}
	}
}
