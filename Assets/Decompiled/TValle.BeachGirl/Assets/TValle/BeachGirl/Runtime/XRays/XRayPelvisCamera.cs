using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.XRays
{
	public sealed class XRayPelvisCamera : XRayCamera
	{
		protected override void Following(ref Vector3 targetPosition, ref Quaternion targetRotation, ref Vector3 targetScale, ref float targetScaleValue)
		{
		}

		protected override void Followed(float targetLossyScaleValue)
		{
		}
	}
}
