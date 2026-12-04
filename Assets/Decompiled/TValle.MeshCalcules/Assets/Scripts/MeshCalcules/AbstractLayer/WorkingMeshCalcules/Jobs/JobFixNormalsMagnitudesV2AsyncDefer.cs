using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobFixNormalsMagnitudesV2AsyncDefer : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<int> indicesUnique;

		[ReadOnly]
		public float normalesOffsetsWeightsGlobal;

		[ReadOnly]
		public NativeArray<float> normalsMagnitudesTarget;

		[ReadOnly]
		public NativeArray<float3> normalesOffsets;

		[ReadOnly]
		public NativeArray<float> normalesOffsetsWeights;

		[NativeDisableParallelForRestriction]
		public NativeArray<float3> normalResultado;

		public void Execute(int i)
		{
			int index = indicesUnique[i];
			float3 x = math.normalize(normalResultado[index]);
			float3 @float = normalesOffsets[index];
			float num = normalesOffsetsWeights[index] * normalesOffsetsWeightsGlobal;
			x += @float * num;
			x = math.normalize(x);
			float num2 = normalsMagnitudesTarget[index];
			normalResultado[index] = x * num2;
		}
	}
}
