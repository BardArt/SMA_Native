using System;

namespace Assets._ReusableScripts
{
	[Flags]
	public enum TransformLocalSyncFlags
	{
		None = 0,
		localPosition = 1,
		localScale = 2,
		localRotation = 4
	}
}
