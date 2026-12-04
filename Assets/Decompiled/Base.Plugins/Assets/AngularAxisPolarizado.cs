using System;

namespace Assets
{
	[Flags]
	public enum AngularAxisPolarizado
	{
		None = 0,
		xPositive = 1,
		yPositive = 2,
		zPositive = 4,
		xNegative = 8,
		yNegative = 0x10,
		zNegative = 0x20
	}
}
