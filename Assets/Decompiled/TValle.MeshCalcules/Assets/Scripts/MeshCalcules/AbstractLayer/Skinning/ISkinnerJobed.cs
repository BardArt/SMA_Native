using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning
{
	public interface ISkinnerJobed
	{
		bool initiated { get; }

		JobHandle UpdatePoses(JobHandle dependsOn = default(JobHandle));

		JobHandle Skin(JobHandle dependsOn = default(JobHandle));
	}
}
