using System;

namespace Assets
{
	[Serializable]
	public class ValorFlotanteDoble : BaseFlotanteDobleLayer
	{
		public ClampRange range = new ClampRange
		{
			maxValue = float.MaxValue,
			minValue = float.MinValue
		};

		protected override ClampRange Range => range;

		protected override void LoadBase(float val)
		{
			m_base = val;
		}

		protected override void LoadBase2(float val)
		{
			m_base2 = val;
		}
	}
}
