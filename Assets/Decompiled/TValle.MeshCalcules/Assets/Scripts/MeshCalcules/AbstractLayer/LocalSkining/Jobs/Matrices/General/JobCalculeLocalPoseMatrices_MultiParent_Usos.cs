using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeLocalPoseMatrices_MultiParent_Usos : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4x4> parentLocalToWorldMatrices;

		[ReadOnly]
		public NativeArray<bool> usosDeUserParents;

		[ReadOnly]
		public NativeArray<float4x4> bonesLocalToWorldMatrices;

		[ReadOnly]
		public NativeArray<float4x4> bonesParentsLocalToWorldMatrices;

		[WriteOnly]
		public NativeArray<float4x4> bonesLocalPoses;

		public void Execute(int i)
		{
			float4x4 m = ((parentLocalToWorldMatrices.Length > i) ? parentLocalToWorldMatrices[i] : parentLocalToWorldMatrices[0]);
			m = math.inverse(m);
			float4x4 b = (usosDeUserParents[i] ? bonesParentsLocalToWorldMatrices[i] : bonesLocalToWorldMatrices[i]);
			bonesLocalPoses[i] = math.mul(m, b);
		}
	}
}
