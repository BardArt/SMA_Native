using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobLocalVertexSkin8 : IJobParallelFor, IJobLocalVertexSkin
	{
		[ReadOnly]
		public NativeArray<int> localVerticesIndexesDe8W;

		[ReadOnly]
		public NativeArray<int> vertexGroupIndexToVertexMeshIndex;

		[ReadOnly]
		public NativeArray<float3> localVertices;

		[ReadOnly]
		public NativeArray<BoneWeight8> localBoneWeights;

		[ReadOnly]
		public NativeArray<float4x4> localJoinedMatrices;

		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeSlice<int> skinnedVerticesIndexes;

		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeSlice<float3> skinnedVertices;

		NativeArray<int> IJobLocalVertexSkin.localVerticesIndexesDeXW
		{
			set
			{
				localVerticesIndexesDe8W = value;
			}
		}

		NativeArray<int> IJobLocalVertexSkin.vertexGroupIndexToVertexMeshIndex
		{
			set
			{
				vertexGroupIndexToVertexMeshIndex = value;
			}
		}

		NativeArray<float3> IJobLocalVertexSkin.localVertices
		{
			set
			{
				localVertices = value;
			}
		}

		NativeArray<BoneWeight8> IJobLocalVertexSkin.localBoneWeights
		{
			set
			{
				localBoneWeights = value;
			}
		}

		NativeArray<float4x4> IJobLocalVertexSkin.localJoinedMatrices
		{
			set
			{
				localJoinedMatrices = value;
			}
		}

		NativeSlice<int> IJobLocalVertexSkin.skinnedVerticesIndexes
		{
			get
			{
				return skinnedVerticesIndexes;
			}
			set
			{
				skinnedVerticesIndexes = value;
			}
		}

		NativeSlice<float3> IJobLocalVertexSkin.skinnedVertices
		{
			get
			{
				return skinnedVertices;
			}
			set
			{
				skinnedVertices = value;
			}
		}

		public void Execute(int i)
		{
			int index = localVerticesIndexesDe8W[i];
			int value = vertexGroupIndexToVertexMeshIndex[index];
			float3 b = localVertices[index];
			BoneWeight8 boneWeight = localBoneWeights[index];
			float3 value2 = default(float3);
			value2 += boneWeight.boneWeight0.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight0.boneIndex], b);
			value2 += boneWeight.boneWeight1.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight1.boneIndex], b);
			value2 += boneWeight.boneWeight2.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight2.boneIndex], b);
			value2 += boneWeight.boneWeight3.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight3.boneIndex], b);
			value2 += boneWeight.boneWeight4.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight4.boneIndex], b);
			value2 += boneWeight.boneWeight5.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight5.boneIndex], b);
			value2 += boneWeight.boneWeight6.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight6.boneIndex], b);
			value2 += boneWeight.boneWeight7.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight7.boneIndex], b);
			skinnedVerticesIndexes[i] = value;
			skinnedVertices[i] = value2;
		}
	}
}
