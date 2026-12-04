using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.MeshScripts.Clases
{
	public static class MontadorDeSkinnedMeshRendererUtil
	{
		public static void Montar(Animator target, SkinnedMeshRenderer skinnedMeshRenderer)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			if (skinnedMeshRenderer == null)
			{
				throw new ArgumentNullException("skinnedMeshRenderer", "skinnedMeshRenderer null reference.");
			}
			skinnedMeshRenderer.transform.parent = target.transform;
			skinnedMeshRenderer.transform.localPosition = Vector3.zero;
			skinnedMeshRenderer.transform.localRotation = Quaternion.identity;
			skinnedMeshRenderer.transform.localScale = Vector3.one;
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
			foreach (SkinnedMeshRenderer item in (from s in target.GetComponentsInChildren<SkinnedMeshRenderer>()
				where s.transform.parent == target.transform
				select s).ToList())
			{
				Transform[] bones = item.bones;
				foreach (Transform transform in bones)
				{
					if (!dictionary.ContainsKey(transform.name))
					{
						dictionary.Add(transform.name, transform);
					}
				}
			}
			Transform[] bones2 = skinnedMeshRenderer.bones;
			for (int num2 = 0; num2 < bones2.Length; num2++)
			{
				Transform transform2 = bones2[num2];
				bones2[num2] = dictionary[transform2.name];
			}
			skinnedMeshRenderer.bones = bones2;
			if (skinnedMeshRenderer.rootBone == null || string.IsNullOrEmpty(skinnedMeshRenderer.rootBone.name))
			{
				skinnedMeshRenderer.rootBone = target.GetBoneTransform(HumanBodyBones.Hips);
			}
			else
			{
				skinnedMeshRenderer.rootBone = dictionary[skinnedMeshRenderer.rootBone.name];
			}
		}
	}
}
