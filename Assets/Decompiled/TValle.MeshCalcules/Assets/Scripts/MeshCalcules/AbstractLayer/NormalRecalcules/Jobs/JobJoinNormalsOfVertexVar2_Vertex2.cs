using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinNormalsOfVertexVar2_Vertex2 : IJob
	{
		[ReadOnly]
		public NativeArray<Face> faces;

		[ReadOnly]
		public NativeArray<float3> faceNormals;

		public NativeArray<float3> vectexNormals2;

		public void Execute()
		{
			for (int i = 0; i < faces.Length; i++)
			{
				int y = faces[i].v2.indicesIn_Mesh_VG_Fantasma.y;
				if (y >= 0)
				{
					float3 @float = faceNormals[i];
					float3 value = vectexNormals2[y];
					value += @float;
					vectexNormals2[y] = value;
				}
			}
		}
	}
}
