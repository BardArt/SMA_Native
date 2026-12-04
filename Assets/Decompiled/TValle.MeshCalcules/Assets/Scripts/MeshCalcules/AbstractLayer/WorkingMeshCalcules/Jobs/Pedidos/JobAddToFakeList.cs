using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Pedidos
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAddToFakeList<T> : IJob where T : struct
	{
		[ReadOnly]
		public NativeArray<T> source;

		public NativeReference<int> count;

		[WriteOnly]
		public NativeArray<T> target;

		public void Execute()
		{
			int num = count.Value;
			for (int i = 0; i < source.Length; i++)
			{
				target[num] = source[i];
				num++;
			}
			count.Value = num;
		}
	}
}
