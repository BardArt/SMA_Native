using System;

namespace Assets
{
	[Flags]
	public enum IKLayerFlag
	{
		None = 0,
		primero = 1,
		segundo = 2,
		tercero = 4,
		cuarto = 8,
		ultimo = 0x10,
		todos = 0xF,
		max = 8
	}
}
