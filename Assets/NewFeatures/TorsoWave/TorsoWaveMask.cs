using Assets.NewFeatures.GluteWave;
using UnityEngine;

namespace Assets.NewFeatures.TorsoWave
{
	public static class TorsoWaveMask
	{
		public static int Region(string name)
		{
			string text = (name ?? string.Empty).ToLowerInvariant();
			if (text.StartsWith("def_pecho"))
			{
				if (text.Contains(".l"))
				{
					return 1;
				}
				if (text.Contains(".r"))
				{
					return 2;
				}
				return 0;
			}
			if (text == "def_spine01" || text == "def_spine02" || text == "def_cc_base_pelvis" || text == "cc_base_spine01" || text == "cc_base_spine02" || text == "cc_base_pelvis")
			{
				return 3;
			}
			return 0;
		}

		public static Vector3 Influences(BoneWeight w, int[] regions)
		{
			Vector3 result = Vector3.zero;
			Add(ref result, regions[w.boneIndex0], w.weight0);
			Add(ref result, regions[w.boneIndex1], w.weight1);
			Add(ref result, regions[w.boneIndex2], w.weight2);
			Add(ref result, regions[w.boneIndex3], w.weight3);
			return result;
		}

		public static void Add(ref Vector3 result, int region, float weight)
		{
			int num = region - 1;
			if ((uint)num <= 2u)
			{
				result[num] += weight;
			}
		}

		public static Vector3 Belly(Vector3 point, float chestHeight, float chestY, float torso, float breast)
		{
			if (chestHeight < 0.05f)
			{
				return Vector3.zero;
			}
			float num = point.z / chestHeight;
			float value = (point.y - Mathf.Clamp01(num) * chestY) / chestHeight;
			float num2 = Smooth(0.08f, 0.25f, num);
			float num3 = 1f - Smooth(0.8f, 1f, num);
			float num4 = 1f - Smooth(0.35f, 0.62f, Mathf.Abs(point.x) / chestHeight);
			float num5 = Smooth(0.03f, 0.18f, value);
			float tissueWeight = num2 * num3 * num4 * num5 * Mathf.Clamp01(torso) * (1f - Mathf.Clamp01(breast));
			float topToBottom = 1f - Mathf.Clamp01((num - 0.08f) / 0.92f);
			return GluteWaveSolver.Weights(topToBottom, tissueWeight);
		}

		public static float Smooth(float low, float high, float value)
		{
			return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(low, high, value));
		}
	}
}
