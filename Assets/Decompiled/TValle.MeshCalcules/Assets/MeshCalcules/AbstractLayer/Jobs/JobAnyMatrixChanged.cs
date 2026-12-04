using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.MeshCalcules.AbstractLayer.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAnyMatrixChanged : IJob
	{
		[ReadOnly]
		public NativeArray<float4x4> a;

		[ReadOnly]
		public NativeArray<float4x4> b;

		[WriteOnly]
		public NativeArray<bool> anyChanged;

		public void Execute()
		{
			bool value = false;
			int num = math.min(a.Length, b.Length);
			for (int i = 0; i < num; i++)
			{
				float4x4 float4x = a[i];
				float4x4 float4x2 = b[i];
				if (!float4x.NearlyEqual(float4x2))
				{
					value = true;
					break;
				}
			}
			anyChanged[0] = value;
		}
	}
}
