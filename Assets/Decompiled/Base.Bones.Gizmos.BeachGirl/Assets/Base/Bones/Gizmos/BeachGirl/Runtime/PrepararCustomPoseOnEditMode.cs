using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Poses;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	public sealed class PrepararCustomPoseOnEditMode : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		[Obsolete("", true)]
		public class HeelState
		{
			public Dictionary<string, (Vector3, Quaternion)> originalInteractionPoseVsDrawnPose;

			public Dictionary<string, (Vector3, Quaternion)> noHeelsPoses;

			public Dictionary<string, (Vector3, Quaternion)> heelsPoses;

			[Obsolete("", true)]
			public void LoadNoHeelsPoses(Transform noheelsRootBone, Transform rootBone, IReadOnlyList<Transform> mainBones)
			{
				noHeelsPoses?.Clear();
				noHeelsPoses = (from main in mainBones
					select (main == rootBone) ? null : noheelsRootBone.FindDeepChild(main.name) into b
					where b != null
					select b).ToDictionary((Transform trans) => trans.name, (Transform trans) => (position: trans.position, rotation: trans.rotation));
			}

			[Obsolete("", true)]
			public void CalculeOffsets(Transform heelsPoseRootBone, Transform rootBone, IReadOnlyList<Transform> mainBones)
			{
				originalInteractionPoseVsDrawnPose?.Clear();
				heelsPoses?.Clear();
				Dictionary<string, Transform> heelsPoseDic = (from main in mainBones
					select (main == rootBone) ? null : heelsPoseRootBone.FindDeepChild(main.name) into b
					where b != null
					select b).ToDictionary((Transform t) => t.name);
				heelsPoses = heelsPoseDic.ToDictionary((KeyValuePair<string, Transform> t) => t.Key, (KeyValuePair<string, Transform> t) => (position: t.Value.position, rotation: t.Value.rotation));
				originalInteractionPoseVsDrawnPose = (from par in mainBones.Select(delegate(Transform main)
					{
						if (!noHeelsPoses.TryGetValue(main.name, out var value))
						{
							return ((string name, Vector3 posOffset, Quaternion rotOffset))default((string, Vector3, Quaternion));
						}
						if (!heelsPoseDic.TryGetValue(main.name, out var value2))
						{
							return ((string name, Vector3 posOffset, Quaternion rotOffset))default((string, Vector3, Quaternion));
						}
						Vector3 item = value.Item1 - value2.position;
						Quaternion item2 = Quaternion.Inverse(value2.rotation * Quaternion.Inverse(value.Item2));
						return (name: main.name, posOffset: item, rotOffset: item2);
					})
					where par.name != null
					select par).ToDictionary(((string name, Vector3 posOffset, Quaternion rotOffset) par) => par.name, ((string name, Vector3 posOffset, Quaternion rotOffset) par) => (posOffset: par.posOffset, rotOffset: par.rotOffset));
			}
		}

		[SerializeField]
		private FollowFemaleCharBone m_customInteractionFollower;

		[SerializeField]
		private InteraccionPrimaria m_customInteraccion;

		[SerializeField]
		[ReadOnlyUI]
		private InteraccionPrimariaName m_ownName;

		private BaseFemalePoseLoader m_AnimController;

		private IInteraccionesDeCharacter m_interacciones;

		private IPartesExpuestaDeInteraccion m_PartesExpuestaDeInteraccion;

		private bool m_flagDoActivacion;

		[Obsolete("", true)]
		private bool m_flagLoadNoHeelsVsHeelsPoseOffsets;

		private GizmosDeSkeleton m_GizmosDeSkeleton;

		private Dictionary<(bool, bool, int), GizmoDeBoneRMInfo> m_GizmoDeHumanBone;

		[NonSerialized]
		[Obsolete("", true)]
		private HeelState m_HeelState = new HeelState();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateBeforeIKs;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.lateUpdateAfterFinalIK;

		public InteraccionPrimaria customInteraccion => m_customInteraccion;

		public FollowFemaleCharBone customInteractionFollower => m_customInteractionFollower;

		public bool activada => m_customInteraccion.ejecutandose;

		public InteraccionPrimariaName interaccionName => m_ownName;

		[Obsolete("", true)]
		public HeelState heelState => m_HeelState;

		public event Action<PrepararCustomPoseOnEditMode> onPoseLoaded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_customInteractionFollower == null)
			{
				throw new ArgumentNullException("m_customInteractionFollower", "m_customInteractionFollower null reference.");
			}
			m_AnimController = this.GetComponentEnRoot<BaseFemalePoseLoader>();
			if (m_AnimController == null)
			{
				throw new ArgumentNullException("m_AnimController", "m_AnimController null reference.");
			}
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			if (m_customInteraccion == null)
			{
				throw new ArgumentNullException("m_customPoseRootTransform", "m_customPoseRootTransform null reference.");
			}
			m_PartesExpuestaDeInteraccion = GetComponent<IPartesExpuestaDeInteraccion>();
			if (m_PartesExpuestaDeInteraccion == null)
			{
				throw new ArgumentNullException("m_PartesExpuestaDeInteraccion", "m_PartesExpuestaDeInteraccion null reference.");
			}
			m_GizmosDeSkeleton = GetComponentInChildren<GizmosDeSkeleton>();
			if (m_GizmosDeSkeleton == null)
			{
				throw new ArgumentNullException("m_GizmosDeSkeleton", "m_GizmosDeSkeleton null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			GizmoDeBoneRMInfo[] componentsInChildren = GetComponentsInChildren<GizmoDeBoneRMInfo>();
			m_GizmoDeHumanBone = componentsInChildren.ToDictionary((GizmoDeBoneRMInfo g) => (esMusculo: g.esMusculo, isHumanBone: g.isHumanBone, (int)g.humanBone));
			m_ownName = m_interacciones.interaccionesPrimariasBases.First((InteraccionDeCharacter interData) => interData.instancia == m_customInteraccion).id.GetInteractionPrimariaName();
		}

		public bool TryGetGizmoDeBoneRMInfo(bool esMusculo, bool isHumanBone, HumanBodyBones humanBone, out GizmoDeBoneRMInfo g)
		{
			return m_GizmoDeHumanBone.TryGetValue((esMusculo, isHumanBone, (int)humanBone), out g);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.desactivandoSkeleton += Instance_desactivandoSkeleton;
				Singleton<SkeletonEditorMode>.instance.activandoSkeleton += Instance_activandoSkeleton;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.desactivandoSkeleton -= Instance_desactivandoSkeleton;
				Singleton<SkeletonEditorMode>.instance.activandoSkeleton -= Instance_activandoSkeleton;
			}
		}

		private void Instance_desactivandoSkeleton(GizmosDeSkeleton arg1, SkeletonEditorMode arg2)
		{
		}

		private void Instance_activandoSkeleton(GizmosDeSkeleton arg1, SkeletonEditorMode arg2)
		{
			if (m_GizmosDeSkeleton == arg1)
			{
				m_flagDoActivacion = true;
			}
		}

		public override void OnUpdateEvent1()
		{
		}

		public override void OnUpdateEvent2()
		{
			if (!m_flagDoActivacion)
			{
				return;
			}
			try
			{
				DoActivacion(isSafeFromCurrentState: true, transicionar: true);
			}
			finally
			{
				m_flagDoActivacion = false;
			}
		}

		public void SetCustomPoseSkeletonToCurrentAnimationPose()
		{
			InteraccionPrimariaBase interaccionPrimariaBase = m_interacciones.ObtenerFirstEjecutandosePrimaria()?.instancia as InteraccionPrimariaBase;
			if (interaccionPrimariaBase == m_customInteraccion)
			{
				throw new InvalidOperationException("no se puede modificar skelton si ya esta cargado");
			}
			Transform sorceSkeleton;
			Transform sorceOverrideRootPose;
			if (interaccionPrimariaBase == null)
			{
				sorceSkeleton = m_AnimController.character.rootBoneTransform;
				sorceOverrideRootPose = null;
			}
			else
			{
				sorceSkeleton = interaccionPrimariaBase.interactionRootBone;
				sorceOverrideRootPose = interaccionPrimariaBase.interactionRootBone;
			}
			TransferPose(sorceSkeleton, m_customInteraccion.interactionRootBone, m_AnimController.character.rootBoneTransform.lossyScale, sorceOverrideRootPose);
			this.onPoseLoaded?.Invoke(this);
		}

		public void SetCustomPoseSkeletonToCurrentSkeletonPose()
		{
			InteraccionPrimariaBase interaccionPrimariaBase = m_interacciones.ObtenerFirstEjecutandosePrimaria()?.instancia as InteraccionPrimariaBase;
			if (interaccionPrimariaBase == m_customInteraccion)
			{
				throw new InvalidOperationException("no se puede modificar skelton si ya esta cargado");
			}
			Transform rootBoneTransform;
			Transform sorceOverrideRootPose;
			if (interaccionPrimariaBase == null)
			{
				rootBoneTransform = m_AnimController.character.rootBoneTransform;
				sorceOverrideRootPose = null;
			}
			else
			{
				rootBoneTransform = m_AnimController.character.rootBoneTransform;
				sorceOverrideRootPose = interaccionPrimariaBase.interactionRootBone;
			}
			TransferPose(rootBoneTransform, m_customInteraccion.interactionRootBone, m_AnimController.character.rootBoneTransform.lossyScale, sorceOverrideRootPose);
			this.onPoseLoaded?.Invoke(this);
		}

		private void DoActivacion(bool isSafeFromCurrentState, bool transicionar)
		{
			InteraccionPrimariaBase interaccionPrimariaBase = m_interacciones.ObtenerFirstEjecutandosePrimaria()?.instancia as InteraccionPrimariaBase;
			transicionar &= interaccionPrimariaBase != null;
			m_PartesExpuestaDeInteraccion.usarEspuestasCalculadas = true;
			m_PartesExpuestaDeInteraccion.ReemplazarPartesExponiendo(null);
			bool isTurnedAround;
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.CurrentGoTo(m_AnimController.character.animatorRootMotionTransform, out isTurnedAround);
			if (m_AnimController.currentPose != TipoDePose.custom)
			{
				if (goTo == null || goTo.esDefault)
				{
					m_customInteractionFollower.enabled = true;
					m_customInteractionFollower.Follow();
				}
				else
				{
					m_customInteractionFollower.enabled = false;
					m_customInteractionFollower.transform.SetPositionAndRotation(goTo.transform.position, goTo.transform.rotation);
				}
				SetCustomPoseSkeletonToCurrentSkeletonPose();
				ConfiguracionDePoscionSexual configuracionDePoscionSexual = m_AnimController.current?.config;
				LoadAplicarEffectorConfigDeBone[] componentsInChildren = GetComponentsInChildren<LoadAplicarEffectorConfigDeBone>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].LoadConfigFromInteraction(interaccionPrimariaBase, configuracionDePoscionSexual);
				}
				ReusableMusclesConfig muscleConfig = configuracionDePoscionSexual?.musclesConfig ?? Singleton<FemalePosesConfigs>.instance.GetConfig(TipoDePose.dePieRigida).musclesConfig;
				LoadAplicarMuscleConfigDeBone[] componentsInChildren2 = GetComponentsInChildren<LoadAplicarMuscleConfigDeBone>();
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].LoadConfigFromMuscleConfig(muscleConfig);
				}
				m_customInteraccion.ForzarEjecucion(-1f, 1f, 1f, 1f, terminarDeInmediatoEjecutandosen: true, transicionar);
			}
		}

		private static void TransferPose(Transform sorceSkeleton, Transform targetSkeleton, Vector3 skeletonLossyScale, Transform sorceOverrideRootPose)
		{
			targetSkeleton.localScale = skeletonLossyScale;
			if (sorceOverrideRootPose == null)
			{
				targetSkeleton.SetPositionAndRotation(sorceSkeleton.position, sorceSkeleton.rotation);
			}
			else
			{
				targetSkeleton.SetPositionAndRotation(sorceOverrideRootPose.position, sorceOverrideRootPose.rotation);
			}
			TransferChildrenPose(sorceSkeleton, targetSkeleton);
		}

		private static void TransferChildrenPose(Transform sorce, Transform target)
		{
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
			for (int i = 0; i < target.childCount; i++)
			{
				Transform child = target.GetChild(i);
				if (dictionary.ContainsKey(child.name))
				{
					Debug.LogError("Bone: " + target.name + " tiene hijos con nombre repetido: " + child.name, target);
				}
				else
				{
					dictionary.Add(child.name, child);
				}
			}
			for (int j = 0; j < sorce.childCount; j++)
			{
				Transform child2 = sorce.GetChild(j);
				if (dictionary.TryGetValue(child2.name, out var value))
				{
					value.SetPositionAndRotation(child2.position, child2.rotation);
					TransferChildrenPose(child2, value);
				}
			}
		}
	}
}
