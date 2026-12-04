using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformWorld : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly posiciones;

		[ReadOnly]
		public NativeArray<quaternion>.ReadOnly rotaciones;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly targetLocalScalas;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly targetScalerLocalScalas;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly constraintScalerLocalScalas;

		public void Execute(int i, TransformAccess transform)
		{
			transform.position = posiciones[i];
			transform.rotation = rotaciones[i];
			float num = Scale(constraintScalerLocalScalas[i]);
			float num2 = Scale(targetLocalScalas[i]);
			float num3 = Scale(targetScalerLocalScalas[i]) * num2 / num;
			transform.localScale = new Vector3(num3, num3, num3);
		}

		private float Scale(float3 v)
		{
			return (v.x + v.y + v.z) / 3f;
		}
	}
}
