using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars
{
	public abstract class BlendShapeCopier : CustomUpdatedMonobehaviourBase
	{
		[NonSerialized]
		private SkinnedMeshRenderer m_source;

		[NonSerialized]
		private List<SkinnedMeshRenderer> m_targets;

		[NonSerialized]
		private List<Dictionary<int, int>> m_sourcesToDestinationDic;

		[NonSerialized]
		private List<List<int>> m_sourcesToDestinationIndex;

		protected abstract SkinnedMeshRenderer skinnedMeshRendererSource { get; }

		protected abstract List<SkinnedMeshRenderer> skinnedMeshRendererSourceTargets { get; }

		public void UpdateData()
		{
			m_sourcesToDestinationIndex = new List<List<int>>();
			m_sourcesToDestinationDic = new List<Dictionary<int, int>>();
			m_source = null;
			m_targets = null;
			List<SkinnedMeshRenderer> list = skinnedMeshRendererSourceTargets;
			if (skinnedMeshRendererSource == null || list == null || list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			m_source = skinnedMeshRendererSource;
			m_targets = list;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			GetNamesDic(dictionary, m_source);
			foreach (SkinnedMeshRenderer target in m_targets)
			{
				if (target == null)
				{
					throw new ArgumentNullException("target", "target null reference.");
				}
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				GetNamesDic(dictionary2, target);
				Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
				List<int> list2 = new List<int>();
				foreach (KeyValuePair<string, int> item in dictionary2)
				{
					if (dictionary.ContainsKey(item.Key))
					{
						dictionary3.Add(item.Value, dictionary[item.Key]);
						list2.Add(item.Value);
					}
				}
				m_sourcesToDestinationIndex.Add(list2);
				m_sourcesToDestinationDic.Add(dictionary3);
			}
		}

		public void CopyShapes()
		{
			if (m_source == null || m_targets == null || m_targets.Count == 0)
			{
				return;
			}
			for (int i = 0; i < m_targets.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_targets[i];
				Dictionary<int, int> dictionary = m_sourcesToDestinationDic[i];
				List<int> list = m_sourcesToDestinationIndex[i];
				for (int j = 0; j < list.Count; j++)
				{
					int num = list[j];
					int index = dictionary[num];
					float blendShapeWeight = m_source.GetBlendShapeWeight(index);
					skinnedMeshRenderer.SetBlendShapeWeight(num, blendShapeWeight);
				}
			}
		}

		private static void GetNamesDic(Dictionary<string, int> result, SkinnedMeshRenderer render)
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
