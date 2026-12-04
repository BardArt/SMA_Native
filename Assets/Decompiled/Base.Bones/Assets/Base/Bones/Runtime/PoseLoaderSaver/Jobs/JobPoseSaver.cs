using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Base.Bones.Runtime.PoseLoaderSaver.Jobs
{
	[BurstCompile]
	public struct JobPoseSaver : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> posicionesLocales;

		[WriteOnly]
		public NativeArray<quaternion> rotacionesLocales;

		[WriteOnly]
		public NativeArray<float3> scalasLocales;

		public void Execute(int i, TransformAccess transform)
		{
			posicionesLocales[i] = transform.localPosition;
			rotacionesLocales[i] = transform.localRotation;
			scalasLocales[i] = transform.localScale;
		}
	}
}
