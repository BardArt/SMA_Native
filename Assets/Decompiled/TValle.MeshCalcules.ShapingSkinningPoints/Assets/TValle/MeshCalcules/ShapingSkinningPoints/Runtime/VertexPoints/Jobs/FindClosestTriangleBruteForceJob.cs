using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs
{
	[BurstCompile]
	public struct FindClosestTriangleBruteForceJob : IJob
	{
		[ReadOnly]
		public NativeReference<float4x4> meshLocalToWorld;

		[ReadOnly]
		public NativeReference<float3> worldPointPosition;

		[ReadOnly]
		public NativeReference<int> closestVertexIndex;

		[ReadOnly]
		public NativeArray<int>.ReadOnly meshIndices;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshVertices;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, int> trianglesIndexesDeVertexIndex;

		[WriteOnly]
		public NativeReference<int> closestTriangleIndex;

		[WriteOnly]
		public NativeReference<float3> barycentricCoordinate;

		public void Execute()
		{
			NativeHashSet<int> nativeHashSet = new NativeHashSet<int>(2, Allocator.Temp);
			NativeHashSet<int> nativeHashSet2 = new NativeHashSet<int>(2, Allocator.Temp);
			if (trianglesIndexesDeVertexIndex.TryGetFirstValue(closestVertexIndex.Value, out var item, out var it))
			{
				do
				{
					int num = item * 3;
					int item2 = meshIndices[num];
					int item3 = meshIndices[num + 1];
					int item4 = meshIndices[num + 2];
					nativeHashSet2.Add(item2);
					nativeHashSet2.Add(item3);
					nativeHashSet2.Add(item4);
				}
				while (trianglesIndexesDeVertexIndex.TryGetNextValue(out item, ref it));
			}
			NativeArray<int> nativeArray = nativeHashSet2.ToNativeArray(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				if (trianglesIndexesDeVertexIndex.TryGetFirstValue(nativeArray[i], out item, out it))
				{
					do
					{
						int num2 = item * 3;
						int item5 = meshIndices[num2];
						int item6 = meshIndices[num2 + 1];
						int item7 = meshIndices[num2 + 2];
						nativeHashSet2.Add(item5);
						nativeHashSet2.Add(item6);
						nativeHashSet2.Add(item7);
					}
					while (trianglesIndexesDeVertexIndex.TryGetNextValue(out item, ref it));
				}
			}
			NativeArray<int> nativeArray2 = nativeHashSet2.ToNativeArray(Allocator.Temp);
			for (int j = 0; j < nativeArray2.Length; j++)
			{
				if (trianglesIndexesDeVertexIndex.TryGetFirstValue(nativeArray2[j], out item, out it))
				{
					do
					{
						nativeHashSet.Add(item);
					}
					while (trianglesIndexesDeVertexIndex.TryGetNextValue(out item, ref it));
				}
			}
			NativeArray<int> nativeArray3 = nativeHashSet.ToNativeArray(Allocator.Temp);
			int num3 = -1;
			float num4 = float.MaxValue;
			for (int k = 0; k < nativeArray3.Length; k++)
			{
				int num5 = nativeArray3[k];
				int num6 = num5 * 3;
				int index = meshIndices[num6];
				int index2 = meshIndices[num6 + 1];
				int index3 = meshIndices[num6 + 2];
				float3 @float = meshVertices[index];
				float3 float2 = meshVertices[index2];
				float3 float3 = meshVertices[index3];
				float3 planeNormal = MathematicsExt.CalculateSurfaceNormal(@float, float2, float3);
				float3 planePoint = (@float + float2 + float3) / 3f;
				float3 value = MathematicsExt.CalculateBarycentricCoordinate(MathematicsExt.ProjectPointOnPlane(planeNormal, planePoint, worldPointPosition.Value), @float, float2, float3);
				if (value.x >= 0f && value.y >= 0f && value.z >= 0f)
				{
					barycentricCoordinate.Value = value;
					int num7 = (closestTriangleIndex.Value = num5);
					num3 = num7;
					break;
				}
				float num9 = math.abs(value.x) + math.abs(value.y) + math.abs(value.z);
				if (num9 < num4)
				{
					num4 = num9;
					barycentricCoordinate.Value = value;
					int num7 = (closestTriangleIndex.Value = num5);
					num3 = num7;
				}
			}
			if (num3 <= -1)
			{
				Debug.LogError("No se puedo encontrar triangle index");
			}
		}
	}
}
