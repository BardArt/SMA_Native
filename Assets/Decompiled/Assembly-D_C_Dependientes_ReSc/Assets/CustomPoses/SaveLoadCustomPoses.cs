using System;
using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.CustomPoses
{
	public class SaveLoadCustomPoses
	{
		public static MemoriaJsonGenerica GenerarSaveData(Character currentChar, GizmosDeSkeleton skeletonGizmos, PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode, GoToScenaManager.GoTo currentGotoTarget, bool currentGoToIsTurnedAround, IReadOnlyList<GizmoDeBoneRMInfo> gizmosDeBonesInfo, Vector3 nonRootWorldOffset = default(Vector3), bool overrrideMusclesToDefaults = false, bool overrrideEffectorsAlwaysSupport = false, bool overrrideEffectorsNeverReact = false)
		{
			if (gizmosDeBonesInfo == null)
			{
				throw new ArgumentNullException("gizmosDeBonesInfo", "gizmosDeBonesInfo null reference.");
			}
			if (gizmosDeBonesInfo.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (skeletonGizmos == null)
			{
				throw new ArgumentNullException("skeletonGizmos", "skeletonGizmos null reference.");
			}
			if (currentChar == null)
			{
				throw new ArgumentNullException("currentChar", "currentChar null reference.");
			}
			MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
			IJsonMemoryNode jsonMemoryNode = memoriaJsonGenerica.EscribirDeep("root/Poses/");
			if (prepararCustomPoseOnEditMode == null)
			{
				throw new ArgumentNullException("prepararCustomPoseOnEditMode", "prepararCustomPoseOnEditMode null reference.");
			}
			Transform currentGoto;
			if (currentGotoTarget == null)
			{
				jsonMemoryNode.AddData("GoToType", string.Empty);
				jsonMemoryNode.AddData("GoTo_Direction", 1f);
				currentGoto = null;
			}
			else if (currentGotoTarget.esDefault)
			{
				jsonMemoryNode.AddData("GoToType", string.Empty);
				jsonMemoryNode.AddData("GoTo_Direction", currentGoToIsTurnedAround ? (-1f) : 1f);
				currentGoto = null;
			}
			else
			{
				jsonMemoryNode.AddData("GoToType", currentGotoTarget.Type);
				jsonMemoryNode.AddData("GoTo_Direction", currentGoToIsTurnedAround ? (-1f) : 1f);
				currentGoto = currentGotoTarget.transform;
			}
			CustomPoseTransformData customPoseTransformData = new CustomPoseTransformData();
			customPoseTransformData.Generar(skeletonGizmos, currentGoto, -prepararCustomPoseOnEditMode.customInteractionFollower.defaultLocalOffset, Quaternion.Inverse(prepararCustomPoseOnEditMode.customInteractionFollower.defaultLocalRotOffset), nonRootWorldOffset);
			IMemoryNode<string, string> memoryNode = jsonMemoryNode.FindChildNotNull("Names");
			IMemoryNode<string, string> memoryNode2 = jsonMemoryNode.FindChildNotNull("Positions");
			IMemoryNode<string, string> memoryNode3 = jsonMemoryNode.FindChildNotNull("Rotations");
			for (int i = 0; i < customPoseTransformData.nombres.Count; i++)
			{
				string id = i.ToString();
				memoryNode.AddData(id, customPoseTransformData.nombres[i]);
				IJsonMemoryNode node = (IJsonMemoryNode)memoryNode2.FindChildNotNull(id);
				IJsonMemoryNode node2 = (IJsonMemoryNode)memoryNode3.FindChildNotNull(id);
				Vector3 vector = customPoseTransformData.posiciones[i];
				Quaternion quaternion = customPoseTransformData.rotaciones[i];
				node.AddData("x", vector.x);
				node.AddData("y", vector.y);
				node.AddData("z", vector.z);
				node2.AddData("x", quaternion.x);
				node2.AddData("y", quaternion.y);
				node2.AddData("z", quaternion.z);
				node2.AddData("w", quaternion.w);
			}
			customPoseTransformData.Dispose();
			IMemoryNode<string, string> node3 = jsonMemoryNode.FindChildNotNull("Muscles");
			for (int j = 0; j < gizmosDeBonesInfo.Count; j++)
			{
				GizmoDeBoneRMInfo gizmoDeBoneRMInfo = gizmosDeBonesInfo[j];
				if (gizmoDeBoneRMInfo.esMusculo)
				{
					IJsonMemoryNode node4 = (IJsonMemoryNode)((IJsonMemoryNode)node3.FindChildNotNull((int)gizmoDeBoneRMInfo.muscle)).FindChildNotNull((int)gizmoDeBoneRMInfo.side);
					node4.AddData("Pin", overrrideMusclesToDefaults ? 1f : gizmoDeBoneRMInfo.gizmoDeBone.boneMuscleConfig.musclePin);
					node4.AddData("Spring", overrrideMusclesToDefaults ? 1f : gizmoDeBoneRMInfo.gizmoDeBone.boneMuscleConfig.muscleSpring);
					node4.AddData("Damper", overrrideMusclesToDefaults ? 1f : gizmoDeBoneRMInfo.gizmoDeBone.boneMuscleConfig.muscleDamper);
				}
			}
			IMemoryNode<string, string> node5 = jsonMemoryNode.FindChildNotNull("Effectors");
			for (int k = 0; k < gizmosDeBonesInfo.Count; k++)
			{
				GizmoDeBoneRMInfo gizmoDeBoneRMInfo2 = gizmosDeBonesInfo[k];
				if (gizmoDeBoneRMInfo2.isEffector)
				{
					IJsonMemoryNode node6 = (IJsonMemoryNode)node5.FindChildNotNull((int)gizmoDeBoneRMInfo2.effector);
					node6.AddData("IsSupport", overrrideEffectorsAlwaysSupport || gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.puedeApoyarse);
					node6.AddData("CanInteract", gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.puedeInteractuar);
					node6.AddData("CanReact", !overrrideEffectorsNeverReact && gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.puedeReaccionar);
				}
			}
			return memoriaJsonGenerica;
		}

		public static void LoadSavedDataAutoDispose(Character charTarget, string data, int customInteractionID, Action<Transform, GizmosDeSkeleton> onPoseSetToBone, Action<GizmosDeSkeleton> onPoseSetToSkeleton)
		{
			LoadSavedData(charTarget, data, customInteractionID, onPoseSetToBone, onPoseSetToSkeleton).Dispose();
		}

		public static CustomPoseTransformData LoadSavedDataCombined(Character charTarget, string dataA, string dataB, float blendToDataB, int customInteractionID, Action<Transform, GizmosDeSkeleton> onPoseSetToBone, Action<GizmosDeSkeleton> onPoseSetToSkeleton)
		{
			if (charTarget == null)
			{
				throw new ArgumentNullException("charTarget", "charTarget null reference.");
			}
			if (dataA.Length == 0)
			{
				throw new ArgumentNullException("dataA", "dataA null reference.");
			}
			if (dataB.Length == 0)
			{
				throw new ArgumentNullException("dataB", "dataB null reference.");
			}
			MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
			memoriaJsonGenerica.root.Load(dataA);
			IJsonMemoryNode jsonMemoryNode = memoriaJsonGenerica.LeerDeep("root/Poses/");
			if (jsonMemoryNode == null)
			{
				throw new ArgumentNullException("memNodeA", "memNodeA null reference.");
			}
			MemoriaJsonGenerica memoriaJsonGenerica2 = new MemoriaJsonGenerica();
			memoriaJsonGenerica2.root.Load(dataB);
			IJsonMemoryNode jsonMemoryNode2 = memoriaJsonGenerica2.LeerDeep("root/Poses/");
			if (jsonMemoryNode2 == null)
			{
				throw new ArgumentNullException("memNodeB", "memNodeB null reference.");
			}
			CustomPosesDeFemaleCharacter componentEnRoot = charTarget.GetComponentEnRoot<CustomPosesDeFemaleCharacter>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("customInteractions", "customInteractions null reference.");
			}
			componentEnRoot.Obtener(customInteractionID, out var prepararCustomPoseOnEditMode, out var skeletonGizmos);
			if (skeletonGizmos == null)
			{
				throw new ArgumentNullException("skeletonGizmos", "skeletonGizmos null reference.");
			}
			if (prepararCustomPoseOnEditMode == null)
			{
				throw new ArgumentNullException("prepararCustomPoseOnEditMode", "prepararCustomPoseOnEditMode null reference.");
			}
			GizmoDeBoneRMInfo[] componentsInChildren = skeletonGizmos.GetComponentsInChildren<GizmoDeBoneRMInfo>();
			bool isTurnedAround;
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.CurrentGoTo(charTarget.animatorRootMotionTransform, out isTurnedAround);
			Dictionary<(Muscle.GroupCompleto, Side), GizmoDeBoneRMInfo> dictionary = new Dictionary<(Muscle.GroupCompleto, Side), GizmoDeBoneRMInfo>();
			Dictionary<FullBodyBipedEffector, GizmoDeBoneRMInfo> dictionary2 = new Dictionary<FullBodyBipedEffector, GizmoDeBoneRMInfo>();
			GizmoDeBoneRMInfo[] array = componentsInChildren;
			foreach (GizmoDeBoneRMInfo gizmoDeBoneRMInfo in array)
			{
				if (gizmoDeBoneRMInfo.esMusculo)
				{
					dictionary.Add((gizmoDeBoneRMInfo.muscle, gizmoDeBoneRMInfo.side), gizmoDeBoneRMInfo);
				}
				if (gizmoDeBoneRMInfo.isEffector)
				{
					dictionary2.Add(gizmoDeBoneRMInfo.effector, gizmoDeBoneRMInfo);
				}
			}
			Transform currentGoto = null;
			CustomPoseTransformData customPoseTransformData = new CustomPoseTransformData();
			CustomPoseTransformData customPoseTransformData2 = new CustomPoseTransformData();
			customPoseTransformData.Generar(memoriaJsonGenerica);
			customPoseTransformData2.Generar(memoriaJsonGenerica2);
			CustomPoseTransformData customPoseTransformData3 = CustomPoseTransformData.BlendPoses(customPoseTransformData, customPoseTransformData2, blendToDataB);
			if (onPoseSetToBone != null)
			{
				customPoseTransformData3.onPoseSetToBone += onPoseSetToBone;
			}
			if (onPoseSetToSkeleton != null)
			{
				customPoseTransformData3.onPoseSetToSkeleton += onPoseSetToSkeleton;
			}
			customPoseTransformData3.SetASkeleton(skeletonGizmos, currentGoto);
			jsonMemoryNode.AddData("GoToType", string.Empty);
			jsonMemoryNode.AddData("GoTo_Direction", 1);
			string value = jsonMemoryNode.FindData("GoToType");
			jsonMemoryNode.FindDataFloat("GoTo_Direction", 1f);
			if (string.IsNullOrWhiteSpace(value))
			{
				prepararCustomPoseOnEditMode.customInteractionFollower.enabled = true;
			}
			else
			{
				prepararCustomPoseOnEditMode.customInteractionFollower.enabled = false;
				prepararCustomPoseOnEditMode.transform.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
			}
			IMemoryNode<string, string> obj = jsonMemoryNode.FindChild("Muscles") ?? throw new ArgumentNullException("musclesNodeA", "musclesNodeA null reference.");
			IMemoryNode<string, string> memoryNode = jsonMemoryNode2.FindChild("Muscles");
			if (memoryNode == null)
			{
				throw new ArgumentNullException("musclesNodeB", "musclesNodeB null reference.");
			}
			foreach (IJsonMemoryNode child in obj.children)
			{
				foreach (IJsonMemoryNode child2 in child.children)
				{
					GizmoDeBoneRMInfo gizmoDeBoneRMInfo2 = dictionary[((Muscle.GroupCompleto)child.GetNodeID(), (Side)child2.GetNodeID())];
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.musclePin = child2.FindDataFloat("Pin", 1f);
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.muscleSpring = child2.FindDataFloat("Spring", 1f);
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.muscleDamper = child2.FindDataFloat("Damper", 1f);
				}
			}
			foreach (IJsonMemoryNode child3 in memoryNode.children)
			{
				foreach (IJsonMemoryNode child4 in child3.children)
				{
					GizmoDeBoneRMInfo gizmoDeBoneRMInfo3 = dictionary[((Muscle.GroupCompleto)child3.GetNodeID(), (Side)child4.GetNodeID())];
					gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.musclePin = Mathf.Lerp(gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.musclePin, child4.FindDataFloat("Pin", 1f), blendToDataB);
					gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.muscleSpring = Mathf.Lerp(gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.muscleSpring, child4.FindDataFloat("Spring", 1f), blendToDataB);
					gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.muscleDamper = Mathf.Lerp(gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.muscleDamper, child4.FindDataFloat("Damper", 1f), blendToDataB);
				}
			}
			IMemoryNode<string, string> obj2 = jsonMemoryNode.FindChild("Effectors") ?? throw new ArgumentNullException("effectorNodeA", "effectorNodeA null reference.");
			IMemoryNode<string, string> memoryNode2 = jsonMemoryNode2.FindChild("Effectors");
			if (memoryNode2 == null)
			{
				throw new ArgumentNullException("effectorNodeB", "effectorNodeB null reference.");
			}
			foreach (IJsonMemoryNode child5 in obj2.children)
			{
				GizmoDeBoneRMInfo gizmoDeBoneRMInfo4 = dictionary2[(FullBodyBipedEffector)child5.GetNodeID()];
				gizmoDeBoneRMInfo4.gizmoDeBone.boneMuscleConfig.puedeApoyarse = child5.FindDataBool("IsSupport", defaultValue: false);
				gizmoDeBoneRMInfo4.gizmoDeBone.boneMuscleConfig.puedeInteractuar = child5.FindDataBool("CanInteract", defaultValue: true);
				gizmoDeBoneRMInfo4.gizmoDeBone.boneMuscleConfig.puedeReaccionar = child5.FindDataBool("CanReact", defaultValue: true);
			}
			foreach (IJsonMemoryNode child6 in memoryNode2.children)
			{
				GizmoDeBoneRMInfo gizmoDeBoneRMInfo5 = dictionary2[(FullBodyBipedEffector)child6.GetNodeID()];
				gizmoDeBoneRMInfo5.gizmoDeBone.boneMuscleConfig.puedeApoyarse |= child6.FindDataBool("IsSupport", defaultValue: false);
				gizmoDeBoneRMInfo5.gizmoDeBone.boneMuscleConfig.puedeInteractuar |= child6.FindDataBool("CanInteract", defaultValue: true);
				gizmoDeBoneRMInfo5.gizmoDeBone.boneMuscleConfig.puedeReaccionar |= child6.FindDataBool("CanReact", defaultValue: true);
			}
			LoadAplicarEffectorConfigDeBone[] componentsInChildren2 = skeletonGizmos.GetComponentsInChildren<LoadAplicarEffectorConfigDeBone>();
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].SetConfigAEffector();
			}
			LoadAplicarMuscleConfigDeBone[] componentsInChildren3 = skeletonGizmos.GetComponentsInChildren<LoadAplicarMuscleConfigDeBone>();
			for (int k = 0; k < componentsInChildren3.Length; k++)
			{
				componentsInChildren3[k].SetConfigAMuscle(updatePoseConfig: false);
			}
			return customPoseTransformData3;
		}

		public static CustomPoseTransformData LoadSavedData(Character charTarget, string data, int customInteractionID, Action<Transform, GizmosDeSkeleton> onPoseSetToBone, Action<GizmosDeSkeleton> onPoseSetToSkeleton)
		{
			if (charTarget == null)
			{
				throw new ArgumentNullException("charTarget", "charTarget null reference.");
			}
			if (data.Length == 0)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
			memoriaJsonGenerica.root.Load(data);
			IJsonMemoryNode jsonMemoryNode = memoriaJsonGenerica.LeerDeep("root/Poses/");
			if (jsonMemoryNode == null)
			{
				throw new ArgumentNullException("memNode", "memNode null reference.");
			}
			CustomPosesDeFemaleCharacter componentEnRoot = charTarget.GetComponentEnRoot<CustomPosesDeFemaleCharacter>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("customInteractions", "customInteractions null reference.");
			}
			componentEnRoot.Obtener(customInteractionID, out var prepararCustomPoseOnEditMode, out var skeletonGizmos);
			if (skeletonGizmos == null)
			{
				throw new ArgumentNullException("skeletonGizmos", "skeletonGizmos null reference.");
			}
			if (prepararCustomPoseOnEditMode == null)
			{
				throw new ArgumentNullException("prepararCustomPoseOnEditMode", "prepararCustomPoseOnEditMode null reference.");
			}
			GizmoDeBoneRMInfo[] componentsInChildren = skeletonGizmos.GetComponentsInChildren<GizmoDeBoneRMInfo>();
			bool isTurnedAround;
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.CurrentGoTo(charTarget.animatorRootMotionTransform, out isTurnedAround);
			Dictionary<(Muscle.GroupCompleto, Side), GizmoDeBoneRMInfo> dictionary = new Dictionary<(Muscle.GroupCompleto, Side), GizmoDeBoneRMInfo>();
			Dictionary<FullBodyBipedEffector, GizmoDeBoneRMInfo> dictionary2 = new Dictionary<FullBodyBipedEffector, GizmoDeBoneRMInfo>();
			GizmoDeBoneRMInfo[] array = componentsInChildren;
			foreach (GizmoDeBoneRMInfo gizmoDeBoneRMInfo in array)
			{
				if (gizmoDeBoneRMInfo.esMusculo)
				{
					dictionary.Add((gizmoDeBoneRMInfo.muscle, gizmoDeBoneRMInfo.side), gizmoDeBoneRMInfo);
				}
				if (gizmoDeBoneRMInfo.isEffector)
				{
					dictionary2.Add(gizmoDeBoneRMInfo.effector, gizmoDeBoneRMInfo);
				}
			}
			Transform currentGoto = null;
			CustomPoseTransformData customPoseTransformData = new CustomPoseTransformData();
			customPoseTransformData.Generar(memoriaJsonGenerica);
			if (onPoseSetToBone != null)
			{
				customPoseTransformData.onPoseSetToBone += onPoseSetToBone;
			}
			if (onPoseSetToSkeleton != null)
			{
				customPoseTransformData.onPoseSetToSkeleton += onPoseSetToSkeleton;
			}
			customPoseTransformData.SetASkeleton(skeletonGizmos, currentGoto);
			jsonMemoryNode.AddData("GoToType", string.Empty);
			jsonMemoryNode.AddData("GoTo_Direction", 1);
			string value = jsonMemoryNode.FindData("GoToType");
			jsonMemoryNode.FindDataFloat("GoTo_Direction", 1f);
			if (string.IsNullOrWhiteSpace(value))
			{
				prepararCustomPoseOnEditMode.customInteractionFollower.enabled = true;
			}
			else
			{
				prepararCustomPoseOnEditMode.customInteractionFollower.enabled = false;
				prepararCustomPoseOnEditMode.transform.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
			}
			foreach (IJsonMemoryNode child in (jsonMemoryNode.FindChild("Muscles") ?? throw new ArgumentNullException("musclesNode", "musclesNode null reference.")).children)
			{
				foreach (IJsonMemoryNode child2 in child.children)
				{
					GizmoDeBoneRMInfo gizmoDeBoneRMInfo2 = dictionary[((Muscle.GroupCompleto)child.GetNodeID(), (Side)child2.GetNodeID())];
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.musclePin = child2.FindDataFloat("Pin", 1f);
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.muscleSpring = child2.FindDataFloat("Spring", 1f);
					gizmoDeBoneRMInfo2.gizmoDeBone.boneMuscleConfig.muscleDamper = child2.FindDataFloat("Damper", 1f);
				}
			}
			foreach (IJsonMemoryNode child3 in (jsonMemoryNode.FindChild("Effectors") ?? throw new ArgumentNullException("effectorNode", "effectorNode null reference.")).children)
			{
				GizmoDeBoneRMInfo gizmoDeBoneRMInfo3 = dictionary2[(FullBodyBipedEffector)child3.GetNodeID()];
				gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.puedeApoyarse = child3.FindDataBool("IsSupport", defaultValue: false);
				gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.puedeInteractuar = child3.FindDataBool("CanInteract", defaultValue: true);
				gizmoDeBoneRMInfo3.gizmoDeBone.boneMuscleConfig.puedeReaccionar = child3.FindDataBool("CanReact", defaultValue: true);
			}
			LoadAplicarEffectorConfigDeBone[] componentsInChildren2 = skeletonGizmos.GetComponentsInChildren<LoadAplicarEffectorConfigDeBone>();
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].SetConfigAEffector();
			}
			LoadAplicarMuscleConfigDeBone[] componentsInChildren3 = skeletonGizmos.GetComponentsInChildren<LoadAplicarMuscleConfigDeBone>();
			for (int k = 0; k < componentsInChildren3.Length; k++)
			{
				componentsInChildren3[k].SetConfigAMuscle(updatePoseConfig: false);
			}
			return customPoseTransformData;
		}
	}
}
