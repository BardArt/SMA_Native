using System;
using Assets.TValle.MeshCalcules.Runtime.V2;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMesh : IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		bool isVisible { get; }

		int maxBoneWeightsPorVertex { get; }

		ISkeletonGeneral skeleton { get; }

		IMeshSkeleton meshSkeleton { get; }

		[Obsolete("usar version 2")]
		IAllShapeKeys allShapeKeys { get; }

		event Action<IWorkingMesh> initiating;
	}
}
