using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshWritable : IWorkingMeshNormalsWritable, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IWorkingMeshUpdate
	{
		JobHandle Override(ref NativeArray<float3> vertices, ref NativeArray<float3> normales, JobHandle dependOn);

		JobHandle OverrideVertices(ref NativeArray<float3> vertices, JobHandle dependOn);

		void OverrideNow(ref NativeArray<float3> vertices);
	}
}
