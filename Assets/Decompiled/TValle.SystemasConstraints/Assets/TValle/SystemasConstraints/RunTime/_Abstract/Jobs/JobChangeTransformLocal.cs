using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs
{
	[BurstCompile]
	public struct JobChangeTransformLocal : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly localPosiciones;

		[ReadOnly]
		public NativeArray<quaternion>.ReadOnly localRotaciones;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly localScalas;

		[ReadOnly]
		public NativeArray<bool3>.ReadOnly uses;

		public void Execute(int i, TransformAccess transform)
		{
			bool3 @bool = uses[i];
			if (@bool.x)
			{
				transform.localPosition = localPosiciones[i];
			}
			if (@bool.y)
			{
				transform.localRotation = localRotaciones[i];
			}
			if (@bool.z)
			{
				transform.localScale = localScalas[i];
			}
		}
	}
}
