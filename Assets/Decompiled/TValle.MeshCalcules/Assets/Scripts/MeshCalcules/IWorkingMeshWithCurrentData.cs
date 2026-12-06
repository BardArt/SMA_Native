using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshWithCurrentData : IWorkingMeshMesh, IMeshComponentInitializable
	{
		NativeArray<Unity.Mathematics.float3>.ReadOnly currentVertices { get; }

		NativeArray<Unity.Mathematics.float3>.ReadOnly currentNormals { get; }

		NativeArray<Unity.Mathematics.float4>.ReadOnly currentTangents { get; }

		JobHandle UpdateCurrentVertices(JobHandle dependOn);
		void RegisterCurrentVerticesReader(JobHandle Reader);
	}
}
