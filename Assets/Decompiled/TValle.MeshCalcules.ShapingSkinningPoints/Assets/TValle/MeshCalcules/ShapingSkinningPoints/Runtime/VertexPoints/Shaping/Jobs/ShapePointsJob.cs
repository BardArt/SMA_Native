using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ShapePointsJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeReference<float4x4> meshLocalToWorldMatrix;

		[ReadOnly]
		public NativeParallelMultiHashMap<int, ShapeVertexData> pointsShapeInfos;

		[ReadOnly]
		public NativeArray<int> pointsVertexIndexes;

		[ReadOnly]
		public NativeArray<float> shapesWeights;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshVertices;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly meshNormals;

		[ReadOnly]
		public NativeArray<float4>.ReadOnly meshTangents;

		[ReadOnly]
		public NativeArray<PointData> pointsDeltas;

		[WriteOnly]
		public NativeArray<float3> pointsWorldPosition;

		[WriteOnly]
		public NativeArray<quaternion> pointsWorldRotation;

		public void Execute(int pointIndex)
		{
			int index = pointsVertexIndexes[pointIndex];
			float3 @float = meshVertices[index];
			float3 x = meshNormals[index];
			float3 xyz = meshTangents[index].xyz;
			if (pointsShapeInfos.TryGetFirstValue(pointIndex, out var item, out var it))
			{
				do
				{
					float num = shapesWeights[item.shapeIndex];
					@float += item.deltaVertice * num;
					x += item.deltaNormal * num;
					xyz += item.deltaTangent * num;
				}
				while (pointsShapeInfos.TryGetNextValue(out item, ref it));
			}
			PointData pointData = pointsDeltas[pointIndex];
			float3 postion = pointData.postion;
			quaternion rotation = pointData.rotation;
			float3 b = @float + postion;
			quaternion b2 = math.mul(quaternion.LookRotationSafe(math.normalizesafe(x), math.normalizesafe(xyz)), rotation);
			pointsWorldPosition[pointIndex] = math.transform(meshLocalToWorldMatrix.Value, b);
			pointsWorldRotation[pointIndex] = math.mul(MathematicsExt.Rotacion(meshLocalToWorldMatrix), b2);
		}
	}
}
