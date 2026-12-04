using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobDequeueToUpdateNormalsOffsets : IJob
	{
		[ReadOnly]
		public NativeArray<float3>.ReadOnly normalesOriginales;

		public NativeQueue<NormalInyectionMathematics> toUpdateNormalsOffsets;

		[WriteOnly]
		public NativeArray<float3> normalesOffsets;

		public void Execute()
		{
			while (toUpdateNormalsOffsets.Count > 0)
			{
				NormalInyectionMathematics normalInyectionMathematics = toUpdateNormalsOffsets.Dequeue();
				int index = normalInyectionMathematics.index;
				normalesOffsets[index] = math.normalizesafe(normalesOriginales[index]) - math.normalizesafe(normalInyectionMathematics.normal * normalInyectionMathematics.offsetWeight);
			}
		}
	}
}
