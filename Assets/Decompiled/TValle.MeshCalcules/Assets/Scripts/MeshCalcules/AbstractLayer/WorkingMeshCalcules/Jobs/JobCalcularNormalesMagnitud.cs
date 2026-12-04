using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalcularNormalesMagnitud : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float>.ReadOnly magnitudesOriginales;

		[ReadOnly]
		public NativeArray<float> magnitudesCaculadas;

		[WriteOnly]
		public NativeArray<float> magnitudesResultado;

		public void Execute(int i)
		{
			magnitudesResultado[i] = magnitudesOriginales[i] / magnitudesCaculadas[i];
		}
	}
}
