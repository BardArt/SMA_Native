using Assets.TValle.MeshCalcules.Runtime.V2;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public interface IUnmaganedWorkingMesh : IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		void SetWorkingMesh(Mesh unmaganedWorkingMesh);
	}
}
