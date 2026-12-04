using System;
using UnityEngine;

namespace Assets.SystemasConstraints._Abstract
{
	internal static class ConstraintsEXT
	{
		public static Transform FindDeep(this Transform some, string aName)
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			if (aName == null)
			{
				return null;
			}
			if (some.name == aName)
			{
				return some;
			}
			foreach (Transform item in some)
			{
				Transform transform = item.FindDeep(aName);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}
	}
}
