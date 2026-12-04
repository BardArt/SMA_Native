using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinNormalsOfFaceVertex123 : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> vectexNormals1;

		[ReadOnly]
		public NativeArray<float3> vectexNormals2;

		[ReadOnly]
		public NativeArray<float3> vectexNormals3;

		[WriteOnly]
		public NativeArray<float3> vectexNormals;

		public void Execute(int i)
		{
			vectexNormals[i] = vectexNormals1[i] + vectexNormals2[i] + vectexNormals3[i];
		}
	}
}
