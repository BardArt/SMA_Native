using System;
using Unity.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen
{
	[Serializable]
	public struct SemenSelfPointToSemenSkinData
	{
		public SemenPointToSemenSkinData semenData;

		public float startTime;

		public float duraction;

		public float localDistanceToBreak;

		public Vector3 skeletonLocalScales;

		public Vector3 bone1LocalScales;

		public Vector3 bone2LocalScales;

		public Vector3 StretchedBoneLocalScales;

		public Quaternion stretchedBoneLocalRotation;

		public NativeArray<(ParteDelCuerpoHumano, Side)> partesImpactadas;
	}
}
