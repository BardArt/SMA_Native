using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public interface IPoseTarget
	{
		void LoadPose(Vector3 rootPosition, Quaternion rootRotation, Vector3 hipsLocalPosition, float feetLocalOffset, IReadOnlyDictionary<string, Quaternion> bonesRotations);
	}
}
