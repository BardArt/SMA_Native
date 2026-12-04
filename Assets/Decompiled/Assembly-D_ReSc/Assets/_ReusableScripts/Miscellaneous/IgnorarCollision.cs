using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class IgnorarCollision : MonoBehaviour
	{
		public Collider a;

		public Collider b;

		private void Start()
		{
			Physics.IgnoreCollision(a, b);
		}
	}
}
