using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Testing.PhyscisAnus
{
	[SelectionBase]
	public class GizmoBone : MonoBehaviour
	{
		private void OnDrawGizmos()
		{
			Vector3 position = base.transform.position;
			bool num = base.name.Contains("DEF");
			bool flag = base.name.Contains("STRETCH");
			if (num)
			{
				DebugExtension.DrawArrow(position, base.transform.forward * 0.001f, Color.cyan);
			}
			else if (flag)
			{
				DebugExtension.DrawArrow(position, base.transform.forward * 0.007f, Color.yellow);
			}
			else
			{
				DebugExtension.DrawArrow(position, base.transform.forward * 0.005f, Color.magenta);
			}
		}
	}
}
