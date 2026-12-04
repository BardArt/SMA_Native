using System;

[Serializable]
public struct LerpMinToMaxItem
{
	public float valueToMin;

	public float valueToMax;

	public float min;

	public float max;

	public float outPower;

	public float inPower;

	public static LerpMinToMaxItem @default => new LerpMinToMaxItem
	{
		valueToMax = 1f,
		max = 1f,
		outPower = 1f,
		inPower = 1f
	};

	public float Lerp(float currentValue)
	{
		return MathfExtension.LerpMinToMax(valueToMin, valueToMax, min, max, outPower, inPower, currentValue);
	}
}
