using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Base.Bones.Runtime.PoseLoaderSaver.Jobs
{
	[BurstCompile]
	public struct JobPoseSaverAndThenLoad : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> saving_posicionesLocales;

		[WriteOnly]
		public NativeArray<quaternion> saving_rotacionesLocales;

		[WriteOnly]
		public NativeArray<float3> saving_scalasLocales;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly loading_posicionesLocales;

		[ReadOnly]
		public NativeArray<quaternion>.ReadOnly loading_rotacionesLocales;

		[ReadOnly]
		public NativeArray<float3>.ReadOnly loading_scalasLocales;

		public void Execute(int i, TransformAccess transform)
		{
			saving_posicionesLocales[i] = transform.localPosition;
			saving_rotacionesLocales[i] = transform.localRotation;
			saving_scalasLocales[i] = transform.localScale;
			transform.localPosition = loading_posicionesLocales[i];
			transform.localRotation = loading_rotacionesLocales[i];
			transform.localScale = loading_scalasLocales[i];
		}
	}
}
