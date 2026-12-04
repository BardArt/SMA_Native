using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshBlendShapesDataGetter
	{
		bool isShapeKeysBinded { get; }

		int shapeCount { get; }

		NativeParallelMultiHashMap<int, ShapeVertexData> allShapeDataPerVertIndex { get; }
	}
}
