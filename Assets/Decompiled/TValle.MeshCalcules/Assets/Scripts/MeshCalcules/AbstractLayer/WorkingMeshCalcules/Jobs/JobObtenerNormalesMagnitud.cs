using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobObtenerNormalesMagnitud : IJobParallelFor
	{
		[ReadOnly]
		public float magnitudesModGlobal;

		[ReadOnly]
		public NativeArray<float3> direcciones;

		[WriteOnly]
		public NativeArray<float> magnitudes;

		public void Execute(int i)
		{
			magnitudes[i] = math.length(direcciones[i]) * magnitudesModGlobal;
		}
	}
}
