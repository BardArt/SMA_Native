using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos : IJob
	{
		public struct JobCalculeLocalPoseMatrixV2_Usos_COPIA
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

		public struct JobParcialSyncLocalPoses_Usos_COPIA
		{
			[ReadOnly]
			public NativeArray<bool3> usosPorVG;

			[ReadOnly]
			public NativeArray<int3> tiposDeUsosPorVG;

			[ReadOnly]
			public NativeArray<bool> usarPadreInitiaPose;

			[ReadOnly]
			public NativeArray<float4x4> initialLocalPoses;

			[ReadOnly]
			public NativeArray<float4x4> initialLocalPosesDePadres;

			[WriteOnly]
			public NativeArray<float4x4> moddedLocalPoses;

			public void Execute(NativeArray<float4x4> currentLocalPoses)
			{
				for (int i = 0; i < moddedLocalPoses.Length; i++)
				{
					Execute(i, currentLocalPoses);
				}
			}

			public void Execute(int i, NativeArray<float4x4> currentLocalPoses)
			{
				NativeArray<float4x4> nativeArray = (usarPadreInitiaPose[i] ? initialLocalPosesDePadres : initialLocalPoses);
				float4x4 lastSyncedInicialLocalPose = ((i == 0) ? float4x4.identity : nativeArray[i - 1]);
				float4x4 lastSyncedCurrentLocalPose = ((i == 0) ? float4x4.identity : currentLocalPoses[i - 1]);
				float4x4 firstSyncedInicialLocalPose = nativeArray[0];
				float4x4 firstSyncedCurrentLocalPose = currentLocalPoses[0];
				float4x4 inicialLocalPose = nativeArray[i];
				float4x4 currentLocalPose = currentLocalPoses[i];
				bool3 usos = usosPorVG[i];
				int3 tiposDeUsos = tiposDeUsosPorVG[i];
				float4x4 value = PoseHandler.ParcialSyncLocalPoses(ref usos, ref tiposDeUsos, ref inicialLocalPose, ref currentLocalPose, ref firstSyncedInicialLocalPose, ref firstSyncedCurrentLocalPose, ref lastSyncedInicialLocalPose, ref lastSyncedCurrentLocalPose);
				moddedLocalPoses[i] = value;
			}
		}

		public JobCalculeLocalPoseMatrixV2_Usos_COPIA jobCalculeLocalPoseMatrixV2_Usos;

		public JobParcialSyncLocalPoses_Usos_COPIA JobParcialSyncLocalPoses_Usos;

		public void Execute()
		{
			jobCalculeLocalPoseMatrixV2_Usos.Execute();
			JobParcialSyncLocalPoses_Usos.Execute(jobCalculeLocalPoseMatrixV2_Usos.localPoseMatrices);
		}
	}
}
