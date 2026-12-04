using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobLoadLocalPosesUses : IJob
	{
		[ReadOnly]
		public NativeArray<int> toUseLocalBonesIndexes;

		[ReadOnly]
		public NativeArray<bool> usosDeUserParents;

		[WriteOnly]
		public NativeArray<bool> localBindPosesParentsUses;

		public void Execute()
		{
			for (int i = 0; i < toUseLocalBonesIndexes.Length; i++)
			{
				int index = toUseLocalBonesIndexes[i];
				bool value = usosDeUserParents[i];
				localBindPosesParentsUses[index] = value;
			}
		}
	}
}
