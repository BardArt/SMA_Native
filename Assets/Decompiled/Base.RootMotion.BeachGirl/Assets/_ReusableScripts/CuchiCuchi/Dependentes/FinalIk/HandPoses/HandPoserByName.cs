using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.HandPoses
{
	public sealed class HandPoserByName : HandPoser
	{
		public override void AutoMapping()
		{
			base.AutoMapping();
			if (poseChildren.Length > children.Length && !(base.transform.name != poseRoot.name))
			{
				List<Transform> list = new List<Transform>(children.Length);
				Load(base.transform, poseRoot, list);
				poseChildren = list.ToArray();
			}
		}

		private void Load(Transform source, Transform target, List<Transform> result)
		{
			if (source.name != target.name)
			{
				throw new InvalidOperationException();
			}
			result.Add(target);
			for (int i = 0; i < source.childCount; i++)
			{
				Transform child = source.GetChild(i);
				Transform transform = target.Find(child.name);
				if (!(transform == null))
				{
					Load(child, transform, result);
				}
			}
		}
	}
}
