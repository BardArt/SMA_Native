using System;
using Unity.Collections;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	[Obsolete]
	public struct BoneWeighted
	{
		[ReadOnly]
		public int boneIndex;

		[ReadOnly]
		public Vector3 weightedLocalPosition;
	}
}
