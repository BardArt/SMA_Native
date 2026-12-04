using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobRecalculateFaceNormals : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Face> faces;

		[ReadOnly]
		public NativeArray<float3> vgVertices;

		[ReadOnly]
		public NativeArray<float3> famVertices;

		[WriteOnly]
		public NativeArray<float3> faceNormalResultado;

		public void Execute(int i)
		{
			Face face = faces[i];
			if (face.index_ContieneFantasma.y != 1)
			{
				faceNormalResultado[i] = face.CalcularNormalCrossNoFantasmas(ref vgVertices);
			}
			else
			{
				faceNormalResultado[i] = face.CalcularNormalCross(ref vgVertices, ref famVertices);
			}
		}
	}
}
