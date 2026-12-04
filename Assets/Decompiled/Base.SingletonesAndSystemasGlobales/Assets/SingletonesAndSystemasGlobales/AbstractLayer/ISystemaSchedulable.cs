using Unity.Jobs;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer
{
	public interface ISystemaSchedulable
	{
		JobHandle Schedule(JobHandle dependsOn = default(JobHandle));

		void Complete();
	}
}
