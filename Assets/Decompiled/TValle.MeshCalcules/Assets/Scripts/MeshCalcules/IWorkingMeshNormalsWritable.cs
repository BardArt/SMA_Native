using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshNormalsWritable : IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		JobHandle OverrideNormals(ref NativeArray<float3> normals, JobHandle dependOn);
	}
}
