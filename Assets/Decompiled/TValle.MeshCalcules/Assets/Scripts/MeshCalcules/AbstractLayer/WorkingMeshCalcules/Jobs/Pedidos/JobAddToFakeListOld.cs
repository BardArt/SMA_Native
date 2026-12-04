using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Pedidos
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobAddToFakeListOld<T> : IJob where T : struct
	{
		[ReadOnly]
		public NativeArray<T> source;

		public NativeArray<int> count;

		[WriteOnly]
		public NativeArray<T> target;

		public void Execute()
		{
			int num = count[0];
			for (int i = 0; i < source.Length; i++)
			{
				target[num] = source[i];
				num++;
			}
			count[0] = num;
		}
	}
}
