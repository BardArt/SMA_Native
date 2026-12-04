using System;

namespace Assets
{
	public class SmoothFloats : SmoothItems<float>
	{
		private float m_minAbsValue;

		public float minAbsValue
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

		public override float suavizado
		{
			get
			{
				if (!base.contieneAlgo)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				float num = suma;
				float num2 = 0f;
				num2 = num / (float)base.length;
				if (num2 != 0f && m_minAbsValue != 0f)
				{
					int num3 = ((!(num2 < 0f)) ? 1 : (-1));
					if (Math.Abs(num2) < m_minAbsValue)
					{
						num2 = m_minAbsValue * (float)num3;
					}
				}
				return num2;
			}
		}

		public override float suma
		{
			get
			{
				float num = 0f;
				int num2 = base.length;
				for (int i = 0; i < num2; i++)
				{
					num += m_dirs[i];
				}
				return num;
			}
		}

		public SmoothFloats(int capacity)
			: base(capacity)
		{
		}

		public SmoothFloats(int capacity, float minAbsoluteValue)
			: base(capacity)
		{
			minAbsValue = minAbsoluteValue;
		}

		public override float Suavizado(int maxCantidad)
		{
			throw new NotImplementedException();
		}
	}
}
