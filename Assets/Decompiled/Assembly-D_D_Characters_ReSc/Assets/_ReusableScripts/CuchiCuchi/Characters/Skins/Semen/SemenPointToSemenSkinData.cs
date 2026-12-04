using System;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen
{
	[Serializable]
	public struct SemenPointToSemenSkinData
	{
		public bool existio;

		public Quaternion deltaRotation;

		public Vector3 deltaPosition;

		public SemenPuntoCollisionContraSkin.SkinHitResult.Data hitData;
	}
}
