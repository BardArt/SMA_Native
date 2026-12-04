using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class WeightFlotante : BaseFlotanteSingleLayer
	{
		public ClampRange range = new ClampRange
		{
			maxValue = 1f,
			minValue = 0f
		};

		protected override ClampRange Range => range;

		public WeightFlotante()
		{
		}

		public WeightFlotante(float Base)
		{
			InitBase(Base);
		}

		protected override void LoadBase(float val)
		{
			m_base = Mathf.Clamp01(val);
		}

		protected override float Clamp(float valor)
		{
			range.maxValue = Mathf.Clamp01(range.maxValue);
			range.minValue = Mathf.Clamp01(range.minValue);
			return base.Clamp(valor);
		}
	}
}
