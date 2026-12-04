using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAddOffsetWeightsToMainArray : IJob
	{
		[ReadOnly]
		public NativeReference<int> countIndices;

		[ReadOnly]
		public NativeArray<int> indices;

		[ReadOnly]
		public NativeReference<int> countOffsetWeights;

		[ReadOnly]
		public NativeArray<float> offsetWeights;

		public NativeArray<float> offsetWeightsResultado;

		public void Execute()
		{
			int value = countIndices.Value;
			if (value != countOffsetWeights.Value)
			{
				throw new ArgumentException("Cantidad de indices y offset weights NO es la misma.");
			}
			for (int i = 0; i < value; i++)
			{
				int index = indices[i];
				float num = offsetWeights[i];
				float num2 = offsetWeightsResultado[index];
				offsetWeightsResultado[index] = num2 * num;
			}
		}
	}
}
