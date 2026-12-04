using System;

namespace Assets
{
	[Serializable]
	public struct ValorModificable
	{
		public float @base;

		public float added;

		public float percentModed;

		public float moded
		{
			get
			{
				return 1f + percentModed / 100f;
			}
			set
			{
				percentModed = (value - 1f) * 100f;
			}
		}

		public float total => (@base + added) * (1f + percentModed / 100f);

		public ValorModificable(float @base)
		{
			this.@base = @base;
			added = 0f;
			percentModed = 0f;
		}
	}
}
