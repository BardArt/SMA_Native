using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules
{
	public static class IWorkingMeshHandleFloat3
	{
		public static void ResetArrayJobedCompleted(ref NativeArray<float3> target)
		{
			IJobParallelForExtensions.Schedule(new JobResetNativeArray<float3>
			{
				target = target
			}, target.Length, target.Length.BatchCountSYNC()).Complete();
		}

		public static void SetArrayJobedCompleted(ref NativeArray<float3> target, float3 value)
		{
			IJobParallelForExtensions.Schedule(new JobSetNativeArray<float3>
			{
				target = target,
				value = value
			}, target.Length, target.Length.BatchCountSYNC()).Complete();
		}
	}
}
