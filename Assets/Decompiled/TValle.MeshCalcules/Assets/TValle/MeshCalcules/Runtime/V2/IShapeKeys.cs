using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IShapeKeys : IMeshComponentInitializable
	{
		int shapeOriginalCount { get; }

		void GetWeights(ref NativeArray<float> result);
	}
}
