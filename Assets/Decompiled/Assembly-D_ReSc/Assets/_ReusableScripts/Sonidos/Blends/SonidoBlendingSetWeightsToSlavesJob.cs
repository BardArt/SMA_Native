using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets._ReusableScripts.Sonidos.Blends
{
	[BurstCompile]
	public struct SonidoBlendingSetWeightsToSlavesJob : IJob
	{
		[ReadOnly]
		public bool soloUnSonido;

		[ReadOnly]
		public float blendWeight;

		[ReadOnly]
		public int slotsCount;

		[WriteOnly]
		public NativeArray<float> weightResult;

		public void Execute()
		{
			SonidoBlendingCalcules.GetIndexYWeight(blendWeight, slotsCount, out var indexA, out var indexB, out var weightA, out var weightB);
			for (int i = 0; i < slotsCount; i++)
			{
				if (!soloUnSonido)
				{
					if (i != indexA && i != indexB)
					{
						weightResult[i] = 0f;
					}
					else if (i == indexA)
					{
						weightResult[i] = weightA;
					}
					else if (i == indexB)
					{
						weightResult[i] = weightB;
					}
				}
				else
				{
					int num = ((weightA >= weightB) ? indexA : indexB);
					int num2 = 1;
					if (i != num)
					{
						weightResult[i] = 0f;
					}
					else
					{
						weightResult[i] = num2;
					}
				}
			}
		}
	}
}
