using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobLocalVertexSkin1 : IJobParallelFor, IJobLocalVertexSkin
	{
		[ReadOnly]
		public NativeArray<int> localVerticesIndexesDe1W;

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
				localVerticesIndexesDe1W = value;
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
			int index = localVerticesIndexesDe1W[i];
			int value = vertexGroupIndexToVertexMeshIndex[index];
			BoneWeight8 boneWeight = localBoneWeights[index];
			float3 value2 = boneWeight.boneWeight0.weight * math.transform(localJoinedMatrices[boneWeight.boneWeight0.boneIndex], localVertices[index]);
			skinnedVerticesIndexes[i] = value;
			skinnedVertices[i] = value2;
		}
	}
}
