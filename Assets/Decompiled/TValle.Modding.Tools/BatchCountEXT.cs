using UnityEngine;

public static class BatchCountEXT
{
	public static int BatchCountONE(this int arrayLength)
	{
		return Mathf.Clamp(arrayLength + 1, 1, int.MaxValue);
	}

	public static int BatchCountAllProcessors(this int arrayLength)
	{
		if (arrayLength == 0)
		{
			return 1;
		}
		int processorCount = SystemInfo.processorCount;
		int num = ((arrayLength > processorCount) ? 1 : 0);
		return Mathf.Clamp(arrayLength / processorCount + num, 1, int.MaxValue);
	}

	public static int BatchCountAllProcessorsButOne(this int arrayLength)
	{
		if (arrayLength == 0)
		{
			return 1;
		}
		int num = SystemInfo.processorCount - 1;
		return Mathf.Clamp(arrayLength / num + 1, 1, int.MaxValue);
	}

	public static int BatchCountLIGHT(this int arrayLength)
	{
		if (arrayLength == 0)
		{
			return 1;
		}
		int num = Mathf.Clamp(SystemInfo.processorCount / 2, 1, int.MaxValue);
		return Mathf.Clamp(arrayLength / num + 1, 1, int.MaxValue);
	}

	public static int BatchCountSUPERLIGHT(this int arrayLength)
	{
		if (arrayLength == 0)
		{
			return 1;
		}
		int num = Mathf.Clamp(SystemInfo.processorCount / 4, 1, int.MaxValue);
		return Mathf.Clamp(arrayLength / num + 1, 1, int.MaxValue);
	}
}
