using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping
{
	internal class MeshData : IDisposable
	{
		public NativeArray<float4x4> deformMatrices;

		public NativeReference<float4x4> localToWorldMatrix;

		public NativeArray<float> shapeWeights;

		public void Dispose()
		{
			if (deformMatrices.IsCreated)
			{
				deformMatrices.Dispose();
			}
			if (localToWorldMatrix.IsCreated)
			{
				localToWorldMatrix.Dispose();
			}
			if (shapeWeights.IsCreated)
			{
				shapeWeights.Dispose();
			}
		}

		public void Init(LocalSystemSkinAndShapeTransformToTriangleSurface systema)
		{
			deformMatrices = new NativeArray<float4x4>(systema.meshData.binePosesCount, Allocator.Persistent);
			localToWorldMatrix = new NativeReference<float4x4>(Allocator.Persistent);
			shapeWeights = new NativeArray<float>(systema.shapeKeys.shapeOriginalCount, Allocator.Persistent);
		}

		public JobHandle UpdateData(LocalSystemSkinAndShapeTransformToTriangleSurface systema, JobHandle dependsOn)
		{
			localToWorldMatrix.Value = systema.meshData.meshTransform.localToWorldMatrix;
			systema.shapeKeys.GetWeights(ref shapeWeights);
			return systema.meshData.meshSkeleton.CurrentDeformWorldMatrices(systema.deformMatricesContext, ref deformMatrices, dependsOn);
		}
	}
}
