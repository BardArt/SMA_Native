using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeOffsetWeight : IJobParallelFor
	{
		[ReadOnly]
		public float globalOffSetWeight;

		[ReadOnly]
		public NativeArray<float> capacidadDeOverrideNormalsOffsetsDeLocales;

		[WriteOnly]
		public NativeArray<float> offsetWeights;

		public void Execute(int i)
		{
			offsetWeights[i] = math.lerp(1f, globalOffSetWeight, capacidadDeOverrideNormalsOffsetsDeLocales[i]);
		}
	}
}
