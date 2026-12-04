using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeLocalPoseMatrices_SingleParent : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4> parentLocalToWorldMatrices;

		[ReadOnly]
		public NativeArray<float4x4> bonesLocalToWorldMatrices;

		[WriteOnly]
		public NativeArray<float4x4> bonesLocalPoses;

		public void Execute(int i)
		{
			bonesLocalPoses[i] = math.mul(math.inverse(parentLocalToWorldMatrices[0]), bonesLocalToWorldMatrices[i]);
		}
	}
}
