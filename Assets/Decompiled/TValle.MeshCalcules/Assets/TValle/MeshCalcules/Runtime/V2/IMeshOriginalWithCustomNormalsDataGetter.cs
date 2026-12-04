using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshOriginalWithCustomNormalsDataGetter : IMeshOriginalDataGetter, IMeshComponentInitializable
	{
		NativeArray<Unity.Mathematics.float3>.ReadOnly calculedNormalesOriginales { get; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly customNormalesOffsets { get; }
	}
}
