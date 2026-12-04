using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs
{
	[BurstCompile]
	public struct FindClosestVertexBruteForceJob : IJob
	{
		[ReadOnly]
		public NativeReference<float4x4> meshLocalToWorld;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshVertices;

		[ReadOnly]
		public NativeReference<float3> worldPointPosition;

		[WriteOnly]
		public NativeReference<int> closestVertexIndex;

		[WriteOnly]
		public NativeReference<float> closestDistance;

		public void Execute()
		{
			int value = 0;
			float num = math.distance(worldPointPosition.Value, math.transform(meshLocalToWorld.Value, meshVertices[0]));
			for (int i = 1; i < meshVertices.Length; i++)
			{
				float3 y = math.transform(meshLocalToWorld.Value, meshVertices[i]);
				float num2 = math.distance(worldPointPosition.Value, y);
				if (num2 < num)
				{
					value = i;
					num = num2;
				}
			}
			closestVertexIndex.Value = value;
			closestDistance.Value = num;
		}
	}
}
