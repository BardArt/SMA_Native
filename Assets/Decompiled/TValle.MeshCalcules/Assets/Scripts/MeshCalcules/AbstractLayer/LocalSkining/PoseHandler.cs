using System;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining
{
	public static class PoseHandler
	{
		public static float4x4 testingTransform;

		public static void RunMain<T>(this T jobData, int arrayLength) where T : struct, IJobParallelFor
		{
			for (int i = 0; i < arrayLength; i++)
			{
				jobData.Execute(i);
			}
		}

		public static float3 CaluleLossyScale(float3 posicion, quaternion rotacion, float4x4 localToWorldMatrix)
		{
			float4x4 matrix = math.mul(math.inverse(float4x4.TRS(posicion, rotacion, new float3(1f, 1f, 1f))), localToWorldMatrix);
			return ScaleFromscaleMatrix(ref matrix);
		}

		public static float3 CaluleLossyScale(ref float3 posicion, ref quaternion rotacion, ref float4x4 localToWorldMatrix)
		{
			float4x4 matrix = math.mul(math.inverse(float4x4.TRS(posicion, rotacion, new float3(1f, 1f, 1f))), localToWorldMatrix);
			return ScaleFromscaleMatrix(ref matrix);
		}

		public static float3 CaluleLossyScale(Transform transform)
		{
			float4x4 matrix = math.mul(math.inverse(float4x4.TRS(transform.position, transform.rotation, Vector3.one)), transform.localToWorldMatrix);
			return ScaleFromscaleMatrix(ref matrix);
		}

		public static float4x4 ProducirLocalBindPose(float4x4 boneBindPose, float4x4 parentBindPose)
		{
			return math.mul(boneBindPose, math.inverse(parentBindPose));
		}

		public static float4x4 ProducirLocalBindPose(ref float4x4 boneBindPose, ref float4x4 parentBindPose)
		{
			return math.mul(boneBindPose, math.inverse(parentBindPose));
		}

		public static float4x4 ProducirLocalPose(ref float4x4 localBindPose)
		{
			return math.inverse(localBindPose);
		}

		public static float4x4 ProducirLocalPose(float4x4 boneBindPose, float4x4 parentBindPose)
		{
			return math.inverse(math.mul(boneBindPose, math.inverse(parentBindPose)));
		}

		public static float4x4 ProducirLocalPose(ref float4x4 boneBindPose, ref float4x4 parentBindPose)
		{
			return math.inverse(math.mul(boneBindPose, math.inverse(parentBindPose)));
		}

		public static float4x4 ParcialSyncLocalPoses(ref bool3 usos, ref int3 tiposDeUsos, ref float4x4 inicialLocalPose, ref float4x4 currentLocalPose, ref float4x4 firstSyncedInicialLocalPose, ref float4x4 firstSyncedCurrentLocalPose, ref float4x4 lastSyncedInicialLocalPose, ref float4x4 lastSyncedCurrentLocalPose)
		{
			float3 translation = ParcialSyncLocalPosition(ref usos, ref tiposDeUsos, ref inicialLocalPose, ref currentLocalPose, ref firstSyncedInicialLocalPose, ref firstSyncedCurrentLocalPose, ref lastSyncedInicialLocalPose, ref lastSyncedCurrentLocalPose);
			quaternion rotation = ParcialSyncLocalRotation(ref usos, ref tiposDeUsos, ref inicialLocalPose, ref currentLocalPose, ref firstSyncedInicialLocalPose, ref firstSyncedCurrentLocalPose, ref lastSyncedInicialLocalPose, ref lastSyncedCurrentLocalPose);
			float3 scale = ParcialSyncLocalScale(ref usos, ref tiposDeUsos, ref inicialLocalPose, ref currentLocalPose, ref firstSyncedInicialLocalPose, ref firstSyncedCurrentLocalPose, ref lastSyncedInicialLocalPose, ref lastSyncedCurrentLocalPose);
			return float4x4.TRS(translation, rotation, scale);
		}

		public static quaternion ParcialSyncLocalRotation(ref bool3 usos, ref int3 tiposDeUsos, ref float4x4 inicialLocalPose, ref float4x4 currentLocalPose, ref float4x4 firstSyncedInicialLocalPose, ref float4x4 firstSyncedCurrentLocalPose, ref float4x4 lastSyncedInicialLocalPose, ref float4x4 lastSyncedCurrentLocalPose)
		{
			bool y = usos.y;
			quaternion quaternion = quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz);
			if (!y)
			{
				return quaternion;
			}
			quaternion quaternion2 = quaternion.LookRotationSafe(currentLocalPose.c2.xyz, currentLocalPose.c1.xyz);
			TipoDePartialRotationSync y2 = (TipoDePartialRotationSync)tiposDeUsos.y;
			switch (y2)
			{
			case TipoDePartialRotationSync.completo:
				return quaternion2;
			case TipoDePartialRotationSync.soloRotacionEnElAxisY:
			case TipoDePartialRotationSync.soloRotacionEnElAxisY_075:
			case TipoDePartialRotationSync.soloRotacionEnElAxisY_05:
			case TipoDePartialRotationSync.soloRotacionEnElAxisY_025:
			{
				float3 @float = math.mul(quaternion, new float3(0f, 1f, 0f));
				float3 vector = math.mul(quaternion2, new float3(0f, 0f, 1f));
				quaternion quaternion3 = quaternion.LookRotationSafe(math.normalize(ProjectVectorOnPlane(@float, vector)), @float);
				return y2 switch
				{
					TipoDePartialRotationSync.soloRotacionEnElAxisY_025 => math.nlerp(quaternion, quaternion3, 0.25f), 
					TipoDePartialRotationSync.soloRotacionEnElAxisY_05 => math.nlerp(quaternion, quaternion3, 0.5f), 
					TipoDePartialRotationSync.soloRotacionEnElAxisY_075 => math.nlerp(quaternion, quaternion3, 0.75f), 
					_ => quaternion3, 
				};
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public static float3 ParcialSyncLocalScale(ref bool3 usos, ref int3 tiposDeUsos, ref float4x4 inicialLocalPose, ref float4x4 currentLocalPose, ref float4x4 firstSyncedInicialLocalPose, ref float4x4 firstSyncedCurrentLocalPose, ref float4x4 lastSyncedInicialLocalPose, ref float4x4 lastSyncedCurrentLocalPose)
		{
			bool z = usos.z;
			float3 @float = new float3(math.length(inicialLocalPose.c0), math.length(inicialLocalPose.c1), math.length(inicialLocalPose.c2));
			if (!z)
			{
				return @float;
			}
			float3 float2 = new float3(math.length(currentLocalPose.c0), math.length(currentLocalPose.c1), math.length(currentLocalPose.c2));
			return (TipoDePartialScaleSync)tiposDeUsos.z switch
			{
				TipoDePartialScaleSync.completo => float2, 
				TipoDePartialScaleSync._025 => math.lerp(@float, float2, 0.25f), 
				TipoDePartialScaleSync._05 => math.lerp(@float, float2, 0.5f), 
				TipoDePartialScaleSync._066 => math.lerp(@float, float2, 0.66f), 
				TipoDePartialScaleSync._075 => math.lerp(@float, float2, 0.75f), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public static float3 ParcialSyncLocalPosition(ref bool3 usos, ref int3 tiposDeUsos, ref float4x4 inicialLocalPose, ref float4x4 currentLocalPose, ref float4x4 firstSyncedInicialLocalPose, ref float4x4 firstSyncedCurrentLocalPose, ref float4x4 lastSyncedInicialLocalPose, ref float4x4 lastSyncedCurrentLocalPose)
		{
			bool x = usos.x;
			float3 xyz = inicialLocalPose.c3.xyz;
			if (!x)
			{
				return xyz;
			}
			float3 xyz2 = currentLocalPose.c3.xyz;
			switch ((TipoDePartialPositionSync)tiposDeUsos.x)
			{
			case TipoDePartialPositionSync.completo:
				return xyz2;
			case TipoDePartialPositionSync.proyeccionEnForwardLine:
			{
				float3 lineVec5 = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 0f, 1f));
				return ProjectPointOnLine(xyz, lineVec5, xyz2);
			}
			case TipoDePartialPositionSync.proyeccionEnForwardLine_DesdeFirstSynced:
			{
				float3 lineVec4 = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 0f, 1f));
				return ProjectPointOnLine(firstSyncedCurrentLocalPose.c3.xyz, lineVec4, xyz2);
			}
			case TipoDePartialPositionSync.proyeccionEnForwardLine_ConservarMag:
			{
				float3 lineVec3 = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 0f, 1f));
				float3 x4 = xyz2 - xyz;
				float3 x5 = ProjectPointOnLine(xyz, lineVec3, xyz2) - xyz;
				return xyz + math.normalize(x5) * math.length(x4);
			}
			case TipoDePartialPositionSync.proyeccionEnForwardLineMag_ConservarMagDesdeParent:
			{
				float3 lineVec2 = math.mul(quaternion.identity, new float3(0f, 0f, 1f));
				float3 point = new float3(0f, 0f, 0f);
				point = ProjectPointOnLine(xyz, lineVec2, point);
				float3 float3 = ProjectPointOnLine(point, lineVec2, xyz2);
				float3 x2 = xyz2 - float3;
				float3 x3 = float3 - point;
				float num3 = math.length(x2) + math.length(x3);
				return point + math.normalize(x3) * num3;
			}
			case TipoDePartialPositionSync.proyeccionEnUpwardLine:
			{
				float3 lineVec = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 1f, 0f));
				_ = xyz2 - xyz;
				return ProjectPointOnLine(xyz, lineVec, xyz2);
			}
			case TipoDePartialPositionSync.proyeccionEnForwardLineMag_ConservarMagDesdeLastSynced:
			{
				float3 float2 = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 0f, 1f));
				float3 xyz4 = lastSyncedCurrentLocalPose.c3.xyz;
				ProjectPointOnLine(xyz4, float2, xyz2);
				float num2 = math.length(xyz2 - xyz4);
				return xyz4 + math.normalize(float2) * num2;
			}
			case TipoDePartialPositionSync.proyeccionEnForwardLineMag_ConservarMagDesdeFirstSynced:
			{
				float3 @float = math.mul(quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz), new float3(0f, 0f, 1f));
				float3 xyz3 = firstSyncedCurrentLocalPose.c3.xyz;
				ProjectPointOnLine(xyz3, @float, xyz2);
				float num = math.length(xyz2 - xyz3);
				return xyz3 + math.normalize(@float) * num;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public static float4x4 ParcialSyncLocalPoses(bool3 usos, float4x4 inicialLocalPose, float4x4 currentLocalPose)
		{
			float3 translation = (usos.x ? currentLocalPose.c3.xyz : inicialLocalPose.c3.xyz);
			quaternion rotation = (usos.y ? quaternion.LookRotationSafe(currentLocalPose.c2.xyz, currentLocalPose.c1.xyz) : quaternion.LookRotationSafe(inicialLocalPose.c2.xyz, inicialLocalPose.c1.xyz));
			float3 scale = (usos.z ? new float3(math.length(currentLocalPose.c0), math.length(currentLocalPose.c1), math.length(currentLocalPose.c2)) : new float3(math.length(inicialLocalPose.c0), math.length(inicialLocalPose.c1), math.length(inicialLocalPose.c2)));
			return float4x4.TRS(translation, rotation, scale);
		}

		public static void DebugDrawLocalPose(Transform parent, float4x4 localPose, float colorMod, float largo, float duracion, bool depthTest)
		{
			if (!Application.isEditor)
			{
				Debug.LogError("Tratando de DrawRay en build.");
			}
			float3 @float = MathematicsExt.posicion(ref localPose);
			quaternion quaternion = MathematicsExt.rotacion(ref localPose);
			float3 float2 = MathematicsExt.scale(ref localPose);
			Debug.DrawRay(parent.TransformPoint(@float), parent.TransformDirection((Quaternion)quaternion * Vector3.forward) * largo * float2.z, Color.blue * colorMod, duracion, depthTest);
			Debug.DrawRay(parent.TransformPoint(@float), parent.TransformDirection((Quaternion)quaternion * Vector3.up) * largo * float2.y, Color.green * colorMod, duracion, depthTest);
			Debug.DrawRay(parent.TransformPoint(@float), parent.TransformDirection((Quaternion)quaternion * Vector3.right) * largo * float2.x, Color.red * colorMod, duracion, depthTest);
		}

		public static void DebugDrawPose(float4x4 Pose, float colorMod, float largo, float duracion, bool depthTest)
		{
			if (!Application.isEditor)
			{
				Debug.LogError("Tratando de DrawRay en build.");
			}
			float3 @float = MathematicsExt.posicion(ref Pose);
			quaternion quaternion = MathematicsExt.rotacion(ref Pose);
			float3 float2 = MathematicsExt.scale(ref Pose);
			Debug.DrawRay(@float, (Quaternion)quaternion * Vector3.forward * largo * float2.z, Color.blue * colorMod, duracion, depthTest);
			Debug.DrawRay(@float, (Quaternion)quaternion * Vector3.up * largo * float2.y, Color.green * colorMod, duracion, depthTest);
			Debug.DrawRay(@float, (Quaternion)quaternion * Vector3.right * largo * float2.x, Color.red * colorMod, duracion, depthTest);
		}

		public static float3 ScaleFromscaleMatrix(ref float4x4 matrix)
		{
			return new float3(matrix.c0.x, matrix.c1.y, matrix.c2.z);
		}

		public static float3 ProjectPointOnLine(float3 linePoint, float3 lineVec, float3 point)
		{
			float num = math.dot(point - linePoint, lineVec);
			return linePoint + lineVec * num;
		}

		public static float3 ProjectVectorOnPlaneSafe(float3 planeNormal, float3 vector)
		{
			if (math.lengthsq(planeNormal) > 1.0001f)
			{
				planeNormal = math.normalize(planeNormal);
			}
			return vector - math.dot(vector, planeNormal) * planeNormal;
		}

		public static float3 ProjectVectorOnPlane(float3 planeNormal, float3 vector)
		{
			return vector - math.dot(vector, planeNormal) * planeNormal;
		}
	}
}
