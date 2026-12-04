using System;

namespace Assets
{
	[Serializable]
	public class ValorFlotante : BaseFlotanteSingleLayer
	{
		public ClampRange range = new ClampRange
		{
			maxValue = float.MaxValue,
			minValue = float.MinValue
		};

		protected override ClampRange Range => range;

		public ValorFlotante()
		{
		}

		public ValorFlotante(float Base)
		{
			InitBase(Base);
		}

		protected override void LoadBase(float val)
		{
			m_base = val;
		}
	}
}
