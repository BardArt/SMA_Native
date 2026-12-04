using System;

namespace Assets
{
	[Obsolete("", true)]
	[Flags]
	public enum IKPassFlag
	{
		None = 0,
		primero = 1,
		segundo = 2,
		tercero = 4,
		cuarto = 8,
		quinto = 0x10,
		ultimo = 0x20
	}
}
