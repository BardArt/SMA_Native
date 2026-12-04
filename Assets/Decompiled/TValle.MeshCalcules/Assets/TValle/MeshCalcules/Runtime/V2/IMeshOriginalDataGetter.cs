using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshOriginalDataGetter : IMeshComponentInitializable
	{
		int trianglesCount { get; }

		int coloresCount { get; }

		int verticesOriginalesCount { get; }

		int normalesOriginalesCount { get; }

		int tangentsOriginalesCount { get; }

		NativeArray<int>.ReadOnly triangles { get; }

		NativeArray<Unity.Mathematics.float2>.ReadOnly uvs { get; }

		NativeArray<UnityEngine.Color>.ReadOnly colores { get; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly verticesOriginales { get; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly normalesOriginales { get; }

		NativeArray<Unity.Mathematics.float4>.ReadOnly tangentesOriginales { get; }
	}
}
