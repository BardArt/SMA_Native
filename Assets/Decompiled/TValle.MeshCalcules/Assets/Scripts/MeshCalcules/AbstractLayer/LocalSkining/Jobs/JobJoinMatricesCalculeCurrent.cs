using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobJoinMatricesCalculeCurrent : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int> toUseBonesDeVertexGroup;

		[ReadOnly]
		public float4x4 parentBindPosesInversed;

		[ReadOnly]
		public float4x4 parentWorldToLocalMatrix;

		[ReadOnly]
		public NativeArray<float4x4> localBonesLocalToWorldMatrix;

		[ReadOnly]
		public NativeArray<float4x4> localBindPoses;

		[WriteOnly]
		public NativeArray<int> currentUsingMatricesLocalIndexs;

		[WriteOnly]
		public NativeArray<float4x4> currentUsingMatrices;

		public void Execute(int i)
		{
			int num = toUseBonesDeVertexGroup[i];
			float4x4 value = math.mul(parentBindPosesInversed, math.mul(math.mul(parentWorldToLocalMatrix, localBonesLocalToWorldMatrix[num]), localBindPoses[num]));
			currentUsingMatricesLocalIndexs[i] = num;
			currentUsingMatrices[i] = value;
		}
	}
}
