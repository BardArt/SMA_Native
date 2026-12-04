namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	public class BuffEffectoDisminutionReturn
	{
		public static float Mul(float mod, float minMod, float maxMod, float power, int stacks)
		{
			return MathfExtension.DiminishingReturnMul(mod, minMod, maxMod, power, stacks);
		}

		public static float Mul(float mod, float minMod, float maxMod, float power)
		{
			return MathfExtension.DiminishingReturnMul(mod, minMod, maxMod, power);
		}

		public static float Add(float value, float minValue, float maxValue, float power)
		{
			return MathfExtension.DiminishingReturnAdd(value, minValue, maxValue, power);
		}
	}
}
