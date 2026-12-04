using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs
{
	[BurstCompile]
	public struct TransformsSetPosRotScalJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<int>.ReadOnly pointHash;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.float3>.ReadOnly pointsWorldPosition;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.quaternion>.ReadOnly pointsWorldRotation;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.float3>.ReadOnly pointsWorldScale;

		[ReadOnly]
		public NativeHashMap<int, int> indexDeHash;

		public void Execute(int index, TransformAccess transform)
		{
			int key = pointHash[index];
			int index2 = indexDeHash[key];
			transform.position = pointsWorldPosition[index2];
			transform.rotation = pointsWorldRotation[index2];
			transform.localScale = pointsWorldScale[index2];
		}
	}
}
