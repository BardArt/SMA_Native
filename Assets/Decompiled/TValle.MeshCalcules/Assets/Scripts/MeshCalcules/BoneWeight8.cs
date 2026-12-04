using System.Collections.Generic;
using Unity.Collections;

namespace Assets.Scripts.MeshCalcules
{
	public struct BoneWeight8
	{
		public BoneWeightOne boneWeight0;

		public BoneWeightOne boneWeight1;

		public BoneWeightOne boneWeight2;

		public BoneWeightOne boneWeight3;

		public BoneWeightOne boneWeight4;

		public BoneWeightOne boneWeight5;

		public BoneWeightOne boneWeight6;

		public BoneWeightOne boneWeight7;

		public int CatidadDeWeights()
		{
			if (boneWeight0.weight <= 0f)
			{
				return 0;
			}
			if (boneWeight1.weight <= 0f)
			{
				return 1;
			}
			if (boneWeight2.weight <= 0f)
			{
				return 2;
			}
			if (boneWeight3.weight <= 0f)
			{
				return 3;
			}
			if (boneWeight4.weight <= 0f)
			{
				return 4;
			}
			if (boneWeight5.weight <= 0f)
			{
				return 5;
			}
			if (boneWeight6.weight <= 0f)
			{
				return 6;
			}
			if (boneWeight7.weight <= 0f)
			{
				return 7;
			}
			return 8;
		}

		public float TotalWeights()
		{
			return boneWeight0.weight + boneWeight1.weight + boneWeight2.weight + boneWeight3.weight + boneWeight4.weight + boneWeight5.weight + boneWeight6.weight + boneWeight7.weight;
		}

		public void GetUsingBones(ICollection<int> result)
		{
			if (boneWeight0.weight > 0f)
			{
				result.Add(boneWeight0.boneIndex);
			}
			if (boneWeight1.weight > 0f)
			{
				result.Add(boneWeight1.boneIndex);
			}
			if (boneWeight2.weight > 0f)
			{
				result.Add(boneWeight2.boneIndex);
			}
			if (boneWeight3.weight > 0f)
			{
				result.Add(boneWeight3.boneIndex);
			}
			if (boneWeight4.weight > 0f)
			{
				result.Add(boneWeight4.boneIndex);
			}
			if (boneWeight5.weight > 0f)
			{
				result.Add(boneWeight5.boneIndex);
			}
			if (boneWeight6.weight > 0f)
			{
				result.Add(boneWeight6.boneIndex);
			}
			if (boneWeight7.weight > 0f)
			{
				result.Add(boneWeight7.boneIndex);
			}
		}

		public bool ContieneBone(int boneIndex, out float weight)
		{
			if (boneWeight0.weight > 0f && boneWeight0.boneIndex == boneIndex)
			{
				weight = boneWeight0.weight;
				return true;
			}
			if (boneWeight1.weight > 0f && boneWeight1.boneIndex == boneIndex)
			{
				weight = boneWeight1.weight;
				return true;
			}
			if (boneWeight2.weight > 0f && boneWeight2.boneIndex == boneIndex)
			{
				weight = boneWeight2.weight;
				return true;
			}
			if (boneWeight3.weight > 0f && boneWeight3.boneIndex == boneIndex)
			{
				weight = boneWeight3.weight;
				return true;
			}
			if (boneWeight4.weight > 0f && boneWeight4.boneIndex == boneIndex)
			{
				weight = boneWeight4.weight;
				return true;
			}
			if (boneWeight5.weight > 0f && boneWeight5.boneIndex == boneIndex)
			{
				weight = boneWeight5.weight;
				return true;
			}
			if (boneWeight6.weight > 0f && boneWeight6.boneIndex == boneIndex)
			{
				weight = boneWeight6.weight;
				return true;
			}
			if (boneWeight7.weight > 0f && boneWeight7.boneIndex == boneIndex)
			{
				weight = boneWeight7.weight;
				return true;
			}
			weight = 0f;
			return false;
		}

		public bool ContieneBone(int boneIndex)
		{
			float weight;
			return ContieneBone(boneIndex, out weight);
		}

		public bool ContieneBoneAny(IReadOnlyList<int> boneIndexes)
		{
			for (int i = 0; i < boneIndexes.Count; i++)
			{
				if (ContieneBone(boneIndexes[i]))
				{
					return true;
				}
			}
			return false;
		}

		public bool ContieneBoneAny(NativeArray<int> boneIndexes)
		{
			for (int i = 0; i < boneIndexes.Length; i++)
			{
				if (ContieneBone(boneIndexes[i]))
				{
					return true;
				}
			}
			return false;
		}
	}
}
