using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars
{
	[Serializable]
	public class BlendShapeTransfer
	{
		[ReadOnlyUI]
		[SerializeField]
		private SkinnedMeshRenderer m_target;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxValue;

		[NonSerialized]
		private Dictionary<string, int> m_sorceNameToSoruceIndex;

		[NonSerialized]
		private Dictionary<int, int> m_sourceIndexToTaretIndex;

		[NonSerialized]
		private Dictionary<int, int> m_taretIndexToSourceIndex;

		[NonSerialized]
		private List<int> m_targetIndexes;

		public SkinnedMeshRenderer target => m_target;

		public BlendShapeTransfer(Dictionary<string, int> sorceNameToIndex, SkinnedMeshRenderer target, float minValue, float maxValue)
		{
			if (target == null)
			{
				throw new InvalidOperationException();
			}
			m_minValue = minValue;
			m_maxValue = maxValue;
			m_target = target;
			m_sorceNameToSoruceIndex = new Dictionary<string, int>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			GetNamesDic(dictionary, target);
			m_taretIndexToSourceIndex = new Dictionary<int, int>();
			m_targetIndexes = new List<int>();
			m_sourceIndexToTaretIndex = new Dictionary<int, int>();
			foreach (KeyValuePair<string, int> item in dictionary)
			{
				if (sorceNameToIndex.ContainsKey(item.Key))
				{
					m_taretIndexToSourceIndex.Add(item.Value, sorceNameToIndex[item.Key]);
					m_targetIndexes.Add(item.Value);
					m_sorceNameToSoruceIndex.Add(item.Key, sorceNameToIndex[item.Key]);
					m_sourceIndexToTaretIndex.Add(sorceNameToIndex[item.Key], item.Value);
				}
			}
		}

		public void TransferShapes(Func<int, float> ValueDeIndex)
		{
			if (ValueDeIndex != null && !(m_target == null))
			{
				Dictionary<int, int> taretIndexToSourceIndex = m_taretIndexToSourceIndex;
				for (int i = 0; i < m_targetIndexes.Count; i++)
				{
					int num = m_targetIndexes[i];
					int arg = taretIndexToSourceIndex[num];
					float value = ValueDeIndex(arg);
					value = Mathf.Clamp(value, m_minValue, m_maxValue);
					m_target.SetBlendShapeWeight(num, value);
				}
			}
		}

		public float CurrentValue(int indexOfSource)
		{
			try
			{
				int index = m_sourceIndexToTaretIndex[indexOfSource];
				return m_target.GetBlendShapeWeight(index);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public bool ContieneShape(string nameOfSource)
		{
			return m_sorceNameToSoruceIndex.ContainsKey(nameOfSource);
		}

		public float CurrentValue(string nameOfSource)
		{
			try
			{
				if (m_sorceNameToSoruceIndex.TryGetValue(nameOfSource, out var value))
				{
					return CurrentValue(value);
				}
				return 0f;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void GetNamesDic(Dictionary<string, int> result, SkinnedMeshRenderer render)
		{
			result.Clear();
			Mesh sharedMesh = render.sharedMesh;
			int blendShapeCount = sharedMesh.blendShapeCount;
			for (int i = 0; i < blendShapeCount; i++)
			{
				string blendShapeName = sharedMesh.GetBlendShapeName(i);
				result.Add(blendShapeName, i);
			}
		}
	}
}
