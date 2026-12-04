using System;
using Unity.Collections;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public struct FaceVertex
	{
		public int3 indicesIn_Mesh_VG_Fantasma;

		[Obsolete("indicesIn_Mesh_VG_Fantasma", true)]
		public int3 indexes_Mesh_VertexGroup_ExisteEnUserVertexGroups;

		[Obsolete("las posiciones tienen q guardarse en un native container", true)]
		public float3 position;

		public float3 Position(ref NativeArray<float3> vertexGroupVertices, ref NativeArray<float3> fantasmaVertices)
		{
			int index;
			NativeArray<float3> nativeArray;
			if (indicesIn_Mesh_VG_Fantasma.y >= 0)
			{
				index = indicesIn_Mesh_VG_Fantasma.y;
				nativeArray = vertexGroupVertices;
			}
			else
			{
				index = indicesIn_Mesh_VG_Fantasma.z;
				nativeArray = fantasmaVertices;
			}
			return nativeArray[index];
		}
	}
}
