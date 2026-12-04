using UnityEngine;

namespace GPUTools.Hair.Scripts.Geometry.Constrains
{
	public class HairJointArea : MonoBehaviour
	{
		[SerializeField]
		public float radius;

		public float Radius => radius;

		private void OnDrawGizmosSelected()
		{
			Color blue = Color.blue;
			blue.a = 0.2f;
			Gizmos.color = blue;
			Gizmos.DrawSphere(base.transform.position, radius);
		}
	}
}
