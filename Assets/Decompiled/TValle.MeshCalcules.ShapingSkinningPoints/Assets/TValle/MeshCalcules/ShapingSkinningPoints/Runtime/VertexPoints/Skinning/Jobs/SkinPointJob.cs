using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct SkinPointJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeReference<float4x4> meshLocalToWorldMatrix;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, BoneWeight1> pointsBonesInfos;

		[ReadOnly]
		public NativeArray<int> pointsVertexIndexes;

		[ReadOnly]
		public NativeArray<float4x4> deformMatrices;

		[ReadOnly]
		public NativeArray<PointData> pointsInitials;

		[WriteOnly]
		public NativeArray<float3> pointsWorldPosition;

		[WriteOnly]
		public NativeArray<quaternion> pointsWorldRotation;

		[WriteOnly]
		public NativeArray<float3> pointsWorldScale;

		public void Execute(int pointIndex)
		{
			float4x4 float4x = meshLocalToWorldMatrix.Value;
			if (pointsBonesInfos.TryGetFirstValue(pointIndex, out var item, out var it))
			{
				float4x = default(float4x4);
				do
				{
					float4x += deformMatrices[item.boneIndex] * item.weight;
				}
				while (pointsBonesInfos.TryGetNextValue(out item, ref it));
			}
			_ = pointsVertexIndexes[pointIndex];
			PointData pointData = pointsInitials[pointIndex];
			float3 postion = pointData.postion;
			postion = math.transform(float4x, postion);
			quaternion value = math.mul(float4x.Rotacion(), pointData.rotation);
			pointsWorldPosition[pointIndex] = postion;
			pointsWorldRotation[pointIndex] = value;
			pointsWorldScale[pointIndex] = float4x.Scale();
		}
	}
}
