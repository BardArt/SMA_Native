using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	[Flags]
	public enum TouchInformerMethod
	{
		isTouchBy = 1,
		isTouchedByAnyChar = 2,
		isClutchBy = 4,
		isClutchByAnyChar = 8
	}
}
