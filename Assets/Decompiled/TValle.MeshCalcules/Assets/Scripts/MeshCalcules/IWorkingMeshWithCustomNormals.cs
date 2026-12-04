using System;
using Assets.TValle.MeshCalcules.Runtime.V2;

namespace Assets.Scripts.MeshCalcules
{
	[Obsolete]
	public interface IWorkingMeshWithCustomNormals : IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IMeshOriginalWithCustomNormalsDataGetter
	{
	}
}
