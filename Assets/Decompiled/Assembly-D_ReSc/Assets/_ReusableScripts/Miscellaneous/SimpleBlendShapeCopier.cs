using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class SimpleBlendShapeCopier : MonoBehaviour
	{
		public SkinnedMeshRenderer source;

		public SkinnedMeshRenderer destination;

		private SkinnedMeshRenderer m_source;

		private SkinnedMeshRenderer m_destination;

		private Dictionary<int, int> m_sourceToDestinationDic = new Dictionary<int, int>();

		private void Start()
		{
			if (source == null || destination == null)
			{
				return;
			}
			m_source = source;
			m_destination = destination;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			GetNamesDic(dictionary, m_source);
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			GetNamesDic(dictionary2, m_destination);
			foreach (KeyValuePair<string, int> item in dictionary2)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					m_sourceToDestinationDic.Add(item.Value, dictionary[item.Key]);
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

		private void LateUpdate()
		{
			if (m_source == null || m_destination == null)
			{
				return;
			}
			foreach (KeyValuePair<int, int> item in m_sourceToDestinationDic)
			{
				float blendShapeWeight = m_source.GetBlendShapeWeight(item.Value);
				m_destination.SetBlendShapeWeight(item.Key, blendShapeWeight);
			}
		}
	}
}
