using System.Collections;
using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshData : IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter
	{
		NativeArray<float>.ReadOnly normalesMagnitudesOriginales { get; }

		bool isShapeKeysBinding { get; }

		IEnumerator BindShapeKeys(IShapeKeys shapeKeys);
	}
}
