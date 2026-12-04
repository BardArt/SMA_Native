using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts.Jobs
{
	[BurstCompile]
	public struct JobTransformStretchTo : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<quaternion> dampedTracks;

		[ReadOnly]
		public NativeArray<float3> stretcheds;

		public void Execute(int i, TransformAccess transform)
		{
			transform.localScale = stretcheds[i];
			transform.rotation = dampedTracks[i];
		}
	}
}
