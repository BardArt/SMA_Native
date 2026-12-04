using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Blends
{
	public static class SonidoBlendingCalcules
	{
		public static void GetIndexYWeight(float blendWeight, int count, out int indexA, out int indexB, out float weightA, out float weightB)
		{
			blendWeight = Mathf.Clamp01(blendWeight);
			if (count <= 0)
			{
				indexB = (indexA = -1);
				weightA = (weightB = 0f);
				return;
			}
			if (count == 1)
			{
				indexB = -1;
				weightB = 0f;
				indexA = 0;
				weightA = 1f;
				return;
			}
			int num = count - 1;
			float num2 = 1f / (float)num;
			int num3 = Mathf.FloorToInt(blendWeight / num2);
			float num4 = blendWeight % num2;
			if (num4 >= 1f && num3 < num)
			{
				num3++;
				num4 = 0f;
			}
			if (num3 >= num)
			{
				indexB = -1;
				weightB = 0f;
				indexA = num;
				weightA = 1f;
			}
			else if (num4 <= 0f)
			{
				indexB = -1;
				weightB = 0f;
				indexA = num3;
				weightA = 1f;
			}
			else
			{
				indexA = num3;
				indexB = num3 + 1;
				weightB = Mathf.Clamp01(num4 / num2);
				weightA = Mathf.Clamp01(1f - weightB);
			}
		}
	}
}
