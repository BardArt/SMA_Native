using System;
using System.Collections.Generic;

namespace Assets
{
	public static class FlagsExt
	{
		public static TEnum ToFlags<TEnum>(this IList<int> enumnVals) where TEnum : Enum
		{
			int num = 0;
			for (int i = 0; i < enumnVals.Count; i++)
			{
				num |= enumnVals[i];
			}
			return (TEnum)(object)num;
		}

		public static bool IsAnyFlagSet(this int flags, int otherFalgs)
		{
			return (flags & otherFalgs) != 0;
		}

		public static bool HasFlag(this int flags, int enumValue)
		{
			if (flags < 0)
			{
				return true;
			}
			if (enumValue == 0)
			{
				return false;
			}
			return (flags & enumValue) == enumValue;
		}

		public static bool HasFlag(this long flags, long enumValue)
		{
			if (flags < 0)
			{
				return true;
			}
			if (enumValue == 0L)
			{
				return false;
			}
			return (flags & enumValue) == enumValue;
		}
	}
}
