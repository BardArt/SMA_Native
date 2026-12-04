using System.Collections.Generic;
using System.Linq;
using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using UnityEngine;

namespace GPUTools.Skinner.Scripts.Kernels
{
	public class GPUSkinner : KernelBase
	{
		private readonly SkinnedMeshRenderer skin;

		private Transform[] bones;

		private Matrix4x4[] bindposes;

		private int[] usingBonesMeshIndex;

		[GpuData("weights")]
		public GpuBuffer<Weight> WeightsBuffer { get; set; }

		[GpuData("bones")]
		public GpuBuffer<Matrix4x4> BonesBuffer { get; set; }

		[GpuData("transforms")]
		public GpuBuffer<Matrix4x4> TransformMatricesBuffer { get; set; }

		public GPUSkinner(SkinnedMeshRenderer skin)
			: base("Compute/Skinner", "CSComputeMatrices")
		{
			this.skin = skin;
			Mesh sharedMesh = skin.sharedMesh;
			bones = skin.bones;
			bindposes = sharedMesh.bindposes;
			HashSet<int> hashSet = new HashSet<int>();
			TransformMatricesBuffer = new GpuBuffer<Matrix4x4>(sharedMesh.vertexCount, 64);
			BonesBuffer = new GpuBuffer<Matrix4x4>(new Matrix4x4[skin.bones.Length], 64);
			WeightsBuffer = new GpuBuffer<Weight>(GetWeightsArray(sharedMesh, hashSet), 32);
			usingBonesMeshIndex = hashSet.ToArray();
		}

		public override void Dispatch()
		{
			CalculateBones();
			base.Dispatch();
		}

		public override void Dispose()
		{
			TransformMatricesBuffer.Dispose();
			BonesBuffer.Dispose();
			WeightsBuffer.Dispose();
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)skin.sharedMesh.vertexCount / 1024f);
		}

		private void CalculateBones()
		{
			for (int i = 0; i < usingBonesMeshIndex.Length; i++)
			{
				int num = usingBonesMeshIndex[i];
				BonesBuffer.Data[num] = bones[num].localToWorldMatrix * bindposes[num];
			}
			BonesBuffer.PushData();
		}

		private Weight[] GetWeightsArray(Mesh mesh, HashSet<int> bonesIndexUsados)
		{
			Weight[] array = new Weight[mesh.boneWeights.Length];
			BoneWeight[] boneWeights = mesh.boneWeights;
			for (int i = 0; i < boneWeights.Length; i++)
			{
				BoneWeight boneWeight = boneWeights[i];
				Weight weight = new Weight
				{
					bi0 = boneWeight.boneIndex0,
					bi1 = boneWeight.boneIndex1,
					bi2 = boneWeight.boneIndex2,
					bi3 = boneWeight.boneIndex3,
					w0 = boneWeight.weight0,
					w1 = boneWeight.weight1,
					w2 = boneWeight.weight2,
					w3 = boneWeight.weight3
				};
				if (boneWeight.weight0 > 0f)
				{
					bonesIndexUsados.Add(boneWeight.boneIndex0);
				}
				if (boneWeight.weight1 > 0f)
				{
					bonesIndexUsados.Add(boneWeight.boneIndex1);
				}
				if (boneWeight.weight2 > 0f)
				{
					bonesIndexUsados.Add(boneWeight.boneIndex2);
				}
				if (boneWeight.weight3 > 0f)
				{
					bonesIndexUsados.Add(boneWeight.boneIndex3);
				}
				array[i] = weight;
			}
			return array;
		}
	}
}
