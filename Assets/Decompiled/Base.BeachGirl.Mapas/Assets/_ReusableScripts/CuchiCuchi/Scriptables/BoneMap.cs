using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	public class BoneMap : ScriptableObject
	{
		public static string l => ".L";

		public static string r => ".R";

		public static string front => ".F";

		public static string back => ".B";

		public static Transform FindTransform(Transform root, string name)
		{
			Transform transform = root.FindDeepChild(name);
			if (transform == null)
			{
				throw new ArgumentNullException("r", "r null reference.");
			}
			return transform;
		}
	}
}
