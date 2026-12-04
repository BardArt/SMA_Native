using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinNormalsOfVertexVar2_Vertex3 : IJob
	{
		[ReadOnly]
		public NativeArray<Face> faces;

		[ReadOnly]
		public NativeArray<float3> faceNormals;

		public NativeArray<float3> vectexNormals3;

		public void Execute()
		{
			for (int i = 0; i < faces.Length; i++)
			{
				int y = faces[i].v3.indicesIn_Mesh_VG_Fantasma.y;
				if (y >= 0)
				{
					float3 @float = faceNormals[i];
					float3 value = vectexNormals3[y];
					value += @float;
					vectexNormals3[y] = value;
				}
			}
		}
	}
}
