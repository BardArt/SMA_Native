using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public interface IPoseSource
	{
		Vector3 rootPosition { get; }

		Quaternion rootRotation { get; }

		Vector3 hipsLocalPosition { get; }

		float feetLocalOffset { get; }

		IReadOnlyDictionary<string, Quaternion> bonesRotations { get; }

		void GenerateBlending();
	}
}
