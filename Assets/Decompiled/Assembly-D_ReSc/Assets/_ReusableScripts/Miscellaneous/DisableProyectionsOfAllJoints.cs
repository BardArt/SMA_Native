using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class DisableProyectionsOfAllJoints : MonoBehaviour
	{
		public bool fix;

		private void Update()
		{
			if (fix)
			{
				fix = false;
				ConfigurableJoint[] array = Object.FindObjectsOfType<ConfigurableJoint>();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].projectionMode = JointProjectionMode.None;
				}
			}
		}
	}
}
