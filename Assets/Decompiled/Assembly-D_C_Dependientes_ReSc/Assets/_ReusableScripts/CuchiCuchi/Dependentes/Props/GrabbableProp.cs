using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public class GrabbableProp : AplicableBehaviour, IGrabableProp, GuiaDeGrabbableProp.IHandler
	{
		public delegate void OnStadoChangedHandler(GrabbablePropEstado current, GrabbablePropEstado last, GrabbableProp sender);

		private class RequiresHandPostionFix
		{
			public bool req;
		}

		[Header("Prop")]
		[SerializeField]
		protected Transform m_root;

		[SerializeField]
		protected Transform m_armatureRoot;

		[SerializeField]
		private InteraccionSegundariaBase m_interaccionR;

		[SerializeField]
		private bool m_scaleWithMainCharacter = true;

		[SerializeField]
		private bool m_alwaysFollowHandBoneOnGrabbed;

		[SerializeField]
		private float m_defaultLocalLargo = 0.1f;

		[SerializeField]
		[ReadOnlyUI]
		private GrabbablePropEstado m_Estado;

		[SerializeField]
		[ReadOnlyUI]
		private Side m_GrabbedBySide;

		[SerializeField]
		private GameObject m_DisabledRootPhyscis;

		[SerializeField]
		private GameObject m_EnabledExtraPhyscis;

		[SerializeField]
		private GameObject m_EnabledNotGrabbedExtraPhyscis;

		[SerializeField]
		protected Quaternion m_poserRtoationOffset = Quaternion.identity;

		[SerializeField]
		[ReadOnlyUI]
		private InteractionTarget m_handTargetR;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_handTargetPivotR;

		private GlobalUpdater.Corrutina m_SetGrabbedHierarchyDelayedCorutina;

		private GlobalUpdater.Corrutina m_TrackHandModeCorutina;

		private GlobalUpdater.Corrutina m_followPoserOnGrabbingCorutina;

		private GlobalUpdater.Corrutina m_followBoneHandCorutina;

		private GlobalUpdater.Corrutina m_FollowMuscleHadCorutina;

		private Vector3 m_RootPositonFromPivotR;

		private Quaternion m_RootRotationFromPivotR;

		private Vector3 m_PivotRPositionFromRoot;

		private Quaternion m_PivotRRotationFromRoot;

		private Vector3 m_handRDefaultLocalPosition;

		private Quaternion m_handRDefaultLocalRotation;

		private Vector3 m_pivotRDefaultLocalPosition;

		private Quaternion m_pivotRDefaultLocalRotation;

		private GrabbablePropEstado m_LastEstado;

		private CoroutineCapsule m_CheckForCharScaleCoroutine;

		[Header("Grabbing")]
		public GameObject guiaPrefab;

		[SerializeField]
		private GuiaDeGrabbableProp m_guia;

		[SerializeField]
		private Transform m_grabbingTrasfrom;

		[SerializeField]
		[ReadOnlyUI]
		private Interaccion m_ejecutandose;

		[SerializeField]
		[ReadOnlyUI]
		private AgarranteObjeto m_agarrando;

		public virtual Transform physcisRoot => null;

		public virtual Transform skeletonRoot => m_root;

		public virtual float worldLength => m_root.localScale.Escala() * m_defaultLocalLargo;

		public InteractionTarget handRInteractionTarget => m_handTargetR;

		public bool? alwaysFollowHandBoneOnGrabbedOverride { get; set; }

		public GrabbablePropEstado estado => m_Estado;

		public Side grabbedBySide => m_GrabbedBySide;

		public GameObject notGrabedPhysics => m_DisabledRootPhyscis;

		public AgarranteObjeto agarradoPor => m_agarrando;

		bool GuiaDeGrabbableProp.IHandler.interactable => true;

		public event OnStadoChangedHandler onStadoChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CheckForCharScaleCoroutine = new CoroutineCapsule(CheckForCharacterScaleRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			if (m_root == null)
			{
				throw new ArgumentNullException("m_root", "m_root null reference.");
			}
			if (m_armatureRoot == null)
			{
				throw new ArgumentNullException("m_armatureRoot", "m_armatureRoot null reference.");
			}
			m_DisabledRootPhyscis.SetActive(value: false);
			m_EnabledExtraPhyscis.SetActive(value: false);
			m_DisabledRootPhyscis.SetActive(value: true);
			m_EnabledExtraPhyscis.SetActive(value: true);
			m_EnabledNotGrabbedExtraPhyscis.SetActive(value: true);
			m_EnabledNotGrabbedExtraPhyscis.SetActive(value: true);
			if (m_interaccionR == null)
			{
				throw new ArgumentNullException("m_interaccionR", "m_interaccionR null reference.");
			}
			if (m_EnabledExtraPhyscis == null)
			{
				throw new ArgumentNullException("m_afterGrabbing", "m_afterGrabbing null reference.");
			}
			if (m_DisabledRootPhyscis == null)
			{
				throw new ArgumentNullException("m_beforeGrabbing", "m_beforeGrabbing null reference.");
			}
			m_handTargetR = m_interaccionR.GetComponentInChildren<InteractionTarget>();
			m_handTargetPivotR = m_handTargetR.pivot;
			if (m_handTargetPivotR == null)
			{
				throw new ArgumentNullException("m_handTargetPivotR", "m_handTargetPivotR null reference.");
			}
			m_RootPositonFromPivotR = m_handTargetPivotR.InverseTransformPoint(m_root.position);
			m_RootRotationFromPivotR = Quaternion.Inverse(m_handTargetPivotR.rotation) * m_root.rotation;
			m_PivotRPositionFromRoot = m_root.InverseTransformPoint(m_handTargetPivotR.position);
			m_PivotRRotationFromRoot = Quaternion.Inverse(m_root.rotation) * m_handTargetPivotR.rotation;
			m_handRDefaultLocalPosition = m_handTargetR.transform.localPosition;
			m_handRDefaultLocalRotation = m_handTargetR.transform.localRotation;
			m_pivotRDefaultLocalPosition = m_handTargetR.transform.InverseTransformPoint(m_handTargetPivotR.position);
			m_pivotRDefaultLocalRotation = Quaternion.Inverse(m_handTargetR.transform.rotation) * m_handTargetPivotR.rotation;
			AwakeGrabbingLogic();
		}

		private void AwakeGrabbingLogic()
		{
			if (guiaPrefab == null)
			{
				throw new ArgumentNullException("guiaPrefab", "guiaPrefab null reference.");
			}
			if (m_guia == null)
			{
				throw new ArgumentNullException("m_guia", "m_guia null reference.");
			}
			Renderer component = guiaPrefab.GetComponent<Renderer>();
			m_guia.Init(this, component, m_guia.config, Singleton<DrawOnTopGuiasDeProps>.instance.drawOnTopOR.ObtenerModificadorNotNull(m_guia), m_grabbingTrasfrom, m_grabbingTrasfrom);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Sub(m_interaccionR);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Drop();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			SetNotGrabbedHierarchy();
		}

		public virtual void Drop()
		{
			if (m_interaccionR != null)
			{
				if (m_interaccionR.ejecutandose)
				{
					m_interaccionR.Detener(force: true);
				}
				UnSub(m_interaccionR);
			}
		}

		private void Sub(InteraccionSegundariaBase inter)
		{
			UnSub(inter);
			if (inter != null)
			{
				inter.comenzada += M_interaccion_comenzada;
				inter.justAntesDeDetener += M_interaccion_justAntesDeDetener;
			}
		}

		private void UnSub(InteraccionSegundariaBase inter)
		{
			if (inter != null)
			{
				inter.comenzada -= M_interaccion_comenzada;
				inter.justAntesDeDetener -= M_interaccion_justAntesDeDetener;
			}
		}

		private void UnSubAndDetener(InteraccionSegundariaBase inter)
		{
			if (inter != null)
			{
				UnSub(inter);
				if (inter.ejecutandose)
				{
					inter.Detener(force: true);
				}
			}
		}

		private void M_interaccion_comenzada(Interaccion obj)
		{
			if (obj == m_interaccionR)
			{
				OnGrabedR(obj);
				return;
			}
			throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
		}

		private void M_interaccion_justAntesDeDetener(Interaccion obj)
		{
			if (obj == m_interaccionR)
			{
				OnDropedR(obj);
				return;
			}
			throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
		}

		protected virtual void OnGrabedR(Interaccion obj)
		{
			SetGrabbedHierarchy(Side.R, obj, m_poserRtoationOffset, smoothHandRotOffset: true, 0f, 1f);
		}

		protected virtual void OnGrabedL(Interaccion obj)
		{
			throw new NotImplementedException();
		}

		protected virtual void OnDropedR(Interaccion obj)
		{
			SetNotGrabbedHierarchy();
		}

		protected virtual void OnDropedL(Interaccion obj)
		{
			throw new NotImplementedException();
		}

		protected virtual void Pre_SetNotGrabbedHierarchy()
		{
		}

		protected virtual void On_SetNotGrabbedHierarchy(Vector3 pos, Quaternion rot, Vector3 scale)
		{
		}

		protected virtual void Post_SetNotGrabbedHierarchy()
		{
		}

		protected void SetNotGrabbedHierarchy()
		{
			m_GrabbedBySide = Side.none;
			UnSubAndDetener(m_interaccionR);
			Sub(m_interaccionR);
			DejarDeSostener();
			m_followBoneHandCorutina?.Stop();
			m_followBoneHandCorutina = null;
			m_FollowMuscleHadCorutina?.Stop();
			m_FollowMuscleHadCorutina = null;
			m_followPoserOnGrabbingCorutina?.Stop();
			m_followPoserOnGrabbingCorutina = null;
			m_TrackHandModeCorutina?.Stop();
			m_TrackHandModeCorutina = null;
			Pre_SetNotGrabbedHierarchy();
			Vector3 position = m_root.position;
			Quaternion rotation = m_root.rotation;
			Vector3 vector = (m_scaleWithMainCharacter ? (((CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character != null) ? CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala : 1f) * Vector3.one) : Vector3.one);
			m_EnabledExtraPhyscis.transform.parent = m_root;
			m_EnabledNotGrabbedExtraPhyscis.transform.parent = m_root;
			m_root.parent = base.transform;
			m_interaccionR.transform.parent = m_root;
			m_interaccionR.transform.SetPositionAndRotation(position, rotation);
			m_interaccionR.transform.localScale = Vector3.one * (1f / vector.Escala());
			m_handTargetR.transform.SetLocalPositionAndRotation(m_handRDefaultLocalPosition, m_handRDefaultLocalRotation);
			m_handTargetPivotR.transform.SetPositionAndRotation(m_root.TransformPoint(m_PivotRPositionFromRoot), m_root.rotation * m_PivotRRotationFromRoot);
			m_handTargetPivotR.localScale = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala / m_interaccionR.transform.lossyScale.Escala() * Vector3.one;
			m_DisabledRootPhyscis.transform.parent = base.transform;
			m_DisabledRootPhyscis.transform.SetPositionAndRotation(position, rotation);
			m_DisabledRootPhyscis.transform.localScale = vector;
			On_SetNotGrabbedHierarchy(position, rotation, vector);
			m_EnabledNotGrabbedExtraPhyscis.SetActive(value: false);
			m_EnabledExtraPhyscis.SetActive(value: false);
			m_DisabledRootPhyscis.SetActive(value: true);
			m_root.parent = m_DisabledRootPhyscis.transform;
			m_root.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			m_root.localScale = Vector3.one;
			Post_SetNotGrabbedHierarchy();
			m_Estado = GrabbablePropEstado.NotGrabbed;
			OnStado();
		}

		protected virtual void Pre_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
		}

		protected virtual void On_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
		}

		protected virtual void Post_SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
		}

		protected void SetGrabbedHierarchyDelayed(Side side, Interaccion obj)
		{
			m_SetGrabbedHierarchyDelayedCorutina?.Stop();
			m_SetGrabbedHierarchyDelayedCorutina = null;
			Pre_SetGrabbedHierarchyDelayed(side, obj);
			m_root.parent = base.transform;
			m_EnabledExtraPhyscis.transform.parent = m_root;
			m_DisabledRootPhyscis.transform.parent = m_root;
			m_EnabledNotGrabbedExtraPhyscis.transform.parent = m_root;
			m_EnabledNotGrabbedExtraPhyscis.SetActive(value: false);
			m_DisabledRootPhyscis.SetActive(value: false);
			m_EnabledExtraPhyscis.SetActive(value: false);
			On_SetGrabbedHierarchyDelayed(side, obj);
			HandControllerV2 componentInChildren = obj.owner.character.GetComponentInChildren<HandControllerV2>();
			componentInChildren.flagForzeNewHandRotationMode = true;
			Transform currentPose = componentInChildren.currentPose;
			switch (side)
			{
			case Side.L:
				throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
			case Side.R:
			{
				m_handTargetPivotR.transform.SetPositionAndRotation(m_root.TransformPoint(m_PivotRPositionFromRoot), m_root.rotation * m_PivotRRotationFromRoot);
				m_handTargetPivotR.localScale = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala / m_interaccionR.transform.lossyScale.Escala() * Vector3.one;
				if (currentPose != null)
				{
					m_handTargetR.transform.SetPositionAndRotation(currentPose.position, currentPose.rotation);
				}
				InteractionTarget handTargetR = m_handTargetR;
				Post_SetGrabbedHierarchyDelayed(side, obj);
				m_SetGrabbedHierarchyDelayedCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateBeforePupetMaster, this, SetGrabbedHierarchyDelayedRutina(componentInChildren, side, currentPose, obj, handTargetR));
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		protected virtual void Pre_SetGrabbedHierarchy(Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
		}

		protected virtual void On_SetGrabbedHierarchy(Rigidbody muscleRigid, Vector3 pos, Quaternion rot, Vector3 scale, Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
		}

		protected virtual void Post_SetGrabbedHierarchy(Rigidbody muscleRigid, Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
		}

		protected void SetGrabbedHierarchy(Side side, Interaccion obj, Quaternion handRotOffset, bool smoothHandRotOffset, float poseInSmothTime, float resetHandUserPosesSmoothTime)
		{
			m_GrabbedBySide = Side.none;
			m_followBoneHandCorutina?.Stop();
			m_followBoneHandCorutina = null;
			m_FollowMuscleHadCorutina?.Stop();
			m_FollowMuscleHadCorutina = null;
			m_SetGrabbedHierarchyDelayedCorutina?.Stop();
			m_SetGrabbedHierarchyDelayedCorutina = null;
			m_followPoserOnGrabbingCorutina?.Stop();
			m_followPoserOnGrabbingCorutina = null;
			m_TrackHandModeCorutina?.Stop();
			m_TrackHandModeCorutina = null;
			Pre_SetGrabbedHierarchy(side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
			Muscle muscle = null;
			Rigidbody rigidbody = null;
			ICharacter character = obj.owner.character;
			muscle = character.GetComponentInChildren<PuppetMaster>()?.GetMuscle(side, Muscle.GroupCompleto.Hand);
			rigidbody = muscle?.rigidbody;
			Vector3 position = m_DisabledRootPhyscis.transform.position;
			Quaternion rotation = m_DisabledRootPhyscis.transform.rotation;
			Vector3 vector = (m_scaleWithMainCharacter ? Vector3.one : (Vector3.one * (1f / character.escala)));
			HandControllerV2 componentInChildren = obj.owner.character.GetComponentInChildren<HandControllerV2>();
			componentInChildren.flagForzeNewHandRotationMode = true;
			Transform currentPose = componentInChildren.currentPose;
			switch (side)
			{
			case Side.L:
				throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
			case Side.R:
			{
				Vector3 position2 = m_handTargetR.transform.position;
				Quaternion rotation2 = m_handTargetR.transform.rotation;
				obj.transform.parent = base.transform;
				obj.transform.SetPositionAndRotation(position, rotation);
				obj.transform.localScale = Vector3.one;
				m_handTargetPivotR.localScale = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala / m_interaccionR.transform.lossyScale.Escala() * Vector3.one;
				m_handTargetR.transform.SetPositionAndRotation(position2, rotation2);
				GetRootPoseFromHand(rigidbody.transform, side, m_handTargetR, out var rootPosition, out var rootRotation);
				m_root.parent = rigidbody.transform;
				m_root.transform.localScale = vector;
				m_root.transform.SetPositionAndRotation(rootPosition, rootRotation);
				m_EnabledExtraPhyscis.transform.parent = rigidbody.transform;
				m_EnabledExtraPhyscis.transform.localScale = vector;
				m_EnabledExtraPhyscis.transform.SetPositionAndRotation(rootPosition, rootRotation);
				if (poseInSmothTime <= 0f && currentPose != null)
				{
					m_handTargetR.transform.SetPositionAndRotation(currentPose.position, currentPose.rotation);
				}
				m_followPoserOnGrabbingCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateBeforePupetMaster, this, FollowCurrentPoserRutine(componentInChildren, m_handTargetR, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime));
				m_TrackHandModeCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateAfterCameraController, this, TrackHandModeRutine(componentInChildren, m_interaccionR));
				RequiresHandPostionFix requires = new RequiresHandPostionFix();
				m_followBoneHandCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateAfterCameraController, this, FollowBoneHandRutine(character, requires, m_root, muscle.target, m_root.localPosition, m_root.localRotation));
				m_FollowMuscleHadCorutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, FollowMuscleHadRutine(requires, m_root, rigidbody.transform, m_root.localPosition, m_root.localRotation));
				m_DisabledRootPhyscis.transform.parent = m_root;
				m_EnabledNotGrabbedExtraPhyscis.SetActive(value: false);
				m_DisabledRootPhyscis.SetActive(value: false);
				m_EnabledExtraPhyscis.SetActive(value: true);
				On_SetGrabbedHierarchy(rigidbody, position, rotation, vector, side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
				Post_SetGrabbedHierarchy(rigidbody, side, obj, handRotOffset, smoothHandRotOffset, poseInSmothTime, resetHandUserPosesSmoothTime);
				m_GrabbedBySide = side;
				m_Estado = GrabbablePropEstado.Grabbed;
				OnStado();
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		protected virtual void Pre_SetNotGrabbedButActivatedHierarchy(Interaccion obj, object attachedTo)
		{
		}

		protected virtual void On_SetNotGrabbedButActivatedHierarchy(Vector3 pos, Quaternion rot, Vector3 scale, Interaccion obj, object attachedTo)
		{
		}

		protected virtual void Post_SetNotGrabbedButActivatedHierarchy(Interaccion obj, object attachedTo)
		{
		}

		protected void SetNotGrabbedButActivatedHierarchy(Interaccion obj, object attachedTo)
		{
			m_GrabbedBySide = Side.none;
			DejarDeSostener();
			m_followBoneHandCorutina?.Stop();
			m_followBoneHandCorutina = null;
			m_FollowMuscleHadCorutina?.Stop();
			m_FollowMuscleHadCorutina = null;
			m_followPoserOnGrabbingCorutina?.Stop();
			m_followPoserOnGrabbingCorutina = null;
			m_TrackHandModeCorutina?.Stop();
			m_TrackHandModeCorutina = null;
			Pre_SetNotGrabbedButActivatedHierarchy(obj, attachedTo);
			Vector3 position = m_root.position;
			Quaternion rotation = m_root.rotation;
			Vector3 vector = (m_scaleWithMainCharacter ? (CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala * Vector3.one) : Vector3.one);
			m_EnabledExtraPhyscis.transform.parent = m_root;
			m_DisabledRootPhyscis.transform.parent = m_root;
			m_EnabledNotGrabbedExtraPhyscis.transform.parent = m_root;
			m_root.parent = base.transform;
			m_interaccionR.transform.parent = m_root;
			m_interaccionR.transform.SetPositionAndRotation(position, rotation);
			m_interaccionR.transform.localScale = Vector3.one;
			m_handTargetR.transform.SetLocalPositionAndRotation(m_handRDefaultLocalPosition, m_handRDefaultLocalRotation);
			m_handTargetPivotR.transform.SetPositionAndRotation(m_root.TransformPoint(m_PivotRPositionFromRoot), m_root.rotation * m_PivotRRotationFromRoot);
			m_handTargetPivotR.localScale = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala / m_interaccionR.transform.lossyScale.Escala() * Vector3.one;
			m_EnabledNotGrabbedExtraPhyscis.transform.SetPositionAndRotation(position, rotation);
			m_EnabledNotGrabbedExtraPhyscis.transform.localScale = vector;
			On_SetNotGrabbedButActivatedHierarchy(position, rotation, vector, obj, attachedTo);
			m_EnabledExtraPhyscis.SetActive(value: false);
			m_DisabledRootPhyscis.SetActive(value: false);
			m_EnabledNotGrabbedExtraPhyscis.SetActive(value: true);
			Post_SetNotGrabbedButActivatedHierarchy(obj, attachedTo);
			m_Estado = GrabbablePropEstado.NotGrabbedButActivated;
			OnStado();
		}

		private void OnStado()
		{
			if (m_Estado != m_LastEstado)
			{
				try
				{
					this.onStadoChanged?.Invoke(m_Estado, m_LastEstado, this);
				}
				finally
				{
					m_LastEstado = m_Estado;
				}
			}
		}

		private IEnumerator CheckForCharacterScaleRutine()
		{
			WaitForSeconds w = new WaitForSeconds(3f.Random(0.2f));
			while (true)
			{
				if (m_scaleWithMainCharacter && m_Estado == GrabbablePropEstado.NotGrabbed && m_DisabledRootPhyscis != null && CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character != null)
				{
					m_DisabledRootPhyscis.transform.localScale = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.escala * Vector3.one;
				}
				yield return w;
			}
		}

		protected virtual bool FollowHandBone()
		{
			return false;
		}

		private IEnumerator FollowBoneHandRutine(ICharacter grabedBy, RequiresHandPostionFix requires, Transform toyRoot, Transform handBone, Vector3 localPosition, Quaternion localRotation)
		{
			ICharacterControllerChar caminante = grabedBy as ICharacterControllerChar;
			bool puedeCaminar = caminante != null;
			while (m_Estado == GrabbablePropEstado.Grabbed && toyRoot != null && handBone != null)
			{
				if ((alwaysFollowHandBoneOnGrabbedOverride.HasValue ? alwaysFollowHandBoneOnGrabbedOverride.Value : m_alwaysFollowHandBoneOnGrabbed) || FollowHandBone() || (puedeCaminar && caminante.movingOnDirection.sqrMagnitude > 1E-06f))
				{
					toyRoot.SetPositionAndRotation(handBone.TransformPoint(localPosition), handBone.rotation * localRotation);
					requires.req = true;
				}
				yield return null;
			}
		}

		private IEnumerator FollowMuscleHadRutine(RequiresHandPostionFix requires, Transform toyRoot, Transform handMuscle, Vector3 localPosition, Quaternion localRotation)
		{
			while (m_Estado == GrabbablePropEstado.Grabbed)
			{
				if (requires.req && handMuscle != null && toyRoot != null)
				{
					toyRoot.SetPositionAndRotation(handMuscle.TransformPoint(localPosition), handMuscle.rotation * localRotation);
				}
				requires.req = false;
				yield return null;
			}
		}

		private IEnumerator TrackHandModeRutine(HandControllerV2 controller, Interaccion grabInter)
		{
			while (controller != null && controller.enabled)
			{
				yield return null;
			}
			if (grabInter != null)
			{
				grabInter.Detener(force: true);
			}
		}

		private IEnumerator FollowCurrentPoserRutine(HandControllerV2 controller, InteractionTarget grabInterTarget, Quaternion handRotOffset, bool smoothHandRotOffset, float inSmoothTime, float resetHandUserPosesSmoothTime)
		{
			Quaternion currentOffset = Quaternion.identity;
			if (!smoothHandRotOffset)
			{
				currentOffset = handRotOffset;
			}
			float startTime = Time.time;
			while (m_Estado == GrabbablePropEstado.Grabbed)
			{
				Transform currentPose = controller.currentPose;
				if (currentPose == null)
				{
					break;
				}
				if (!ExtendedMonoBehaviour.AlmostEqual(currentOffset, handRotOffset))
				{
					currentOffset = Quaternion.RotateTowards(currentOffset, handRotOffset, Time.deltaTime * 180f);
				}
				float num = ((inSmoothTime <= 0f) ? 1f : Mathf.InverseLerp(0f, inSmoothTime, Time.time - startTime));
				if (num >= 1f)
				{
					grabInterTarget.transform.SetPositionAndRotation(currentPose.position, currentPose.rotation * currentOffset);
				}
				else
				{
					Vector3 position = Vector3.Lerp(grabInterTarget.transform.position, currentPose.position, num);
					Quaternion rotation = Quaternion.Slerp(grabInterTarget.transform.rotation, currentPose.rotation * currentOffset, num);
					grabInterTarget.transform.SetPositionAndRotation(position, rotation);
				}
				if (resetHandUserPosesSmoothTime >= 0f)
				{
					float num2 = Mathf.InverseLerp(0f, resetHandUserPosesSmoothTime, Time.time - startTime);
					Vector2 viewportPosition = controller.handCameraController.viewPortPositionContainer.viewportPosition;
					Vector2 viewportLookAtPosition = controller.handCameraController.viewPortPositionContainer.viewportLookAtPosition;
					float depthPosition = controller.handCameraController.depthPositionContainer.depthPosition;
					controller.handCameraController.viewPortPositionContainer.viewportPosition = Vector2.Lerp(viewportPosition, controller.GetCurrentInitialViewPosition(), num2);
					controller.handCameraController.viewPortPositionContainer.viewportLookAtPosition = Vector2.Lerp(viewportLookAtPosition, new Vector2(0.5f, 0.6f), num2);
					controller.handCameraController.depthPositionContainer.depthPosition = Mathf.Lerp(depthPosition, 0f, num2);
					if (num2 >= 1f)
					{
						resetHandUserPosesSmoothTime = -1f;
					}
				}
				yield return null;
			}
		}

		private void GetHandPoseFromRoot(Transform root, Side side, InteractionTarget grabInterTarget, out Vector3 handPosition, out Quaternion handRotation)
		{
			switch (side)
			{
			case Side.L:
				throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
			case Side.R:
				GetHandPoseFromRoot(root, m_PivotRPositionFromRoot, m_PivotRRotationFromRoot, grabInterTarget, m_handRDefaultLocalPosition, m_handRDefaultLocalRotation, out handPosition, out handRotation);
				break;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		private void GetRootPoseFromHand(Transform hand, Side side, InteractionTarget grabInterTarget, out Vector3 rootPosition, out Quaternion rootRotation)
		{
			switch (side)
			{
			case Side.L:
				throw new NotImplementedException("falta desarrollar interaccion con mano izquierda");
			case Side.R:
				GetRootPoseFromHand(hand, m_scaleWithMainCharacter, m_RootPositonFromPivotR, m_RootRotationFromPivotR, grabInterTarget, m_pivotRDefaultLocalPosition, m_pivotRDefaultLocalRotation, out rootPosition, out rootRotation);
				break;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		private static void GetHandPoseFromRoot(Transform root, Vector3 HandPivotPositionFromRoot, Quaternion HandPivotRotationFromRoot, InteractionTarget grabInterTarget, Vector3 handDefaultLocalPosition, Quaternion handDefaultLocalRotation, out Vector3 handPosition, out Quaternion handRotation)
		{
			Quaternion quaternion = root.rotation * HandPivotRotationFromRoot;
			handPosition = Matrix4x4.TRS(root.transform.TransformPoint(HandPivotPositionFromRoot), quaternion, grabInterTarget.pivot.lossyScale).MultiplyPoint3x4(handDefaultLocalPosition);
			handRotation = quaternion * handDefaultLocalRotation;
		}

		private static void GetRootPoseFromHand(Transform hand, bool usesPivotScale, Vector3 RootPositonFromHandPivot, Quaternion RootRotationFromHandPivot, InteractionTarget grabInterTarget, Vector3 pivotDefaultLocalPosition, Quaternion pivotDefaultLocalRotation, out Vector3 rootPosition, out Quaternion rootRotation)
		{
			Quaternion quaternion = hand.rotation * pivotDefaultLocalRotation;
			rootPosition = Matrix4x4.TRS(hand.TransformPoint(pivotDefaultLocalPosition), quaternion, usesPivotScale ? grabInterTarget.pivot.lossyScale : Vector3.one).MultiplyPoint3x4(RootPositonFromHandPivot);
			rootRotation = quaternion * RootRotationFromHandPivot;
		}

		private IEnumerator SetGrabbedHierarchyDelayedRutina(HandControllerV2 controller, Side side, Transform currentPoser, Interaccion obj, InteractionTarget grabInterTarget)
		{
			bool GrabInteractionTargetEstaEnToy = false;
			GetHandPoseFromRoot(m_root, side, grabInterTarget, out var handPosition, out var handRotation);
			float distance = Vector3.Distance(grabInterTarget.transform.position, handPosition);
			float angle = Quaternion.Angle(grabInterTarget.transform.rotation, handRotation);
			while (!GrabInteractionTargetEstaEnToy)
			{
				bool flag = ExtendedMonoBehaviour.AlmostEqual(handPosition, grabInterTarget.transform.position);
				bool flag2 = ExtendedMonoBehaviour.AlmostEqual(handRotation, grabInterTarget.transform.rotation);
				GrabInteractionTargetEstaEnToy = flag && flag2;
				Vector3 position = Vector3.MoveTowards(grabInterTarget.transform.position, handPosition, Time.deltaTime * distance * 3f);
				Quaternion rotation = Quaternion.RotateTowards(grabInterTarget.transform.rotation, handRotation, Time.deltaTime * angle * 3f);
				grabInterTarget.transform.SetPositionAndRotation(position, rotation);
				yield return null;
				GetHandPoseFromRoot(m_root, side, grabInterTarget, out handPosition, out handRotation);
			}
			if (obj?.owner?.character == null)
			{
				controller.activador.activated = false;
				SetNotGrabbedHierarchy();
			}
			else if (currentPoser != null)
			{
				Quaternion handRotOffset = Quaternion.Inverse(currentPoser.rotation) * handRotation;
				SetGrabbedHierarchy(side, obj, handRotOffset, smoothHandRotOffset: false, 0.5f, -1f);
			}
		}

		bool GuiaDeGrabbableProp.IHandler.PuedeEfectuarInteraccionPara(AgarranteObjeto agarrante)
		{
			return GetInteraccion(agarrante)?.owner != null;
		}

		private Interaccion GetInteraccion(AgarranteObjeto agarrante)
		{
			Side side = ((agarrante is ISidedAgarranteObjeto sidedAgarranteObjeto) ? sidedAgarranteObjeto.side : Side.none);
			switch (side)
			{
			case Side.none:
				return null;
			case Side.L:
				Debug.LogException(new NotImplementedException("aun no es compatible copn interaccion de mano izquierda"));
				return null;
			case Side.R:
				return m_interaccionR;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		IEnumerator GuiaDeGrabbableProp.IHandler.EfectuarInteraccion(AgarranteObjeto agarrante)
		{
			Interaccion interaccion = GetInteraccion(agarrante);
			if (!(interaccion == null))
			{
				while (agarrante.character != interaccion.owner.character)
				{
					yield return null;
				}
				DejarDeSostener();
				m_agarrando = agarrante;
				Sostener();
				m_ejecutandose = interaccion;
				interaccion.ForzarEjecucion(-1f, float.MaxValue, 1f, 1f, terminarDeInmediatoEjecutandosen: true, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
		}

		private void DejarDeSostener()
		{
			if (m_agarrando != null)
			{
				m_agarrando.DejarDeSostener();
			}
			m_agarrando = null;
		}

		private void Sostener()
		{
			m_agarrando.Sostener(m_guia);
		}

		void GuiaDeGrabbableProp.IHandler.Stop()
		{
			if (base.isAwaken)
			{
				if (m_ejecutandose != null && m_ejecutandose.ejecutandose)
				{
					m_ejecutandose.Detener(force: true);
				}
				m_ejecutandose = null;
			}
		}
	}
}
