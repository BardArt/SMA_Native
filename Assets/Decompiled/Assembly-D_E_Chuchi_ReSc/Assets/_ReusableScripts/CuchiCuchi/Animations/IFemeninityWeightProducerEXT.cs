using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Animations
{
	public static class IFemeninityWeightProducerEXT
	{
		private static List<IFemeninityWeightProducer> m_TEMP = new List<IFemeninityWeightProducer>();

		public static float CalculeFemeninityFrom(this ICharacter character)
		{
			try
			{
				character.GetComponentsInChildren(m_TEMP);
				return m_TEMP.CalculeFemeninityFrom();
			}
			finally
			{
				m_TEMP.Clear();
			}
		}

		public static float CalculeFemeninityFrom(this IReadOnlyList<Object> producers)
		{
			if (producers == null || producers.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 1f;
			int num4 = 0;
			for (int i = 0; i < producers.Count; i++)
			{
				if (producers[i] is IFemeninityWeightProducer femeninityWeightProducer)
				{
					num4++;
					num += femeninityWeightProducer.prom;
					num2 += femeninityWeightProducer.adding;
					num3 *= femeninityWeightProducer.modding;
				}
			}
			if (num4 == 0)
			{
				return 0f;
			}
			num /= (float)num4;
			return Mathf.Clamp01((num + num2) * num3);
		}

		public static float CalculeFemeninityFrom(this IReadOnlyList<IFemeninityWeightProducer> producers)
		{
			if (producers == null || producers.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 1f;
			for (int i = 0; i < producers.Count; i++)
			{
				IFemeninityWeightProducer femeninityWeightProducer = producers[i];
				num += femeninityWeightProducer.prom;
				num2 += femeninityWeightProducer.adding;
				num3 *= femeninityWeightProducer.modding;
			}
			num /= (float)producers.Count;
			return Mathf.Clamp01((num + num2) * num3);
		}
	}
}
