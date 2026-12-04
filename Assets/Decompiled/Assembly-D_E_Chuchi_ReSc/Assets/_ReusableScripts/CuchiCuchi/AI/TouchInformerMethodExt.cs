using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class TouchInformerMethodExt
	{
		[Obsolete]
		public static bool HasFlag(this TouchInformerMethod variable, TouchInformerMethod value)
		{
			return ((int)variable).HasFlag((int)value);
		}
	}
}
