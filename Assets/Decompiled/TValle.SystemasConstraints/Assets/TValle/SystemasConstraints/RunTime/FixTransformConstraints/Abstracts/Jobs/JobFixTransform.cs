using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobFixTransform : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly initialLocalToLocalParentMatrices;

		[WriteOnly]
		public NativeArray<float3> posiciones;

		[WriteOnly]
		public NativeArray<quaternion> rotaciones;

		[WriteOnly]
		public NativeArray<float3> scalas;

		public void Execute(int i)
		{
			float4x4 matrix = initialLocalToLocalParentMatrices[i];
			posiciones[i] = matrix.Posicion();
			rotaciones[i] = matrix.Rotacion();
			scalas[i] = matrix.Scale();
		}
	}
}
