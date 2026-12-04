using System;

namespace Assets
{
	[Serializable]
	public struct PorcentageModificable
	{
		public float @base;

		public float moded;

		public float percentModed;

		public static PorcentageModificable _100 => new PorcentageModificable(100f);

		public static PorcentageModificable _50 => new PorcentageModificable(50f);

		public float totalUnClamped => (@base + moded) * (1f + percentModed / 100f);

		public float total
		{
			get
			{
				float num = (@base + moded) * (1f + percentModed / 100f);
				if (num < 0f)
				{
					return 0f;
				}
				if (num > 100f)
				{
					return 100f;
				}
				return num;
			}
		}

		public float mod => total / 100f;

		public Percentage percent => new Percentage(total);

		public PorcentageModificable(float @base)
		{
			this.@base = @base;
			percentModed = (moded = 0f);
		}

		public void CapMaxValue(float max)
		{
			if (percentModed != 0f)
			{
				throw new NotSupportedException();
			}
			float num = total;
			if (max < 0f)
			{
				max = 0f;
			}
			if (!(max >= num) && !(num <= 0f))
			{
				moded = max / (1f + percentModed / 100f) - @base;
			}
		}
	}
}
