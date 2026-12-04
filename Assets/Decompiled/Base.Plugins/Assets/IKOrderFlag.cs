using System;

namespace Assets
{
	[Flags]
	public enum IKOrderFlag
	{
		None = 0,
		primero = 1,
		segundo = 2,
		tercero = 4,
		ultimo = 8
	}
}
