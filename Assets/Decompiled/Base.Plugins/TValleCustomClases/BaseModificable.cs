using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public abstract class BaseModificable
	{
		[ReadOnlyUI]
		[SerializeField]
		protected float m_Total;

		protected abstract float Base { get; set; }

		protected abstract float Moded { get; set; }

		protected abstract float PercentModed { get; set; }

		public float total
		{
			get
			{
				UpdateTotal();
				return m_Total;
			}
		}

		public float @base
		{
			get
			{
				return Base;
			}
			set
			{
				Base = value;
			}
		}

		public float moded
		{
			get
			{
				return Moded;
			}
			set
			{
				Moded = value;
			}
		}

		public float percentModed
		{
			get
			{
				return PercentModed;
			}
			set
			{
				PercentModed = value;
			}
		}

		public abstract float maxValue { get; }

		public abstract float minValue { get; }

		public BaseModificable(float baseAmount)
			: this()
		{
			Base = baseAmount;
		}

		public BaseModificable()
		{
			UpdateTotal();
		}

		public virtual void UpdateTotal()
		{
			m_Total = (Base + Moded) * (1f + PercentModed / 100f);
			if (m_Total > maxValue)
			{
				m_Total = maxValue;
			}
			else if (m_Total < minValue)
			{
				m_Total = minValue;
			}
		}

		private void OnValuesChanged()
		{
			UpdateTotal();
		}
	}
}
