using System;

namespace TValleCustomClases
{
	public static class DoubleExt
	{
		public static double OutPow(this double x, double p)
		{
			if (x <= 0.0)
			{
				return 0.0;
			}
			if (x >= 1.0)
			{
				return 1.0;
			}
			int num = ((p % 2.0 != 0.0) ? 1 : (-1));
			return (double)num * (Math.Pow(x - 1.0, p) + (double)num);
		}

		public static double inPow(this double x, double p)
		{
			if (x <= 0.0)
			{
				return 0.0;
			}
			if (x >= 1.0)
			{
				return 1.0;
			}
			return Math.Pow(x, p);
		}

		public static double inOutPow(this double x, double p)
		{
			if (x <= 0.0)
			{
				return 0.0;
			}
			if (x >= 1.0)
			{
				return 1.0;
			}
			x *= 2.0;
			if (x < 1.0)
			{
				return x.inPow(p) / 2.0;
			}
			int num = ((p % 2.0 != 0.0) ? 1 : (-1));
			return (double)num / 2.0 * (Math.Pow(x - 2.0, p) + (double)(num * 2));
		}
	}
}
