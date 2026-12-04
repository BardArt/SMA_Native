using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCopySkinningResultToMainArray : IJob
	{
		[ReadOnly]
		public NativeArray<int> indexes;

		[ReadOnly]
		public NativeArray<float3> vertices;

		[WriteOnly]
		public NativeArray<float3> allVertices;

		public void Execute()
		{
			for (int i = 0; i < indexes.Length; i++)
			{
				int index = indexes[i];
				float3 @float = vertices[i];
				Vector3 vector = new Vector3(@float.x, @float.y, @float.z);
				allVertices[index] = vector;
			}
		}
	}
}
