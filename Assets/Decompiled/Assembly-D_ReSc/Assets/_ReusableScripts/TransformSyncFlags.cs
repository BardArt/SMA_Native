using System;

namespace Assets._ReusableScripts
{
	[Flags]
	public enum TransformSyncFlags
	{
		None = 0,
		position = 1,
		scale = 2,
		rotation = 4
	}
}
