using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinMatricesCalculeCurrentVar2 : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int> toUseBonesDeVertexGroup;

		[ReadOnly]
		public float4x4 parentBindPosesInversed;

		[ReadOnly]
		public NativeArray<float4x4> currentLocalPoses;

		[ReadOnly]
		public NativeArray<bool> localBindPosesParentsUses;

		[ReadOnly]
		public NativeArray<float4x4> localBindPoses;

		[ReadOnly]
		public NativeArray<float4x4> localBindPosesOfParents;

		[WriteOnly]
		public NativeArray<int> currentUsingMatricesLocalIndexs;

		[WriteOnly]
		public NativeArray<float4x4> currentUsingMatrices;

		public void Execute(int i)
		{
			int num = toUseBonesDeVertexGroup[i];
			bool num2 = localBindPosesParentsUses[i];
			float4x4 float4x = localBindPosesOfParents[num];
			float4x4 float4x2 = localBindPoses[num];
			float4x4 b = (num2 ? float4x : float4x2);
			float4x4 value = math.mul(parentBindPosesInversed, math.mul(currentLocalPoses[i], b));
			currentUsingMatricesLocalIndexs[i] = num;
			currentUsingMatrices[i] = value;
		}
	}
}
