using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays
{
	public sealed class XRayBocaCamera : XRayCamera
	{
		public Transform bocaEntrada;

		protected override void Following(ref Vector3 targetPosition, ref Quaternion targetRotation, ref Vector3 targetScale, ref float targetScaleValue)
		{
			if (!(bocaEntrada == null))
			{
				targetPosition = bocaEntrada.position;
			}
		}

		protected override void Followed(float targetLossyScaleValue)
		{
		}
	}
}
