using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining
{
	public interface IVertexGroupSkinner
	{
		bool initiated { get; }

		int vertexCount { get; }

		int userBoneCount { get; }

		IReadOnlyList<int> vertexGroupsIndex { get; }

		void ObtenerExportLayout(Dictionary<int, int> meshIndexToSkinnerExportIndex);

		JobHandle UpdatePoses(NativeArray<bool3> usosDeSemiParent, NativeArray<bool3> usosDeUserBones, NativeArray<bool> usosDeUserParents, NativeArray<int3> tiposDeUsosDeSemiParent, NativeArray<int3> tiposDeUsosDeUserBones, ref NativeArray<bool> anyChanged, JobHandle inputDeps);

		JobHandle Skin(ref NativeArray<int> indexesInMeshResult, ref NativeArray<float3> verticesInMeshSpaceResult, JobHandle inputDeps);
	}
}
