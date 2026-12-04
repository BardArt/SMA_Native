using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[BurstCompile]
	public struct JobLocalSkinningUpdateTransformData : IJobParallelForTransform
	{
		public struct Data : IDisposable
		{
			[NativeDisableParallelForRestriction]
			[WriteOnly]
			public NativeArray<float3> currentPosiciones;

			[NativeDisableParallelForRestriction]
			[WriteOnly]
			public NativeArray<quaternion> currentRotaciones;

			[NativeDisableParallelForRestriction]
			[WriteOnly]
			public NativeArray<float4x4> currentLocalToWorldMatrices;

			public void Init(int largo)
			{
				currentPosiciones = new NativeArray<float3>(largo, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				currentRotaciones = new NativeArray<quaternion>(largo, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				currentLocalToWorldMatrices = new NativeArray<float4x4>(largo, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			}

			public void Dispose()
			{
				currentPosiciones.Dispose();
				currentRotaciones.Dispose();
				currentLocalToWorldMatrices.Dispose();
			}
		}

		public enum Tipo
		{
			parent,
			semi_parent,
			VG,
			VG_parent
		}

		[ReadOnly]
		public NativeArray<int> transformIndexToResultIndex;

		[ReadOnly]
		public NativeArray<Tipo> transformIndexToTipo;

		public Data parent;

		public Data semiParent;

		public Data VG;

		public Data VGParent;

		public void Execute(int i, TransformAccess transform)
		{
			int index = transformIndexToResultIndex[i];
			NativeArray<float3> currentPosiciones;
			NativeArray<quaternion> currentRotaciones;
			NativeArray<float4x4> currentLocalToWorldMatrices;
			switch (transformIndexToTipo[i])
			{
			case Tipo.parent:
				currentPosiciones = parent.currentPosiciones;
				currentRotaciones = parent.currentRotaciones;
				currentLocalToWorldMatrices = parent.currentLocalToWorldMatrices;
				break;
			case Tipo.semi_parent:
				currentPosiciones = semiParent.currentPosiciones;
				currentRotaciones = semiParent.currentRotaciones;
				currentLocalToWorldMatrices = semiParent.currentLocalToWorldMatrices;
				break;
			case Tipo.VG:
				currentPosiciones = VG.currentPosiciones;
				currentRotaciones = VG.currentRotaciones;
				currentLocalToWorldMatrices = VG.currentLocalToWorldMatrices;
				break;
			case Tipo.VG_parent:
				currentPosiciones = VGParent.currentPosiciones;
				currentRotaciones = VGParent.currentRotaciones;
				currentLocalToWorldMatrices = VGParent.currentLocalToWorldMatrices;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			currentPosiciones[index] = transform.position;
			currentRotaciones[index] = transform.rotation;
			currentLocalToWorldMatrices[index] = transform.localToWorldMatrix;
		}
	}
}
