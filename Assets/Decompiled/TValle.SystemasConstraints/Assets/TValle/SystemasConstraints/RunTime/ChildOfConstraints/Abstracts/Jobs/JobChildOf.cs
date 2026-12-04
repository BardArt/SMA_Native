using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobChildOf : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly targetsLocalToWorld;

		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly parentsLocalToWorld;

		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly initialLocalToLocalTargetMatrices;

		[ReadOnly]
		public NativeArray<float4x4>.ReadOnly initialLocalToLocalParentMatrices;

		[ReadOnly]
		public NativeArray<float4>.ReadOnly weights;

		[WriteOnly]
		public NativeArray<float3> posiciones;

		[WriteOnly]
		public NativeArray<quaternion> rotaciones;

		[WriteOnly]
		public NativeArray<float3> scalas;

		public void Execute(int i)
		{
			float4x4 float4x = initialLocalToLocalParentMatrices[i];
			float4x4 b = initialLocalToLocalTargetMatrices[i];
			float4x4 float4x2 = parentsLocalToWorld[i];
			float4x4 a = targetsLocalToWorld[i];
			float4x4 float4x3 = math.mul(float4x2, float4x);
			float4x4 b2 = math.mul(b: math.mul(a, b), a: math.inverse(float4x3));
			float4x4 matrix = math.mul(b: math.mul(float4x3, b2), a: math.inverse(float4x2));
			float4 @float = weights[i];
			posiciones[i] = math.lerp(float4x.Posicion(), matrix.Posicion(), @float.w * @float.x);
			rotaciones[i] = math.nlerp(float4x.Rotacion(), matrix.Rotacion(), @float.w * @float.y);
			scalas[i] = math.lerp(float4x.Scale(), matrix.Scale(), @float.w * @float.z);
		}
	}
}
