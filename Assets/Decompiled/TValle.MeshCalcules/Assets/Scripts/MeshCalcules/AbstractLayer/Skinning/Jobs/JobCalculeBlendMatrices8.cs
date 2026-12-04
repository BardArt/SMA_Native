using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeBlendMatrices8 : IJobParallelFor, IJobCalculeBlendMatrices
	{
		[ReadOnly]
		public NativeArray<float4x4> boneMatrices;

		[ReadOnly]
		public NativeArray<BoneWeight8>.ReadOnly deformBoneWeights;

		[WriteOnly]
		public NativeArray<float4x4> blendMatricesResult;

		NativeArray<float4x4> IJobCalculeBlendMatrices.boneMatrices
		{
			set
			{
				boneMatrices = value;
			}
		}

		NativeArray<BoneWeight8>.ReadOnly IJobCalculeBlendMatrices.deformBoneWeights
		{
			set
			{
				deformBoneWeights = value;
			}
		}

		NativeArray<float4x4> IJobCalculeBlendMatrices.blendMatricesResult
		{
			get
			{
				return blendMatricesResult;
			}
			set
			{
				blendMatricesResult = value;
			}
		}

		public void Execute(int i)
		{
			BoneWeight8 boneWeight = deformBoneWeights[i];
			blendMatricesResult[i] = boneMatrices[boneWeight.boneWeight0.boneIndex] * boneWeight.boneWeight0.weight + boneMatrices[boneWeight.boneWeight1.boneIndex] * boneWeight.boneWeight1.weight + boneMatrices[boneWeight.boneWeight2.boneIndex] * boneWeight.boneWeight2.weight + boneMatrices[boneWeight.boneWeight3.boneIndex] * boneWeight.boneWeight3.weight + boneMatrices[boneWeight.boneWeight4.boneIndex] * boneWeight.boneWeight4.weight + boneMatrices[boneWeight.boneWeight5.boneIndex] * boneWeight.boneWeight5.weight + boneMatrices[boneWeight.boneWeight6.boneIndex] * boneWeight.boneWeight6.weight + boneMatrices[boneWeight.boneWeight7.boneIndex] * boneWeight.boneWeight7.weight;
		}
	}
}
