using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshSemiWritable : IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IWorkingMeshUpdate
	{
		JobHandle OverrideNormalesOffsets(ref NativeArray<int> algunosIndices, ref NativeArray<float3> algunasNormales, JobHandle dependOn);

		JobHandle InyectNormales(ref NativeArray<int> algunosIndices, ref NativeArray<float3> algunasNormales, ref NativeArray<float> algunosOffsetWeight, JobHandle dependOn);

		JobHandle OverrideVerticesJobed(ref NativeArray<int> indexes, ref NativeArray<float3> vertices, JobHandle dependOn);
	}
}
