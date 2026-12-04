using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingNormalsMagnitudesWritable : IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		JobHandle OverrideNormalsMagnitudes(ref NativeArray<float> magnitudes, JobHandle dependOn);
	}
}
