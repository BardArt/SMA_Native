using System;
using Unity.Collections;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public struct Face
	{
		public int2 index_ContieneFantasma;

		public FaceVertex v1;

		public FaceVertex v2;

		public FaceVertex v3;

		public float3 CalcularNormalCrossNoFantasmas(ref NativeArray<float3> vertexGroupVertices)
		{
			float3 @float = vertexGroupVertices[v1.indicesIn_Mesh_VG_Fantasma.y];
			float3 float2 = vertexGroupVertices[v2.indicesIn_Mesh_VG_Fantasma.y];
			float3 float3 = vertexGroupVertices[v3.indicesIn_Mesh_VG_Fantasma.y];
			float3 x = float2 - @float;
			float3 y = float3 - @float;
			return math.normalize(math.cross(x, y));
		}

		public float3 CalcularNormalCross(ref NativeArray<float3> vertexGroupVertices, ref NativeArray<float3> fantasmaVertices)
		{
			float3 @float = v1.Position(ref vertexGroupVertices, ref fantasmaVertices);
			float3 float2 = v2.Position(ref vertexGroupVertices, ref fantasmaVertices);
			float3 float3 = v3.Position(ref vertexGroupVertices, ref fantasmaVertices);
			float3 x = float2 - @float;
			float3 y = float3 - @float;
			return math.normalize(math.cross(x, y));
		}

		[Obsolete("", true)]
		public float3 CalcularNormal()
		{
			float3 @float = math.normalize(v2.position - v1.position);
			float3 float2 = math.normalize(v3.position - v1.position);
			return math.normalize(new float3
			{
				x = @float.y * float2.z - @float.z * float2.y,
				y = @float.z * float2.x - @float.x * float2.z,
				z = @float.x * float2.y - @float.y * float2.x
			});
		}

		[Obsolete("", true)]
		public float3 CalcularNormalCross()
		{
			float3 x = v2.position - v1.position;
			float3 y = v3.position - v1.position;
			return math.normalize(math.cross(x, y));
		}

		[Obsolete("", true)]
		public float3 CalcularPosicion()
		{
			return (v1.position + v2.position + v3.position) / 3f;
		}
	}
}
