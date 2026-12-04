using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAddNormalesToMainArray : IJob
	{
		[ReadOnly]
		public NativeReference<int> countIndices;

		[ReadOnly]
		public NativeArray<int> indices;

		[ReadOnly]
		public NativeReference<int> countNormales;

		[ReadOnly]
		public NativeArray<float3> normales;

		public NativeArray<float3> normalResultado;

		public void Execute()
		{
			int value = countIndices.Value;
			if (value != countNormales.Value)
			{
				throw new ArgumentException("Cantidad de indices y normales NO es la misma.");
			}
			for (int i = 0; i < value; i++)
			{
				int index = indices[i];
				float3 @float = normales[i];
				float3 float2 = normalResultado[index];
				normalResultado[index] = float2 + @float;
			}
		}
	}
}
