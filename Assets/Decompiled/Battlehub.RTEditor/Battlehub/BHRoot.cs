using UnityEngine;

namespace Battlehub
{
	internal class BHRoot : BHRoot<BHRoot>
	{
	}
	public class BHRoot<T> : ScriptableObject where T : BHRoot<T>
	{
		public static readonly string[] Assemblies = new string[3] { "Assembly-CSharp", "Battlehub.RTEditor", "Battlehub.RTExtensions" };
	}
}
