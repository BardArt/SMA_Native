using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Clothing
{
	public class AddClothingPiecesToAvatar : MonoBehaviour
	{
		[SerializeField]
		private Animator m_avatar;

		[SerializeField]
		private SkinnedMeshRenderer[] m_clothingAssets;

		private SkinnedMeshRenderer[] m_clothingInstances;

		private void OnEnable()
		{
			if (m_avatar == null || m_clothingAssets == null || m_clothingAssets.Length == 0)
			{
				return;
			}
			Dictionary<string, Transform> dictionary = m_avatar.GetComponentsInChildren<SkinnedMeshRenderer>().SelectMany((SkinnedMeshRenderer s) => s.bones).Distinct()
				.ToDictionary((Transform b) => b.name);
			m_clothingInstances = (from a in m_clothingAssets
				where a != null
				select Object.Instantiate(a, m_avatar.transform.position, m_avatar.transform.rotation, m_avatar.transform)).ToArray();
			SkinnedMeshRenderer[] clothingInstances = m_clothingInstances;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in clothingInstances)
			{
				if (skinnedMeshRenderer == null)
				{
					continue;
				}
				Transform[] bones = skinnedMeshRenderer.bones;
				for (int num2 = 0; num2 < bones.Length; num2++)
				{
					Transform transform = bones[num2];
					if (!(transform == null) && dictionary.TryGetValue(transform.name, out var value))
					{
						bones[num2] = value;
					}
				}
				skinnedMeshRenderer.bones = bones;
			}
		}

		private void OnDisable()
		{
			if (m_clothingInstances == null || m_clothingInstances.Length == 0)
			{
				return;
			}
			SkinnedMeshRenderer[] clothingInstances = m_clothingInstances;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in clothingInstances)
			{
				if (skinnedMeshRenderer != null)
				{
					Object.Destroy(skinnedMeshRenderer);
				}
			}
			m_clothingInstances = null;
		}
	}
}
