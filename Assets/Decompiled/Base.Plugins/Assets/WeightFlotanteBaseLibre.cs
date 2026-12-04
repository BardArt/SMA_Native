using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class WeightFlotanteBaseLibre : BaseFlotanteSingleLayer
	{
		public ClampRange range = new ClampRange
		{
			maxValue = 1f,
			minValue = 0f
		};

		protected override ClampRange Range => range;

		public bool clampBaseComoSiFueraAnguloAOne { get; set; }

		public float baseSetter
		{
			set
			{
				LoadBase(value);
			}
		}

		public WeightFlotanteBaseLibre()
		{
		}

		public WeightFlotanteBaseLibre(float Base)
		{
			InitBase(Base);
		}

		protected override void LoadBase(float val)
		{
			if (clampBaseComoSiFueraAnguloAOne)
			{
				m_base = val.ToWeight();
			}
			else
			{
				m_base = Mathf.Clamp01(val);
			}
		}

		protected override float Clamp(float valor)
		{
			range.maxValue = Mathf.Clamp01(range.maxValue);
			range.minValue = Mathf.Clamp01(range.minValue);
			return base.Clamp(valor);
		}

		public void SetBase(float val)
		{
			baseSetter = val;
		}
	}
}
