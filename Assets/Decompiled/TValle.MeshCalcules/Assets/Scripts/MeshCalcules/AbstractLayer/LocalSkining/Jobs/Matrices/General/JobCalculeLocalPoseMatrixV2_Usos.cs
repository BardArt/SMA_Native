using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile]
	public struct JobCalculeLocalPoseMatrixV2_Usos : IJobParallelFor, IJob
	{
		[ReadOnly]
		public NativeArray<float3> parentsCurrentPosiciones;

		[ReadOnly]
		public NativeArray<quaternion> parentsCurrentRotaciones;

		[ReadOnly]
		public NativeArray<float4x4> parentsCurrentLocalToWorldMatrices;

		[ReadOnly]
		public NativeArray<bool> usosDeUserParents;

		[ReadOnly]
		public NativeArray<float3> childrenCurrentPosiciones_A;

		[ReadOnly]
		public NativeArray<quaternion> childrenCurrentRotaciones_A;

		[ReadOnly]
		public NativeArray<float4x4> childrenCurrentLocalToWorldMatrices_A;

		[ReadOnly]
		public NativeArray<float3> childrenCurrentPosiciones_B;

		[ReadOnly]
		public NativeArray<quaternion> childrenCurrentRotaciones_B;

		[ReadOnly]
		public NativeArray<float4x4> childrenCurrentLocalToWorldMatrices_B;

		[WriteOnly]
		public NativeArray<float4x4> localPoseMatrices;

		public void Execute()
		{
			for (int i = 0; i < localPoseMatrices.Length; i++)
			{
				Execute(i);
			}
		}

		public void Execute(int i)
		{
			int index = ((parentsCurrentPosiciones.Length > i) ? i : 0);
			float3 translation = parentsCurrentPosiciones[index];
			quaternion rotation = parentsCurrentRotaciones[index];
			float4x4 m = parentsCurrentLocalToWorldMatrices[index];
			bool num = usosDeUserParents[i];
			float3 translation2 = (num ? childrenCurrentPosiciones_B[i] : childrenCurrentPosiciones_A[i]);
			quaternion rotation2 = (num ? childrenCurrentRotaciones_B[i] : childrenCurrentRotaciones_A[i]);
			float4x4 b = (num ? childrenCurrentLocalToWorldMatrices_B[i] : childrenCurrentLocalToWorldMatrices_A[i]);
			float4x4 matrix = math.mul(math.inverse(m), b);
			float3 @float = MathematicsExt.scale(ref matrix);
			float4x4 m2 = float4x4.TRS(translation, rotation, new float3(1f, 1f, 1f));
			float4x4 matrix2 = math.mul(b: float4x4.TRS(translation2, rotation2, new float3(1f, 1f, 1f)), a: math.inverse(m2));
			float4x4 matrix3 = math.mul(math.inverse(m), b);
			float3 float2 = MathematicsExt.posicion(ref matrix3);
			quaternion quaternion = MathematicsExt.rotacion(ref matrix2);
			localPoseMatrices[i] = Matrix4x4.TRS(float2, quaternion, @float);
		}
	}
}
