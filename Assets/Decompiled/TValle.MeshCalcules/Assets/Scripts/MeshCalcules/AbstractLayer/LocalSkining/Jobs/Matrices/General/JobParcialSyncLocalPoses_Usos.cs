using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobParcialSyncLocalPoses_Usos : IJobParallelFor, IJob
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

		[ReadOnly]
		public NativeArray<float4x4> currentLocalPoses;

		[WriteOnly]
		public NativeArray<float4x4> moddedLocalPoses;

		public void Execute()
		{
			for (int i = 0; i < moddedLocalPoses.Length; i++)
			{
				Execute(i);
			}
		}

		public void Execute(int i)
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
}
