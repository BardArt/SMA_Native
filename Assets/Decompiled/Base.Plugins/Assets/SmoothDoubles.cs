using System;

namespace Assets
{
	public class SmoothDoubles : SmoothItems<double>
	{
		private double m_minAbsValue;

		public double minAbsValue
		{
			get
			{
				return m_minAbsValue;
			}
			set
			{
				m_minAbsValue = Math.Abs(value);
			}
		}

		public override double suavizado
		{
			get
			{
				if (!base.contieneAlgo)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				double num = suma;
				double num2 = 0.0;
				num2 = num / (double)base.length;
				if (num2 != 0.0 && m_minAbsValue != 0.0)
				{
					int num3 = ((!(num2 < 0.0)) ? 1 : (-1));
					if (Math.Abs(num2) < m_minAbsValue)
					{
						num2 = m_minAbsValue * (double)num3;
					}
				}
				return num2;
			}
		}

		public override double suma
		{
			get
			{
				double num = 0.0;
				int num2 = base.length;
				for (int i = 0; i < num2; i++)
				{
					num += m_dirs[i];
				}
				return num;
			}
		}

		public SmoothDoubles(int capacity)
			: base(capacity)
		{
		}

		public SmoothDoubles(int capacity, double minAbsoluteValue)
			: base(capacity)
		{
			minAbsValue = minAbsoluteValue;
		}

		public override double Suavizado(int maxCantidad)
		{
			throw new NotImplementedException();
		}
	}
}
