using System;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning
{
	public static class SkinnerJobedHandler
	{
		public static JobHandle ScheduleCalculeBlendMatrices(int innerloopBatchCount, int maxBoneWeightsPorVertex, ref NativeArray<float4x4> boneMatrices, NativeArray<BoneWeight8>.ReadOnly deformBoneWeights, ref NativeArray<float4x4> blendMatricesResult, JobHandle dependsOn = default(JobHandle))
		{
			return scheduleCalcule(innerloopBatchCount, maxBoneWeightsPorVertex, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
		}

		private static JobHandle scheduleCalcule(int innerloopBatchCount, int maxBoneWeightsPorVertex, ref NativeArray<float4x4> boneMatrices, NativeArray<BoneWeight8>.ReadOnly deformBoneWeights, ref NativeArray<float4x4> blendMatricesResult, JobHandle dependsOn)
		{
			switch (maxBoneWeightsPorVertex)
			{
			case 1:
			{
				JobCalculeBlendMatrices1 job8 = default(JobCalculeBlendMatrices1);
				return scheduleCalcule(ref job8, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 2:
			{
				JobCalculeBlendMatrices2 job7 = default(JobCalculeBlendMatrices2);
				return scheduleCalcule(ref job7, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 3:
			{
				JobCalculeBlendMatrices3 job6 = default(JobCalculeBlendMatrices3);
				return scheduleCalcule(ref job6, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 4:
			{
				JobCalculeBlendMatrices4 job5 = default(JobCalculeBlendMatrices4);
				return scheduleCalcule(ref job5, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 5:
			{
				JobCalculeBlendMatrices5 job4 = default(JobCalculeBlendMatrices5);
				return scheduleCalcule(ref job4, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 6:
			{
				JobCalculeBlendMatrices6 job3 = default(JobCalculeBlendMatrices6);
				return scheduleCalcule(ref job3, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 7:
			{
				JobCalculeBlendMatrices7 job2 = default(JobCalculeBlendMatrices7);
				return scheduleCalcule(ref job2, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			case 8:
			{
				JobCalculeBlendMatrices8 job = default(JobCalculeBlendMatrices8);
				return scheduleCalcule(ref job, innerloopBatchCount, ref boneMatrices, deformBoneWeights, ref blendMatricesResult, dependsOn);
			}
			default:
				throw new ArgumentOutOfRangeException(maxBoneWeightsPorVertex.ToString());
			}
		}

		private static JobHandle scheduleCalcule<T>(ref T job, int innerloopBatchCount, ref NativeArray<float4x4> boneMatrices, NativeArray<BoneWeight8>.ReadOnly deformBoneWeights, ref NativeArray<float4x4> blendMatricesResult, JobHandle dependsOn) where T : struct, IJobParallelFor, IJobCalculeBlendMatrices
		{
			job.boneMatrices = boneMatrices;
			job.deformBoneWeights = deformBoneWeights;
			job.blendMatricesResult = blendMatricesResult;
			return IJobParallelForExtensions.Schedule(job, blendMatricesResult.Length, innerloopBatchCount, dependsOn);
		}
	}
}
