using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobLoadTransformData : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> currentPosiciones;

		[WriteOnly]
		public NativeArray<quaternion> currentRotaciones;

		[WriteOnly]
		public NativeArray<float4x4> currentLocalToWorldMatrices;

		public void Execute(int i, TransformAccess transform)
		{
			currentPosiciones[i] = transform.position;
			currentRotaciones[i] = transform.rotation;
			currentLocalToWorldMatrices[i] = transform.localToWorldMatrix;
		}
	}
}
