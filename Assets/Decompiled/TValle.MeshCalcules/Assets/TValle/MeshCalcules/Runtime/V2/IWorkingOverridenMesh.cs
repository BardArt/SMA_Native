using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IWorkingOverridenMesh
	{
		bool flagUpdateNextOverrides { get; set; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly verticesOverrided { get; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly normalesOverrided { get; }

		NativeArray<Unity.Mathematics.float4>.ReadOnly tangentesOverrided { get; }
	}
}
