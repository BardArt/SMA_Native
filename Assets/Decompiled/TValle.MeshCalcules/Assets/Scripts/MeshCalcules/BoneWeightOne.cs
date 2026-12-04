using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public struct BoneWeightOne
	{
		public int boneIndex;

		public float weight;

		public static implicit operator BoneWeightOne(BoneWeight1 d)
		{
			return new BoneWeightOne
			{
				boneIndex = d.boneIndex,
				weight = d.weight
			};
		}
	}
}
