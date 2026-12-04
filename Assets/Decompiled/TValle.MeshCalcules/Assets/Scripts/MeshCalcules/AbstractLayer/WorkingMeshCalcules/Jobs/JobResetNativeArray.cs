using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs
{
	[BurstCompile]
	public struct JobResetNativeArray<T> : IJobParallelFor where T : struct
	{
		[WriteOnly]
		public NativeArray<T> target;

		public void Execute(int i)
		{
			target[i] = default(T);
		}
	}
}
