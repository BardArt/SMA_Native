using Assets.TValle.MeshCalcules.Runtime.V2;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingNormalRecalculableMesh : IWorkingMeshWithCurrentData, IWorkingMeshMesh, IMeshComponentInitializable, IWorkingMesh, IMeshData, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter
	{
	}
}
