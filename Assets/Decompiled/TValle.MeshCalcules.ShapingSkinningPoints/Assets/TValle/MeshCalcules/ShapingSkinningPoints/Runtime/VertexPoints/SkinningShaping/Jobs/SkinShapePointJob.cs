using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct SkinShapePointJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeReference<float4x4> meshLocalToWorldMatrix;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, ShapeVertexData> pointsShapeInfos;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, BoneWeight1> pointsBonesInfos;

		[ReadOnly]
		public NativeArray<int> pointsVertexIndexes;

		[ReadOnly]
		public NativeArray<PointData> pointsDeltas;

		[ReadOnly]
		public NativeArray<float> shapesWeights;

		[ReadOnly]
		public NativeArray<float4x4> deformMatrices;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshVertices;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshNormals;

		[ReadOnly]
		public NativeArray<float4>.ReadOnly meshTangents;

		[WriteOnly]
		public NativeArray<float3> pointsWorldPosition;

		[WriteOnly]
		public NativeArray<quaternion> pointsWorldRotation;

		[WriteOnly]
		public NativeArray<float3> pointsWorldScale;

		public void Execute(int pointIndex)
		{
			int index = pointsVertexIndexes[pointIndex];
			float3 b = meshVertices[index];
			float3 x = meshNormals[index];
			float3 xyz = meshTangents[index].xyz;
			if (pointsShapeInfos.TryGetFirstValue(pointIndex, out var item, out var it))
			{
				do
				{
					float num = shapesWeights[item.shapeIndex];
					b += item.deltaVertice * num;
					x += item.deltaNormal * num;
					xyz += item.deltaTangent * num;
				}
				while (pointsShapeInfos.TryGetNextValue(out item, ref it));
			}
			PointData pointData = pointsDeltas[pointIndex];
			b += pointData.postion;
			quaternion a = quaternion.LookRotationSafe(math.normalizesafe(x), math.normalizesafe(xyz));
			a = math.mul(a, pointData.rotation);
			float4x4 float4x = meshLocalToWorldMatrix.Value;
			if (pointsBonesInfos.TryGetFirstValue(pointIndex, out var item2, out var it2))
			{
				float4x = default(float4x4);
				do
				{
					float4x += deformMatrices[item2.boneIndex] * item2.weight;
				}
				while (pointsBonesInfos.TryGetNextValue(out item2, ref it2));
			}
			b = math.transform(float4x, b);
			a = math.mul(float4x.Rotacion(), a);
			pointsWorldPosition[pointIndex] = b;
			pointsWorldRotation[pointIndex] = a;
			pointsWorldScale[pointIndex] = float4x.Scale();
		}
	}
}
