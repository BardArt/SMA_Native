using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public delegate void UpdatingHandPositionV2(ref Vector3 targetWorldPosition, ref Quaternion targetWorldRotation, Transform handBone, Transform pose, HandCameraControllerV2 sender);
}
