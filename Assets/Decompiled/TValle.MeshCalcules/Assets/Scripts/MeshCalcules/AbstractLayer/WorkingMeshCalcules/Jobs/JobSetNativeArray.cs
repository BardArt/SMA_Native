using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile]
	public struct JobSetNativeArray<T> : IJobParallelFor where T : struct
	{
		[ReadOnly]
		public T value;

		[WriteOnly]
		public NativeArray<T> target;

		public void Execute(int i)
		{
			target[i] = value;
		}
	}
}
