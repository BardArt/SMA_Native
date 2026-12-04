using System;

namespace Assets
{
	[Serializable]
	public class ValorFlotanteBaseLibre : BaseFlotanteSingleLayer
	{
		public ClampRange range = new ClampRange
		{
			maxValue = float.MaxValue,
			minValue = float.MinValue
		};

		protected override ClampRange Range => range;

		public float baseSetter
		{
			set
			{
				LoadBase(value);
			}
		}

		public ValorFlotanteBaseLibre()
		{
		}

		public ValorFlotanteBaseLibre(float Base)
		{
			InitBase(Base);
		}

		protected override void LoadBase(float val)
		{
			m_base = val;
		}

		public void SetBase(float val)
		{
			baseSetter = val;
		}
	}
}
