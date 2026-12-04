using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobNativeArrayCopyTo<T> : IJob where T : struct
	{
		[ReadOnly]
		public NativeArray<T> source;

		[WriteOnly]
		public NativeArray<T> target;

		public void Execute()
		{
			source.CopyTo(target);
		}
	}
}
