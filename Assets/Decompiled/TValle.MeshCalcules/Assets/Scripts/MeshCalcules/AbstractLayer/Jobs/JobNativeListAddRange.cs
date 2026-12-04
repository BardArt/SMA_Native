using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Jobs
{
	[BurstCompile]
	public struct JobNativeListAddRange<T> : IJob where T : unmanaged
	{
		[ReadOnly]
		public NativeArray<T> source;

		[WriteOnly]
		public NativeList<T> target;

		public void Execute()
		{
			target.AddRange(source);
		}
	}
}
