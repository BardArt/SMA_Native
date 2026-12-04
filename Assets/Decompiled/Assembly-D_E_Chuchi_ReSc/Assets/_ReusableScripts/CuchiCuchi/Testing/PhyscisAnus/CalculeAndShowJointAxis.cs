using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Testing.PhyscisAnus
{
	[ExecuteInEditMode]
	public class CalculeAndShowJointAxis : MonoBehaviour
	{
		public Transform target;

		public ConfigurableJoint joint;

		public bool calcule;

		public Vector3 resultRight;

		public Vector3 resultUp;

		public Vector3 resultForward;

		private void Update()
		{
			if (calcule && target != null)
			{
				calcule = false;
				Vector3 forward = base.transform.forward;
				Vector3 normalized = (target.position - base.transform.position).normalized;
				Vector3 dir = Vector3.Cross(forward, normalized);
				Debug.DrawRay(base.transform.position, forward, Color.green, 1f, depthTest: false);
				Debug.DrawRay(base.transform.position, normalized, Color.blue, 1f, depthTest: false);
				Debug.DrawRay(base.transform.position, dir, Color.red, 1f, depthTest: false);
				resultForward = base.transform.InverseTransformDirection(normalized);
				resultUp = Vector3.forward;
				resultRight = Vector3.Cross(resultUp, resultForward);
				resultUp = Vector3.Cross(resultForward, resultRight);
				if (joint != null)
				{
					joint.axis = resultRight;
					joint.secondaryAxis = resultUp;
				}
			}
		}
	}
}
