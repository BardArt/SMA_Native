using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

namespace Assets.Base.Bones.Runtime.PoseLoaderSaver.Jobs
{
	[BurstCompile]
	public struct JobPoseLoader : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<Unity.Mathematics.float3>.ReadOnly posicionesLocales;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.quaternion>.ReadOnly rotacionesLocales;

		[ReadOnly]
		public NativeArray<Unity.Mathematics.float3>.ReadOnly scalasLocales;

		public void Execute(int i, TransformAccess transform)
		{
			transform.localPosition = posicionesLocales[i];
			transform.localRotation = rotacionesLocales[i];
			transform.localScale = scalasLocales[i];
		}
	}
}
