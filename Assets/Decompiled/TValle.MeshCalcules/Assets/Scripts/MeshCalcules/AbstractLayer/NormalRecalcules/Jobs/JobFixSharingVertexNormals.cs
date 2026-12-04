using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobFixSharingVertexNormals : IJob
	{
		[ReadOnly]
		public NativeArray<int> sharingVertexCount;

		[ReadOnly]
		public NativeArray<int> sharingVertexIndexes;

		public NativeArray<float3> vertexNormals;

		public void Execute()
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < sharingVertexCount.Length; i++)
			{
				int num3 = sharingVertexCount[i];
				float3 x = default(float3);
				for (int j = 0; j < num3; j++)
				{
					int index = sharingVertexIndexes[num];
					float3 @float = vertexNormals[index];
					x += @float;
					num++;
				}
				x = math.normalize(x);
				for (int k = 0; k < num3; k++)
				{
					int index2 = sharingVertexIndexes[num2];
					vertexNormals[index2] = x;
					num2++;
				}
			}
		}
	}
}
