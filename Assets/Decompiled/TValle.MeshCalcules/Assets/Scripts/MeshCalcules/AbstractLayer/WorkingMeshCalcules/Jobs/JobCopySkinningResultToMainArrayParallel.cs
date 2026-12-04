using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCopySkinningResultToMainArrayParallel : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int> indexes;

		[ReadOnly]
		public NativeArray<float3> vertices;

		[NativeDisableContainerSafetyRestriction]
		[WriteOnly]
		public NativeArray<float3> allVertices;

		public void Execute(int i)
		{
			int index = indexes[i];
			float3 @float = vertices[i];
			Vector3 vector = new Vector3(@float.x, @float.y, @float.z);
			allVertices[index] = vector;
		}
	}
}
