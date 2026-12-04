using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobEnqueueNormalInyectionVar4 : IJob
	{
		[ReadOnly]
		public NativeArray<int> algunosIndices;

		[ReadOnly]
		public NativeArray<float3> algunasNormales;

		[WriteOnly]
		public NativeQueue<NormalInyectionMathematics> toUpdateNormals;

		public void Execute()
		{
			for (int i = 0; i < algunosIndices.Length; i++)
			{
				NormalInyectionMathematics value = new NormalInyectionMathematics
				{
					index = algunosIndices[i],
					normal = algunasNormales[i],
					offsetWeight = 1f
				};
				toUpdateNormals.Enqueue(value);
			}
		}
	}
}
