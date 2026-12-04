using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules
{
	public static class IWorkingMeshHandleFloat
	{
		public static void ResetArrayJobedCompleted(ref NativeArray<float> target)
		{
			IJobParallelForExtensions.Schedule(new JobResetNativeArray<float>
			{
				target = target
			}, target.Length, target.Length.BatchCountSYNC()).Complete();
		}

		public static void SetArrayJobedCompleted(ref NativeArray<float> target, float value)
		{
			IJobParallelForExtensions.Schedule(new JobSetNativeArray<float>
			{
				target = target,
				value = value
			}, target.Length, target.Length.BatchCountSYNC()).Complete();
		}
	}
}
