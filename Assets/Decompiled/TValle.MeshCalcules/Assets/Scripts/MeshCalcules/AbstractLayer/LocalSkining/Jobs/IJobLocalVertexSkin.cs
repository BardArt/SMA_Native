using Unity.Collections;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	public interface IJobLocalVertexSkin
	{
		NativeArray<int> localVerticesIndexesDeXW { set; }

		NativeArray<int> vertexGroupIndexToVertexMeshIndex { set; }

		NativeArray<float3> localVertices { set; }

		NativeArray<BoneWeight8> localBoneWeights { set; }

		NativeArray<float4x4> localJoinedMatrices { set; }

		NativeSlice<int> skinnedVerticesIndexes { get; set; }

		NativeSlice<float3> skinnedVertices { get; set; }
	}
}
