using System;
using System.Linq;
using Assets.Base.Behaviours.Runtime;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.HighHeelScripts
{
	public sealed class FemaleHighHeelSystem : AplicableBehaviour
	{
		private interface ITransform
		{
			Vector3 position { get; }

			Quaternion rotation { get; set; }

			Vector3 lossyScale { get; }

			Vector3 TransformPoint(Vector3 localPoint);

			Vector3 TransformDirection(Vector3 localDirection);
		}

		private class TransformWrap : ITransform
		{
			private Transform m_tra;

			public Vector3 position => m_tra.position;

			public Vector3 lossyScale => m_tra.lossyScale;

			public Quaternion rotation
			{
				get
				{
					return m_tra.rotation;
				}
				set
				{
					m_tra.rotation = value;
				}
			}

			public TransformWrap(Transform tra)
			{
				m_tra = tra;
			}

			public Vector3 TransformPoint(Vector3 localPoint)
			{
				return m_tra.TransformPoint(localPoint);
			}

			public Vector3 TransformDirection(Vector3 localDirection)
			{
				return m_tra.TransformDirection(localDirection);
			}

			public static implicit operator TransformWrap(Transform tra)
			{
				return new TransformWrap(tra);
			}
		}

		public class BoneEstado : ITransform
		{
			public int id;

			public Vector3 position;

			public Quaternion rotation;

			public Vector3 lossyScale;

			public Matrix4x4 localToWorld;

			public bool setRotation;

			public Quaternion rotationToSet;

			Vector3 ITransform.position => position;

			Quaternion ITransform.rotation
			{
				get
				{
					return rotation;
				}
				set
				{
					rotationToSet = value;
					setRotation = true;
				}
			}

			Vector3 ITransform.lossyScale => lossyScale;

			public Vector3 TransformPoint(Vector3 localPoint)
			{
				return localToWorld.MultiplyPoint3x4(localPoint);
			}

			public Vector3 TransformDirection(Vector3 localDirection)
			{
				return localToWorld.MultiplyVector(localDirection);
			}

			public bool RequiereUpdate()
			{
				return id != Time.frameCount;
			}

			public void Update(Transform bone)
			{
				id = Time.frameCount;
				position = bone.position;
				rotation = bone.rotation;
				lossyScale = bone.lossyScale;
				localToWorld = bone.localToWorldMatrix;
				setRotation = false;
			}

			public void SetEstado(Transform bone)
			{
				if (setRotation)
				{
					Quaternion quaternion = (bone.rotation = rotationToSet);
					rotation = quaternion;
				}
				setRotation = false;
			}
		}

		[Serializable]
		public class Config
		{
			public float velocityMod = 0.025f;

			public float startAngle = 7f;

			public float endAngle = 14f;

			public float noInteractionHeelsUpBonus = 1.05f;

			public float inInteractionHeelsUpBonus = 1f;

			public float inInteractionHandsUpBonus = 1.1f;
		}

		public bool usarHeelUpForPelvisUpOffsetOnInteractions;

		[Range(0f, 1f)]
		public float weight = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_weightModPorLayer = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentWeight;

		public Config config = new Config();

		[SerializeField]
		private IKGrounderManager m_GrounderFBBIKUnificado;

		[ReadOnlyUI]
		[SerializeField]
		private DeteccionDePuntosDeApoyoBase m_DeteccionDePuntosDeApoyoBase;

		[SerializeField]
		private InteractionSystemV3 m_InteractionSystemV3;

		[SerializeField]
		private FullBodyBipedIK m_FullBodyBipedIK;

		[SerializeField]
		private FemaleHighHeelSystem m_otherFemaleHighHeelSystem;

		private FemaleFullBodyBipedIKs m_FemaleFullBodyBipedIKs;

		[ConstraintType(typeof(IToesIKEffector), true)]
		[SerializeField]
		private UnityEngine.Object m_toesIKEffectors;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelsPoseWeightOnInteractionR;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelsPoseWeightOnInteractionL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highToesPoseWeightOnInteractionR;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highToesPoseWeightOnInteractionL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelPoseWeightOnInteractionPelvis;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelPoseHeightModOnInteractionR;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelPoseHeightModOnInteractionL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_highHeelPoseHeightModOnInteractionPelvis;

		[ReadOnlyUI]
		[SerializeField]
		private float m_pelvisToFeetWeight;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_interactionFootRUpWorldOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_interactionFootLUpWorldOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_interactionPelvisUpWorldOffset;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentHeelLocalHeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentToeLocalHeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentHeelPoseWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentToePoseWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_realHeelLocalHeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_realToeLocalHeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_heightOffsetHeelL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_heightOffsetHeelR;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_CalculedHeelRotationL;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_CalculedToeRotationL;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_CalculedHeelRotationR;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_CalculedToeRotationR;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_toeLBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_toeRBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_heelLBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_heelRBone;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_calfLBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_calfRBone;

		private TransformWrap m_toeLWrap;

		private TransformWrap m_toeRWrap;

		private TransformWrap m_heelLWrap;

		private TransformWrap m_heelRWrap;

		private TransformWrap m_calfLWrap;

		private TransformWrap m_calfRWrap;

		[NonSerialized]
		private BoneEstado m_toeLAnim = new BoneEstado();

		[NonSerialized]
		private BoneEstado m_toeRAnim = new BoneEstado();

		[NonSerialized]
		private BoneEstado m_heelLAnim = new BoneEstado();

		[NonSerialized]
		private BoneEstado m_heelRAnim = new BoneEstado();

		[NonSerialized]
		private BoneEstado m_calfLAnim = new BoneEstado();

		[NonSerialized]
		private BoneEstado m_calfRAnim = new BoneEstado();

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentHeelEscala;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentToeEscala;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultHeelHeight;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultToeHeight;

		private ICharacter m_character;

		private Vector3 m_defaultLocalUpdirectionFromCalfL;

		private Vector3 m_defaultLocalUpdirectionFromCalfR;

		private Vector3 m_defaultLocalUpdirectionFromHeelL;

		private Vector3 m_defaultLocalUpdirectionFromHeelR;

		private Vector3 m_defaultLocalUpdirectionFromToeL;

		private Vector3 m_defaultLocalUpdirectionFromToeR;

		private Quaternion m_defaultLocalRotationHeelToToeFromCalfL;

		private Quaternion m_defaultLocalRotationHeelToToeFromCalfR;

		private Vector3 m_defaultLocalRightdirectionFromHeelL;

		private Vector3 m_defaultLocalRightdirectionFromHeelR;

		private Quaternion m_defaultLocalRotationHeelL;

		private Quaternion m_defaultLocalRotationHeelR;

		private Quaternion m_defaultLocalRotationToeL;

		private Quaternion m_defaultLocalRotationToeR;

		private Vector3 m_defaultLocalPositionHeelL;

		private Vector3 m_defaultLocalPositionHeelR;

		private Vector3 m_defaultLocalPositionToeL;

		private Vector3 m_defaultLocalPositionToeR;

		private Vector3 m_animationDownDirectionFromToeL;

		private Vector3 m_animationDownDirectionFromHeelL;

		private Vector3 m_animationDownDirectionFromToeR;

		private Vector3 m_animationDownDirectionFromHeelR;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minAnimationRotationAngleOffsetRightAxisHeelL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minAnimationRotationAngleOffsetRightAxisHeelR;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_animationOffsetHeelR;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_animationOffsetHeelL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRightAxisRotationHeelL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRightAxisRotationHeelR;

		private Vector3 m_HighHeelsLocalDirectionFromHeelR;

		private Vector3 m_HighHeelsLocalDirectionFromHeelL;

		private Vector3 m_HighToesLocalDirectionFromHeelR;

		private Vector3 m_HighToesLocalDirectionFromHeelL;

		private Vector3 m_VirtualHighHeelsLocalDirectionFromHeelR;

		private Vector3 m_VirtualHighHeelsLocalDirectionFromHeelL;

		private Vector3 m_VirtualHighToesLocalDirectionFromHeelR;

		private Vector3 m_VirtualHighToesLocalDirectionFromHeelL;

		private Vector3 m_localPositionVirtualHeelL;

		private Vector3 m_localPositionVirtualHeelR;

		private Vector3 m_localPositionVirtualToeL;

		private Vector3 m_localPositionVirtualToeR;

		[SerializeField]
		private ModificableDeFloat m_heelHeight = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_toeHeight = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_heelPoseWeight = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_toePoseWeight = new ModificableDeFloat(1f);

		private IIKUpdater m_ikUpdater;

		[SerializeField]
		private float m_DebugHeelLocalHeight;

		[SerializeField]
		private float m_DebugToeLocalHeight;

		[SerializeField]
		private float m_DebugHeelPoseWeight = 1f;

		[SerializeField]
		private float m_DebugToePoseWeight = 1f;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateBeforeIKs;

		public override int updateEvent1ExtraCalls => 1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.meshGeneralModsUpdate1;

		public float currentHeelLocalHeight => m_currentHeelLocalHeight;

		public float currentToeLocalHeight => m_currentToeLocalHeight;

		public float currentHeelLocalTotalHeight => m_currentHeelLocalHeight + m_defaultHeelHeight;

		public float currentToeLocalTotalHeight => m_currentToeLocalHeight + m_defaultToeHeight;

		public float currentHeelWorldHeight => m_currentHeelLocalHeight * m_currentHeelEscala;

		public float currentToeWorldHeight => m_currentToeLocalHeight * m_currentToeEscala;

		public float currentHeelWorldTotalHeight => (m_currentHeelLocalHeight + m_defaultHeelHeight) * m_currentHeelEscala;

		public float currentToeWorldTotalHeight => (m_currentToeLocalHeight + m_defaultToeHeight) * m_currentToeEscala;

		public float currentRealHeelWorldHeight => m_realHeelLocalHeight * m_currentHeelEscala;

		public float currentRealToeWorldHeight => m_realToeLocalHeight * m_currentToeEscala;

		public float currentRealHeelLocalHeight => m_realHeelLocalHeight;

		public float currentRealToeLocalHeight => m_realToeLocalHeight;

		public float currentRealHeelWorldTotalHeight => currentRealHeelLocalTotalHeight * m_currentHeelEscala;

		public float currentRealToeWorldTotalHeight => currentRealToeLocalTotalHeight * m_currentToeEscala;

		public float currentRealHeelLocalTotalHeight => m_realHeelLocalHeight + m_defaultHeelHeight;

		public float currentRealToeLocalTotalHeight => m_realToeLocalHeight + m_defaultToeHeight;

		public IKGrounderManager grounderManager => m_GrounderFBBIKUnificado;

		private IToesIKEffector toesIKEffectors
		{
			get
			{
				return m_toesIKEffectors as IToesIKEffector;
			}
			set
			{
				m_toesIKEffectors = value as UnityEngine.Object;
			}
		}

		public Vector3 interactionPelvisUpWorldOffset => m_interactionPelvisUpWorldOffset;

		public Vector3 interactionFootRUpWorldOffset => m_interactionFootRUpWorldOffset;

		public Vector3 interactionFootLUpWorldOffset => m_interactionFootLUpWorldOffset;

		public Transform heelLBone => m_heelLBone;

		public Transform heelRBone => m_heelRBone;

		public Transform toeLBone => m_toeLBone;

		public Transform toeRBone => m_toeRBone;

		public ModificableDeFloat heelHeight => m_heelHeight;

		public ModificableDeFloat toeHeight => m_toeHeight;

		public ModificableDeFloat heelPoseWeight => m_heelPoseWeight;

		public ModificableDeFloat toePoseWeight => m_toePoseWeight;

		public event Action<FemaleHighHeelSystem> highHeelUpdated;

		public event Action<FemaleHighHeelSystem> highHeelHeightUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GrounderFBBIKUnificado = this.GetComponentEnRoot<IKGrounderManager>();
			if (m_GrounderFBBIKUnificado == null)
			{
				throw new ArgumentNullException("m_GrounderFBBIK", "m_GrounderFBBIK null reference.");
			}
			if (!m_GrounderFBBIKUnificado.isAwaken)
			{
				m_GrounderFBBIKUnificado.ManualAwake();
			}
			if (m_InteractionSystemV3 == null)
			{
				throw new ArgumentNullException("m_InteractionSystemV3", "m_InteractionSystemV3 null reference.");
			}
			if (m_FullBodyBipedIK == null)
			{
				throw new ArgumentNullException("m_FullBodyBipedIK", "m_FullBodyBipedIK null reference.");
			}
			if (toesIKEffectors == null)
			{
				throw new ArgumentNullException("toesIKEffectors", "toesIKEffectors null reference.");
			}
			m_GrounderFBBIKUnificado.grounder.solver.rotateSolver = true;
			m_character = this.GetComponentEnRoot<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_ikUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_ikUpdater == null)
			{
				throw new ArgumentNullException("m_ikUpdater", "m_ikUpdater null reference.");
			}
			m_DeteccionDePuntosDeApoyoBase = m_character.GetComponentInChildren<DeteccionDePuntosDeApoyoBase>();
			if (m_DeteccionDePuntosDeApoyoBase == null)
			{
				throw new ArgumentNullException("m_DeteccionDePuntosDeApoyoBase", "m_DeteccionDePuntosDeApoyoBase null reference.");
			}
			m_FemaleFullBodyBipedIKs = m_character.GetComponentInChildren<FemaleFullBodyBipedIKs>();
			Animator bodyAnimator = m_character.bodyAnimator;
			m_toeLBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ToeBase_L, bodyAnimator);
			m_toeRBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ToeBase_R, bodyAnimator);
			m_heelLBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Foot_L, bodyAnimator);
			m_heelRBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Foot_R, bodyAnimator);
			m_calfLBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Calf_L, bodyAnimator);
			m_calfRBone = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Calf_R, bodyAnimator);
			m_defaultLocalUpdirectionFromCalfL = m_calfLBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalUpdirectionFromCalfR = m_calfRBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalUpdirectionFromHeelL = m_heelLBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalUpdirectionFromHeelR = m_heelRBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalUpdirectionFromToeL = m_toeLBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalUpdirectionFromToeR = m_toeRBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.up);
			m_defaultLocalRightdirectionFromHeelL = m_heelLBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.right);
			m_defaultLocalRightdirectionFromHeelR = m_heelRBone.InverseTransformDirection(m_FullBodyBipedIK.references.root.right);
			m_defaultLocalRotationHeelL = Quaternion.Inverse(m_calfLBone.rotation) * m_heelLBone.rotation;
			m_defaultLocalRotationHeelR = Quaternion.Inverse(m_calfRBone.rotation) * m_heelRBone.rotation;
			m_defaultLocalRotationToeL = Quaternion.Inverse(m_heelLBone.rotation) * m_toeLBone.rotation;
			m_defaultLocalRotationToeR = Quaternion.Inverse(m_heelRBone.rotation) * m_toeRBone.rotation;
			m_defaultLocalPositionHeelL = m_calfLBone.InverseTransformPoint(m_heelLBone.position);
			m_defaultLocalPositionHeelR = m_calfRBone.InverseTransformPoint(m_heelRBone.position);
			m_defaultLocalPositionToeL = m_calfLBone.InverseTransformPoint(m_toeLBone.position);
			m_defaultLocalPositionToeR = m_calfRBone.InverseTransformPoint(m_toeRBone.position);
			m_defaultLocalRotationHeelToToeFromCalfL = Quaternion.Inverse(m_calfLBone.rotation) * Quaternion.LookRotation(Math3d.ProjectPointOnPlane(m_FullBodyBipedIK.references.root.right, m_heelLBone.position, m_toeLBone.position) - m_heelLBone.position, m_FullBodyBipedIK.references.root.up);
			m_defaultLocalRotationHeelToToeFromCalfR = Quaternion.Inverse(m_calfRBone.rotation) * Quaternion.LookRotation(Math3d.ProjectPointOnPlane(m_FullBodyBipedIK.references.root.right, m_heelRBone.position, m_toeRBone.position) - m_heelRBone.position, m_FullBodyBipedIK.references.root.up);
			m_defaultRightAxisRotationHeelL = m_defaultLocalRotationHeelL.eulerAngles.x;
			m_defaultRightAxisRotationHeelR = m_defaultLocalRotationHeelR.eulerAngles.x;
			m_localPositionVirtualHeelL = m_heelLBone.InverseTransformPoint(m_heelLBone.position + -bodyAnimator.transform.up * m_defaultHeelHeight);
			m_localPositionVirtualHeelR = m_heelRBone.InverseTransformPoint(m_heelRBone.position + -bodyAnimator.transform.up * m_defaultHeelHeight);
			m_localPositionVirtualToeL = m_toeLBone.InverseTransformPoint(m_toeLBone.position + -bodyAnimator.transform.up * m_defaultToeHeight);
			m_localPositionVirtualToeR = m_toeRBone.InverseTransformPoint(m_toeRBone.position + -bodyAnimator.transform.up * m_defaultToeHeight);
			m_toeLWrap = new TransformWrap(m_toeLBone);
			m_toeRWrap = new TransformWrap(m_toeRBone);
			m_heelLWrap = new TransformWrap(m_heelLBone);
			m_heelRWrap = new TransformWrap(m_heelRBone);
			m_calfLWrap = new TransformWrap(m_calfLBone);
			m_calfRWrap = new TransformWrap(m_calfRBone);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateEstadosDeAnimacion();
			UpdateHeight();
			m_ikUpdater.SortedIKsDeLayer(0);
			if (m_otherFemaleHighHeelSystem == null)
			{
				throw new ArgumentNullException("m_otherFemaleHighHeelSystem", "m_otherFemaleHighHeelSystem null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_InteractionSystemV3.interacted += InteractionSystemUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_InteractionSystemV3 != null)
			{
				m_InteractionSystemV3.interacted -= InteractionSystemUpdated;
			}
		}

		public void UpdateEstadosDeAnimacion()
		{
			UpdateEstadoSingle(m_toeLAnim, m_otherFemaleHighHeelSystem.m_toeLAnim, m_toeLBone, m_otherFemaleHighHeelSystem.m_toeLBone);
			UpdateEstadoSingle(m_toeRAnim, m_otherFemaleHighHeelSystem.m_toeRAnim, m_toeRBone, m_otherFemaleHighHeelSystem.m_toeRBone);
			UpdateEstadoSingle(m_heelLAnim, m_otherFemaleHighHeelSystem.m_heelLAnim, m_heelLBone, m_otherFemaleHighHeelSystem.m_heelLBone);
			UpdateEstadoSingle(m_heelRAnim, m_otherFemaleHighHeelSystem.m_heelRAnim, m_heelRBone, m_otherFemaleHighHeelSystem.m_heelRBone);
			UpdateEstadoSingle(m_calfLAnim, m_otherFemaleHighHeelSystem.m_calfLAnim, m_calfLBone, m_otherFemaleHighHeelSystem.m_calfLBone);
			UpdateEstadoSingle(m_calfRAnim, m_otherFemaleHighHeelSystem.m_calfRAnim, m_calfRBone, m_otherFemaleHighHeelSystem.m_calfRBone);
		}

		public void SetEstadosDeAnimacion()
		{
			SetEstadoSingle(m_calfLAnim, m_otherFemaleHighHeelSystem.m_calfLAnim, m_calfLBone, m_otherFemaleHighHeelSystem.m_calfLBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
			SetEstadoSingle(m_calfRAnim, m_otherFemaleHighHeelSystem.m_calfRAnim, m_calfRBone, m_otherFemaleHighHeelSystem.m_calfRBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
			SetEstadoSingle(m_heelLAnim, m_otherFemaleHighHeelSystem.m_heelLAnim, m_heelLBone, m_otherFemaleHighHeelSystem.m_heelLBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
			SetEstadoSingle(m_heelRAnim, m_otherFemaleHighHeelSystem.m_heelRAnim, m_heelRBone, m_otherFemaleHighHeelSystem.m_heelRBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
			SetEstadoSingle(m_toeLAnim, m_otherFemaleHighHeelSystem.m_toeLAnim, m_toeLBone, m_otherFemaleHighHeelSystem.m_toeLBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
			SetEstadoSingle(m_toeRAnim, m_otherFemaleHighHeelSystem.m_toeRAnim, m_toeRBone, m_otherFemaleHighHeelSystem.m_toeRBone, m_currentWeight, m_otherFemaleHighHeelSystem.m_currentWeight);
		}

		private static void UpdateEstadoSingle(BoneEstado self, BoneEstado other, Transform selfBone, Transform otherbone)
		{
			if (self.RequiereUpdate())
			{
				self.Update(selfBone);
			}
			if (other.RequiereUpdate())
			{
				other.Update(otherbone);
			}
		}

		private static void SetEstadoSingle(BoneEstado self, BoneEstado other, Transform selfBone, Transform otherbone, float selfW, float otherW)
		{
			if (self.RequiereUpdate())
			{
				selfW = 0f;
			}
			if (other.RequiereUpdate())
			{
				otherW = 0f;
			}
			if (!(selfW <= 0f) || !(otherW <= 0f))
			{
				if (selfW >= otherW)
				{
					self.SetEstado(selfBone);
				}
				else
				{
					other.SetEstado(otherbone);
				}
			}
		}

		public void UpdateEscalas()
		{
			m_currentHeelEscala = (m_heelRBone.lossyScale.Escala() + m_heelLBone.lossyScale.Escala()) / 2f;
			m_currentToeEscala = (m_toeRBone.lossyScale.Escala() + m_toeLBone.lossyScale.Escala()) / 2f;
		}

		public void UpdateHeight()
		{
			UpdateEscalas();
			Quaternion rotation = m_heelLBone.rotation;
			Quaternion rotation2 = m_heelRBone.rotation;
			Quaternion rotation3 = m_toeLBone.rotation;
			Quaternion rotation4 = m_toeRBone.rotation;
			Vector3 position = m_heelLBone.position;
			Vector3 position2 = m_heelRBone.position;
			Vector3 position3 = m_toeLBone.position;
			Vector3 position4 = m_toeRBone.position;
			m_realHeelLocalHeight = m_currentHeelLocalHeight;
			m_realToeLocalHeight = m_currentToeLocalHeight;
			for (int i = 0; i < 1; i++)
			{
				m_heelLBone.SetPositionAndRotation(m_calfLBone.TransformPoint(m_defaultLocalPositionHeelL), m_calfLBone.rotation * m_defaultLocalRotationHeelL);
				m_heelRBone.SetPositionAndRotation(m_calfRBone.TransformPoint(m_defaultLocalPositionHeelR), m_calfRBone.rotation * m_defaultLocalRotationHeelR);
				m_toeLBone.SetPositionAndRotation(m_calfLBone.TransformPoint(m_defaultLocalPositionToeL), m_heelLBone.rotation * m_defaultLocalRotationToeL);
				m_toeRBone.SetPositionAndRotation(m_calfRBone.TransformPoint(m_defaultLocalPositionToeR), m_heelRBone.rotation * m_defaultLocalRotationToeR);
				CalculeAnimationMinOffsets(m_calfLBone, m_heelLBone, m_toeLBone, m_defaultLocalUpdirectionFromCalfL, m_defaultLocalRightdirectionFromHeelL, m_defaultLocalRotationHeelToToeFromCalfL, m_defaultLocalPositionHeelL, m_defaultLocalPositionToeL, m_defaultLocalRotationHeelL, m_defaultLocalRotationToeL, m_realHeelLocalHeight, m_realToeLocalHeight, m_currentHeelEscala, m_currentToeEscala, out m_minAnimationRotationAngleOffsetRightAxisHeelL, out m_animationOffsetHeelL, out m_HighHeelsLocalDirectionFromHeelL, out m_HighToesLocalDirectionFromHeelL);
				CalculeAnimationMinOffsets(m_calfRBone, m_heelRBone, m_toeRBone, m_defaultLocalUpdirectionFromCalfR, m_defaultLocalRightdirectionFromHeelR, m_defaultLocalRotationHeelToToeFromCalfR, m_defaultLocalPositionHeelR, m_defaultLocalPositionToeR, m_defaultLocalRotationHeelR, m_defaultLocalRotationToeR, m_realHeelLocalHeight, m_realToeLocalHeight, m_currentHeelEscala, m_currentToeEscala, out m_minAnimationRotationAngleOffsetRightAxisHeelR, out m_animationOffsetHeelR, out m_HighHeelsLocalDirectionFromHeelR, out m_HighToesLocalDirectionFromHeelR);
				CalculeHeelAndToeRotationAndHeightOffset(currentRealHeelWorldHeight, m_FullBodyBipedIK.references.root, m_calfLWrap, m_calfRWrap, m_heelLWrap, m_heelRWrap, m_toeLWrap, m_toeRWrap, m_animationOffsetHeelL, m_animationOffsetHeelR, m_defaultLocalUpdirectionFromCalfL, m_defaultLocalUpdirectionFromCalfR, out m_CalculedHeelRotationL, out m_CalculedToeRotationL, out m_CalculedHeelRotationR, out m_CalculedToeRotationR, out m_heightOffsetHeelL, out m_heightOffsetHeelR);
				SetHeelAndToePoseRotation(1f, 1f, m_CalculedHeelRotationL, m_CalculedToeRotationL, m_heelLWrap, m_toeLWrap);
				SetHeelAndToePoseRotation(1f, 1f, m_CalculedHeelRotationR, m_CalculedToeRotationR, m_heelRWrap, m_toeRWrap);
				CalculeCurrentHeight(m_calfLBone, m_heelLBone, m_toeLBone, m_localPositionVirtualHeelL, m_localPositionVirtualToeL, m_defaultLocalUpdirectionFromToeL, m_currentHeelEscala, out var currentHeight, out m_VirtualHighHeelsLocalDirectionFromHeelL, out m_VirtualHighToesLocalDirectionFromHeelL);
				CalculeCurrentHeight(m_calfRBone, m_heelRBone, m_toeRBone, m_localPositionVirtualHeelR, m_localPositionVirtualToeR, m_defaultLocalUpdirectionFromToeR, m_currentHeelEscala, out var currentHeight2, out m_VirtualHighHeelsLocalDirectionFromHeelR, out m_VirtualHighToesLocalDirectionFromHeelR);
				float num = Mathf.InverseLerp(0f, currentHeight, currentHeelLocalHeight);
				float num2 = Mathf.InverseLerp(0f, currentHeight2, currentHeelLocalHeight);
				m_realHeelLocalHeight *= (num + num2) / 2f;
			}
			m_heelLBone.SetPositionAndRotation(position, rotation);
			m_heelRBone.SetPositionAndRotation(position2, rotation2);
			m_toeLBone.SetPositionAndRotation(position3, rotation3);
			m_toeRBone.SetPositionAndRotation(position4, rotation4);
		}

		private static void CalculeCurrentHeight(Transform calf, Transform heel, Transform toe, Vector3 localPositionVirtualHeel, Vector3 localPositionVirtualToe, Vector3 toeLocalUp, float heelScale, out float currentHeight, out Vector3 virtualHighHeelsLocalDirectionFromHeel, out Vector3 virtualHighToeLocalDirectionFromHeel)
		{
			Vector3 vector = heel.TransformPoint(localPositionVirtualHeel);
			Vector3 vector2 = toe.TransformPoint(localPositionVirtualToe);
			Vector3 vector3 = Math3d.ProjectPointOnPlane(toe.TransformDirection(toeLocalUp), vector2, vector);
			currentHeight = Vector3.Distance(vector, vector3) / heelScale;
			virtualHighToeLocalDirectionFromHeel = heel.InverseTransformDirection(vector2 - heel.position).normalized;
			virtualHighHeelsLocalDirectionFromHeel = heel.InverseTransformDirection(vector3 - heel.position).normalized;
		}

		private static void CalculeAnimationMinOffsets(Transform calf, Transform heel, Transform toe, Vector3 calfLocalUp, Vector3 heelLocalRight, Quaternion localRotationHeelToToeFromCalf, Vector3 defaultLocalHeelPosition, Vector3 defaultLocalToePosition, Quaternion defaultLocalHeelRotation, Quaternion defaultLocalToeRotation, float heelLocalHeight, float toeLocalHeight, float heelEscala, float ToeEscala, out float minAngleOffsetHeel, out Quaternion animationOffsetHeel, out Vector3 highHeelsLocalDirectionFromHeel, out Vector3 highToesLocalDirectionFromHeel)
		{
			Vector3 vector = calf.TransformDirection(calfLocalUp);
			Quaternion quaternion = calf.rotation * defaultLocalHeelRotation;
			_ = quaternion * defaultLocalToeRotation;
			Vector3 vector2 = calf.TransformPoint(defaultLocalHeelPosition);
			Vector3 vector3 = calf.TransformPoint(defaultLocalToePosition);
			float magnitude = (vector3 - vector2).magnitude;
			float value = heelEscala * heelLocalHeight;
			value = Mathf.Clamp(value, 0f, 1f);
			float value2 = ToeEscala * toeLocalHeight;
			value2 = Mathf.Clamp(value2, 0f, value);
			Vector3 planeNormal = quaternion * heelLocalRight;
			Vector3 vector4 = vector2 + vector * value;
			Vector3 vector5 = vector3 + vector * value2;
			for (int i = 0; i < 10; i++)
			{
				Vector3 vec = vector5 - vector4;
				vec = vec.SetMagnitud(magnitude);
				vector5 = vector4 + vec;
				vector3 = Math3d.ProjectPointOnPlane(vector, vector3, vector5);
				vector5 = vector3 + vector * value2;
			}
			Vector3 vector6 = Math3d.ProjectPointOnPlane(planeNormal, vector2, vector5);
			Quaternion quaternion2 = calf.rotation * localRotationHeelToToeFromCalf;
			Quaternion quaternion3 = Quaternion.LookRotation(vector6 - vector4, vector);
			animationOffsetHeel = Quaternion.Inverse(quaternion3) * quaternion2;
			Quaternion rotation = quaternion * animationOffsetHeel;
			highHeelsLocalDirectionFromHeel = Math3d.InverseTransformDirectionMath(rotation, -vector).normalized;
			highToesLocalDirectionFromHeel = Math3d.InverseTransformDirectionMath(rotation, -vector).normalized;
			minAngleOffsetHeel = Quaternion.Angle(quaternion2, quaternion3);
		}

		public void ResetHeight()
		{
			m_currentHeelLocalHeight = 0f;
			m_currentToeLocalHeight = 0f;
			UpdateHeight();
		}

		public void SetHeight(float toeLocalHeight, float heelLocalHeight, float toePoseWeight, float heelPoseWeight)
		{
			m_currentHeelLocalHeight = heelLocalHeight;
			m_currentToeLocalHeight = toeLocalHeight;
			m_currentHeelPoseWeight = Mathf.Clamp(heelPoseWeight, -1f, 1f);
			m_currentToePoseWeight = Mathf.Clamp(toePoseWeight, -1f, 1f);
			UpdateHeight();
			this.highHeelHeightUpdated?.Invoke(this);
		}

		public Vector3 GetDownDirectionFromHeelsR()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromHeelR, m_heelRBone.TransformDirection(m_HighHeelsLocalDirectionFromHeelR), m_currentHeelPoseWeight);
		}

		public Vector3 GetDownDirectionFromHeelsL()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromHeelL, m_heelLBone.TransformDirection(m_HighHeelsLocalDirectionFromHeelL), m_currentHeelPoseWeight);
		}

		public Vector3 GetDownDirectionFromToesR()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromToeR, m_heelRBone.TransformDirection(m_HighToesLocalDirectionFromHeelR), m_currentHeelPoseWeight);
		}

		public Vector3 GetDownDirectionFromToesL()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromToeL, m_heelLBone.TransformDirection(m_HighToesLocalDirectionFromHeelL), m_currentHeelPoseWeight);
		}

		public Vector3 GetVirtualDownDirectionFromHeelL()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromHeelL, m_heelLBone.TransformDirection(m_VirtualHighHeelsLocalDirectionFromHeelL), m_currentHeelPoseWeight);
		}

		public Vector3 GetVirtualDownDirectionFromHeelR()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromHeelR, m_heelRBone.TransformDirection(m_VirtualHighHeelsLocalDirectionFromHeelR), m_currentHeelPoseWeight);
		}

		public Vector3 GetVirtualDownDirectionFromToeL()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromToeL, m_heelLBone.TransformDirection(m_VirtualHighToesLocalDirectionFromHeelL), m_currentHeelPoseWeight);
		}

		public Vector3 GetVirtualDownDirectionFromToeR()
		{
			return Vector3.SlerpUnclamped(m_animationDownDirectionFromToeR, m_heelRBone.TransformDirection(m_VirtualHighToesLocalDirectionFromHeelR), m_currentHeelPoseWeight);
		}

		private void UpdateBeforeIK()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			m_animationDownDirectionFromToeL = m_toeLAnim.TransformDirection(-m_defaultLocalUpdirectionFromToeL);
			m_animationDownDirectionFromHeelL = m_heelLAnim.TransformDirection(-m_defaultLocalUpdirectionFromHeelL);
			m_animationDownDirectionFromToeR = m_toeRAnim.TransformDirection(-m_defaultLocalUpdirectionFromToeR);
			m_animationDownDirectionFromHeelR = m_heelRAnim.TransformDirection(-m_defaultLocalUpdirectionFromHeelR);
			m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.Body, out var effector);
			InteractionEffectorV2 effector2;
			bool flag = m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.LeftFoot, out effector2);
			InteractionEffectorV2 effector3;
			bool num = m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.RightFoot, out effector3);
			m_otherFemaleHighHeelSystem.m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.Body, out var _);
			m_otherFemaleHighHeelSystem.m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.LeftFoot, out var _);
			m_otherFemaleHighHeelSystem.m_InteractionSystemV3.EstaInteractuandoConV2(FullBodyBipedEffector.RightFoot, out var _);
			m_weightModPorLayer = m_FullBodyBipedIK.solver.IKPositionWeight;
			float currentWeight = weight * m_weightModPorLayer;
			m_currentWeight = currentWeight;
			DeteccionDePuntosDeApoyoBase deteccionDePuntosDeApoyoBase = m_DeteccionDePuntosDeApoyoBase;
			bool flag2 = !deteccionDePuntosDeApoyoBase.isActiveAndEnabled || deteccionDePuntosDeApoyoBase.piernaL.dos.apoyadoPeroNoEsPropioCuerpo;
			bool flag3 = !deteccionDePuntosDeApoyoBase.isActiveAndEnabled || deteccionDePuntosDeApoyoBase.piernaR.dos.apoyadoPeroNoEsPropioCuerpo;
			float num2;
			float num3;
			float num4;
			if (flag)
			{
				num2 = (effector2.inInteractionConV2 ? (effector2.interactionObjectV2.highHeelPoseWeigth * m_currentHeelPoseWeight) : 0f);
				num3 = (effector2.inInteractionConV2 ? (effector2.interactionObjectV2.highHeelToePoseWeigth * m_currentToePoseWeight) : 0f);
				num4 = (effector2.inInteractionConV2 ? effector2.interactionObjectV2.highHeelPoseHeightMod : 0f);
				float num5 = 1f;
				float num6 = ((effector2.inInteractionConV2 && effector2.interactionObjectV2.highHeelPoseHeightOnlyOnApoyando && !flag2) ? 0f : 1f);
				num2 *= num5;
				num3 *= num5;
				num4 *= num5 * num6;
			}
			else
			{
				num4 = 0f;
				num2 = 0f;
				num3 = 0f;
			}
			float num7;
			float num8;
			float num9;
			if (num)
			{
				num7 = (effector3.inInteractionConV2 ? (effector3.interactionObjectV2.highHeelPoseWeigth * m_currentHeelPoseWeight) : 0f);
				num8 = (effector3.inInteractionConV2 ? (effector3.interactionObjectV2.highHeelToePoseWeigth * m_currentToePoseWeight) : 0f);
				num9 = (effector3.inInteractionConV2 ? effector3.interactionObjectV2.highHeelPoseHeightMod : 0f);
				int num10 = 1;
				float num11 = ((effector3.inInteractionConV2 && effector3.interactionObjectV2.highHeelPoseHeightOnlyOnApoyando && !flag3) ? 0f : 1f);
				num7 *= (float)num10;
				num8 *= (float)num10;
				num9 *= (float)num10 * num11;
			}
			else
			{
				num7 = 0f;
				num8 = 0f;
				num9 = 0f;
			}
			m_highHeelsPoseWeightOnInteractionL = MoveTowards(m_highHeelsPoseWeightOnInteractionL, num2);
			m_highToesPoseWeightOnInteractionL = MoveTowards(m_highToesPoseWeightOnInteractionL, num3);
			m_highHeelPoseHeightModOnInteractionL = MoveTowards(m_highHeelPoseHeightModOnInteractionL, num4);
			m_highHeelsPoseWeightOnInteractionR = MoveTowards(m_highHeelsPoseWeightOnInteractionR, num7);
			m_highToesPoseWeightOnInteractionR = MoveTowards(m_highToesPoseWeightOnInteractionR, num8);
			m_highHeelPoseHeightModOnInteractionR = MoveTowards(m_highHeelPoseHeightModOnInteractionR, num9);
			float num12;
			float num13;
			if (num || flag)
			{
				num12 = (effector.inInteractionConV2 ? effector.interactionObjectV2.highHeelPoseWeigth : 0f);
				num13 = (effector.inInteractionConV2 ? effector.interactionObjectV2.highHeelPoseHeightMod : 0f);
				float num14 = 1f;
				float num15 = ((effector.inInteractionConV2 && effector.interactionObjectV2.highHeelPoseHeightOnlyOnApoyando && !flag2 && !flag3) ? 0f : 1f);
				num12 *= num14;
				num13 *= num14 * num15;
			}
			else
			{
				num12 = 0f;
				num13 = 0f;
			}
			m_highHeelPoseWeightOnInteractionPelvis = MoveTowards(m_highHeelPoseWeightOnInteractionPelvis, num12);
			m_highHeelPoseHeightModOnInteractionPelvis = MoveTowards(m_highHeelPoseHeightModOnInteractionPelvis, num13);
			Vector3 up = m_FullBodyBipedIK.references.root.up;
			Vector3 centerOfMassPosition = m_character.centerOfMassPosition;
			Vector3 vector = (m_heelLAnim.position + m_heelRAnim.position + m_toeLAnim.position + m_toeRAnim.position) / 4f + m_character.centerOfMassVelocity * config.velocityMod;
			float value = Vector3.Angle(centerOfMassPosition - vector, up);
			m_pelvisToFeetWeight = Mathf.InverseLerp(config.startAngle, config.endAngle, value).InPow(2f);
			if (currentRealHeelWorldHeight <= 0f)
			{
				m_heightOffsetHeelL = 0f;
				m_heightOffsetHeelR = 0f;
			}
			else
			{
				CalculeHeelAndToeRotationAndHeightOffset(currentRealHeelWorldHeight, m_FullBodyBipedIK.references.root, m_calfLAnim, m_calfRAnim, m_heelLAnim, m_heelRAnim, m_toeLAnim, m_toeRAnim, m_animationOffsetHeelL, m_animationOffsetHeelR, m_defaultLocalUpdirectionFromCalfL, m_defaultLocalUpdirectionFromCalfR, out m_CalculedHeelRotationL, out m_CalculedToeRotationL, out m_CalculedHeelRotationR, out m_CalculedToeRotationR, out m_heightOffsetHeelL, out m_heightOffsetHeelR);
				if (m_currentWeight > 0f)
				{
					SetHeelAndToePoseRotation(m_currentWeight * m_currentHeelPoseWeight, 1f * m_currentToePoseWeight, m_CalculedHeelRotationL, m_CalculedToeRotationL, m_heelLAnim, m_toeLAnim);
					SetHeelAndToePoseRotation(m_currentWeight * m_currentHeelPoseWeight, 1f * m_currentToePoseWeight, m_CalculedHeelRotationR, m_CalculedToeRotationR, m_heelRAnim, m_toeRAnim);
				}
			}
			if (m_pelvisToFeetWeight > 0f && m_currentWeight > 0f)
			{
				Vector3 b = up * m_heightOffsetHeelR * config.noInteractionHeelsUpBonus;
				SetEffectorPosition(m_FullBodyBipedIK.solver.GetEffector(FullBodyBipedEffector.RightFoot), Vector3.Lerp(Vector3.zero, b, m_pelvisToFeetWeight));
				Vector3 b2 = up * m_heightOffsetHeelL * config.noInteractionHeelsUpBonus;
				SetEffectorPosition(m_FullBodyBipedIK.solver.GetEffector(FullBodyBipedEffector.LeftFoot), Vector3.Lerp(Vector3.zero, b2, m_pelvisToFeetWeight));
			}
			this.highHeelUpdated?.Invoke(this);
			static float MoveTowards(float current, float target)
			{
				float maxDelta = ((!(target > current)) ? (Time.deltaTime * 0.5f) : (Time.deltaTime * 4f));
				return Mathf.MoveTowards(current, target, maxDelta);
			}
		}

		private void UpdateGrounderHeigth()
		{
			float num = Mathf.Max(m_heightOffsetHeelL, m_heightOffsetHeelR);
			m_GrounderFBBIKUnificado.grounder.solver.heightOffset = Mathf.Lerp(num * config.noInteractionHeelsUpBonus, 0f, m_pelvisToFeetWeight) * 1f;
		}

		private void DebugDrawEffector(FullBodyBipedEffector tipo, float sizeMod, float colorMod)
		{
			IKEffector effector = m_FullBodyBipedIK.solver.GetEffector(tipo);
			Vector3 position = effector.position;
			Vector3.Lerp(effector.bone.position + effector.positionOffset, position, effector.positionWeight);
		}

		private void UpdateAfterAllIKPuppetConstraints()
		{
			if (base.isActiveAndEnabled)
			{
				UpdateEscalas();
				float num = m_heelHeight.AdicinarValorIncluyendo(m_DebugHeelLocalHeight);
				float num2 = m_toeHeight.AdicinarValorIncluyendo(m_DebugToeLocalHeight);
				float num3 = m_heelPoseWeight.ModificarValor(m_DebugHeelPoseWeight);
				float num4 = m_toePoseWeight.ModificarValor(m_DebugToePoseWeight);
				if (num != m_currentHeelLocalHeight || num2 != m_currentToeLocalHeight || num3 != m_currentHeelPoseWeight || num4 != m_currentToePoseWeight)
				{
					SetHeight(num2, num, num4, num3);
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_FemaleFullBodyBipedIKs.primarios[0] == m_FullBodyBipedIK)
			{
				if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) == 2)
				{
					SetEstadosDeAnimacion();
					return;
				}
				UpdateEstadosDeAnimacion();
				UpdateBeforeIK();
				m_otherFemaleHighHeelSystem.UpdateBeforeIK();
				UpdateGrounderHeigth();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_FemaleFullBodyBipedIKs.primarios[0] == m_FullBodyBipedIK)
			{
				UpdateAfterAllIKPuppetConstraints();
				m_otherFemaleHighHeelSystem.UpdateAfterAllIKPuppetConstraints();
			}
		}

		private void InteractionSystemUpdated(InteractionSystemV3 obj)
		{
			float grounderWeight = m_GrounderFBBIKUnificado.grounder.weight;
			if (m_highHeelsPoseWeightOnInteractionR > 0f || m_highToesPoseWeightOnInteractionR > 0f)
			{
				Vector3 b = m_calfRBone.TransformDirection(m_defaultLocalUpdirectionFromCalfR) * (m_heightOffsetHeelR * config.inInteractionHeelsUpBonus * m_highHeelPoseHeightModOnInteractionR);
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.RightFoot, Vector3.Lerp(Vector3.zero, b, m_highHeelsPoseWeightOnInteractionR), grounderWeight);
				SetHeelsEffectorRotation(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.RightFoot, CustomBipedEffector.toeDerecho, toesIKEffectors.derecho, m_highHeelsPoseWeightOnInteractionR, m_highToesPoseWeightOnInteractionR, m_animationOffsetHeelR, m_defaultLocalRotationToeR, m_heelRWrap, m_toeRWrap);
			}
			if (m_highHeelsPoseWeightOnInteractionL > 0f || m_highToesPoseWeightOnInteractionL > 0f)
			{
				Vector3 b2 = m_calfLBone.TransformDirection(m_defaultLocalUpdirectionFromCalfL) * (m_heightOffsetHeelL * config.inInteractionHeelsUpBonus * m_highHeelPoseHeightModOnInteractionL);
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.LeftFoot, Vector3.Lerp(Vector3.zero, b2, m_highHeelsPoseWeightOnInteractionL), grounderWeight);
				SetHeelsEffectorRotation(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.LeftFoot, CustomBipedEffector.toeIzquierdo, toesIKEffectors.izquierdo, m_highHeelsPoseWeightOnInteractionL, m_highToesPoseWeightOnInteractionL, m_animationOffsetHeelL, m_defaultLocalRotationToeL, m_heelLWrap, m_toeLWrap);
			}
			if (!(m_highHeelPoseWeightOnInteractionPelvis > 0f))
			{
				return;
			}
			Vector3 vector = m_calfRBone.TransformDirection(m_defaultLocalUpdirectionFromCalfR);
			Vector3 vector2 = m_calfLBone.TransformDirection(m_defaultLocalUpdirectionFromCalfL);
			Vector3 normalized = (vector + vector2).normalized;
			DeteccionDePuntosDeApoyoBase deteccionDePuntosDeApoyoBase = m_DeteccionDePuntosDeApoyoBase;
			Vector3 vector3;
			if (usarHeelUpForPelvisUpOffsetOnInteractions || !deteccionDePuntosDeApoyoBase.isActiveAndEnabled)
			{
				vector3 = normalized;
			}
			else if (deteccionDePuntosDeApoyoBase.piernaL.dos.apoyadoPeroNoEsPropioCuerpo || deteccionDePuntosDeApoyoBase.piernaR.dos.apoyadoPeroNoEsPropioCuerpo)
			{
				vector3 = Vector3.zero;
				if (deteccionDePuntosDeApoyoBase.piernaL.dos.apoyadoPeroNoEsPropioCuerpo)
				{
					vector3 += deteccionDePuntosDeApoyoBase.piernaL.dos.normalDeApoyo;
				}
				if (deteccionDePuntosDeApoyoBase.piernaR.dos.apoyadoPeroNoEsPropioCuerpo)
				{
					vector3 += deteccionDePuntosDeApoyoBase.piernaR.dos.normalDeApoyo;
				}
				if (vector3.sqrMagnitude < 0.0001f)
				{
					vector3 = normalized;
				}
				vector3 = vector3.normalized;
			}
			else
			{
				vector3 = normalized;
			}
			Vector3 b3 = vector3 * (Mathf.Max(m_heightOffsetHeelL, m_heightOffsetHeelR) * config.inInteractionHeelsUpBonus * m_highHeelPoseHeightModOnInteractionPelvis);
			m_interactionPelvisUpWorldOffset = Vector3.Lerp(Vector3.zero, b3, m_highHeelPoseWeightOnInteractionPelvis);
			SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.Body, m_interactionPelvisUpWorldOffset, grounderWeight);
			SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.LeftThigh, m_interactionPelvisUpWorldOffset, grounderWeight);
			SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.RightThigh, m_interactionPelvisUpWorldOffset, grounderWeight);
			IKConstraintBend bendConstraint = m_FullBodyBipedIK.solver.GetBendConstraint(FullBodyBipedChain.LeftLeg);
			IKConstraintBend bendConstraint2 = m_FullBodyBipedIK.solver.GetBendConstraint(FullBodyBipedChain.RightLeg);
			SetBendGoalOffsetPosition(bendConstraint, m_interactionPelvisUpWorldOffset);
			SetBendGoalOffsetPosition(bendConstraint2, m_interactionPelvisUpWorldOffset);
			if (!deteccionDePuntosDeApoyoBase.isActiveAndEnabled || !deteccionDePuntosDeApoyoBase.brazoL.dos.apoyadoPeroNoEsPropioCuerpo)
			{
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.LeftHand, m_interactionPelvisUpWorldOffset * config.inInteractionHandsUpBonus, grounderWeight);
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.LeftShoulder, m_interactionPelvisUpWorldOffset, grounderWeight);
				SetBendGoalOffsetPosition(m_FullBodyBipedIK.solver.GetBendConstraint(FullBodyBipedChain.LeftArm), m_interactionPelvisUpWorldOffset);
			}
			if (!deteccionDePuntosDeApoyoBase.isActiveAndEnabled || !deteccionDePuntosDeApoyoBase.brazoR.dos.apoyadoPeroNoEsPropioCuerpo)
			{
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.RightHand, m_interactionPelvisUpWorldOffset * config.inInteractionHandsUpBonus, grounderWeight);
				SetEffectorPosition(m_InteractionSystemV3, m_FullBodyBipedIK, FullBodyBipedEffector.RightShoulder, m_interactionPelvisUpWorldOffset, grounderWeight);
				SetBendGoalOffsetPosition(m_FullBodyBipedIK.solver.GetBendConstraint(FullBodyBipedChain.RightArm), m_interactionPelvisUpWorldOffset);
			}
		}

		private static void SetHeelsEffectorRotation(InteractionSystemV3 interactionSystem, FullBodyBipedIK fullBodyBipedIK, FullBodyBipedEffector effectorTipo, CustomBipedEffector toeEffectorTipo, IToeIKEffector toesIKEffector, float heelW, float toeW, Quaternion worldOffset, Quaternion defaultLocalToeRotation, ITransform heel, ITransform toe)
		{
			IKEffector effector = fullBodyBipedIK.solver.GetEffector(effectorTipo);
			if (interactionSystem.EstaInteractuando(effectorTipo))
			{
				InteractionObjectV2Base interactionObjectV = interactionSystem.GetInteractionEffector(effectorTipo).interactionObjectV2;
				Transform transform = interactionObjectV?.GetTarget(effectorTipo, interactionSystem)?.transform;
				Transform transform2 = interactionObjectV?.GetCustomTargets().FirstOrDefault((InteractionTargetTValle t) => t.effectorType == toeEffectorTipo)?.transform;
				if (transform != null && transform2 != null)
				{
					SetEffectorRotation(heelW, toeW, effector, toesIKEffector, worldOffset, defaultLocalToeRotation, heel, toe, transform, transform2);
				}
			}
		}

		private static void SetEffectorPosition(InteractionSystemV3 interactionSystem, FullBodyBipedIK fullBodyBipedIK, FullBodyBipedEffector effectorTipo, Vector3 worldWorldOffset, float GrounderWeight)
		{
			IKEffector effector = fullBodyBipedIK.solver.GetEffector(effectorTipo);
			if (interactionSystem.EstaInteractuando(effectorTipo))
			{
				Transform transform = interactionSystem.GetInteractionEffector(effectorTipo).interactionObjectV2?.GetTarget(effectorTipo, interactionSystem)?.transform;
				if (transform != null)
				{
					SetEffectorPosition(effector, transform, worldWorldOffset, GrounderWeight);
					return;
				}
			}
			SetEffectorPosition(effector, Vector3.Lerp(worldWorldOffset, Vector3.zero, GrounderWeight));
		}

		private static void SetEffectorPosition(IKEffector effector, Transform effectorTarget, Vector3 worldOffset, float GrounderWeight)
		{
			effector.positionOffset += Vector3.Lerp(worldOffset, Vector3.zero, GrounderWeight);
			if (!(effector.positionWeight <= 0f))
			{
				effector.position = effectorTarget.position + worldOffset;
			}
		}

		private static void SetEffectorRotation(float heelW, float toeW, IKEffector HeelEffector, IToeIKEffector toeEffector, Quaternion worldOffset, Quaternion defaultLocalToeRotation, ITransform heel, ITransform toe, Transform heelPoseTarget, Transform toePoseTarget)
		{
			Quaternion rotation = heelPoseTarget.rotation * worldOffset;
			Quaternion quaternion = heelPoseTarget.rotation * defaultLocalToeRotation;
			Quaternion quaternion2 = Quaternion.Slerp(Quaternion.Inverse(rotation) * quaternion, defaultLocalToeRotation, heelW);
			toeEffector.rotation = Quaternion.SlerpUnclamped(toePoseTarget.rotation, heelPoseTarget.rotation * quaternion2, toeW);
			float num = 1f - toeEffector.rotationWeight;
			HeelEffector.rotation = heelPoseTarget.rotation * Quaternion.SlerpUnclamped(Quaternion.identity, worldOffset, heelW);
			SetHeelAndToePoseRotation((1f - HeelEffector.rotationWeight) * heelW, num * toeW, heelPoseTarget.rotation * worldOffset, heelPoseTarget.rotation * quaternion2, heel, toe);
		}

		private static void SetBendGoalOffsetPosition(IKConstraintBend effector, Vector3 worldOffset)
		{
			effector.globalOffset = worldOffset;
		}

		private static void SetEffectorPosition(IKEffector effector, Vector3 worldOffset)
		{
			effector.positionOffset += worldOffset;
			if (!(effector.positionWeight <= 0f))
			{
				Vector3 vector = Vector3.Lerp(Vector3.zero, worldOffset, effector.positionWeight);
				effector.position += vector;
			}
		}

		private static void CalculeHeelAndToeRotationAndHeightOffset(float currentRealHeelWorldHeight, Transform root, ITransform calfL, ITransform calfR, ITransform heelL, ITransform heelR, ITransform toeL, ITransform toeR, Quaternion animationOffsetHeelL, Quaternion animationOffsetHeelR, Vector3 defaultLocalUpdirectionFromCalfL, Vector3 defaultLocalUpdirectionFromCalfR, out Quaternion heelRotationL, out Quaternion toeRotationL, out Quaternion heelRotationR, out Quaternion toeRotationR, out float heightOffsetL, out float heightOffsetR)
		{
			CalculeHeelAndToeRotation(root, calfL, heelL, toeL, animationOffsetHeelL, defaultLocalUpdirectionFromCalfL, currentRealHeelWorldHeight, out heelRotationL, out toeRotationL, out heightOffsetL);
			CalculeHeelAndToeRotation(root, calfR, heelR, toeR, animationOffsetHeelR, defaultLocalUpdirectionFromCalfR, currentRealHeelWorldHeight, out heelRotationR, out toeRotationR, out heightOffsetR);
		}

		private static void CalculeHeelAndToeRotation(Transform root, ITransform calf, ITransform heel, ITransform toe, Quaternion animRotationOffset, Vector3 calfLocalUp, float currentWorldHeight, out Quaternion heelRotation, out Quaternion toeRotation, out float heightOffset)
		{
			toeRotation = toe.rotation;
			heelRotation = heel.rotation * animRotationOffset;
			Vector3 vector = calf.TransformDirection(calfLocalUp) * currentWorldHeight;
			Vector3 up = root.up;
			heightOffset = Vector3.Project(vector, up).magnitude;
		}

		private static void SetHeelAndToePoseRotation(float highHeelPoseWeight, float highToePoseWeight, Quaternion heelRotation, Quaternion toeRotation, ITransform heel, ITransform toe)
		{
			heel.rotation = Quaternion.SlerpUnclamped(heel.rotation, heelRotation, highHeelPoseWeight);
			toe.rotation = Quaternion.SlerpUnclamped(toe.rotation, toeRotation, highToePoseWeight);
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying && base.isStared)
			{
				DebugExtension.DrawArrow(m_heelLBone.position, m_heelLBone.TransformDirection(m_HighHeelsLocalDirectionFromHeelL * currentHeelWorldTotalHeight * 1.01f), Color.green);
				DebugExtension.DrawArrow(m_heelRBone.position, m_heelRBone.TransformDirection(m_HighHeelsLocalDirectionFromHeelR * currentHeelWorldTotalHeight * 1.01f), Color.green);
				DebugExtension.DrawArrow(m_toeLBone.position, m_heelLBone.TransformDirection(m_HighToesLocalDirectionFromHeelL * currentToeWorldTotalHeight * 1.01f), Color.green);
				DebugExtension.DrawArrow(m_toeRBone.position, m_heelRBone.TransformDirection(m_HighToesLocalDirectionFromHeelR * currentToeWorldTotalHeight * 1.01f), Color.green);
				DebugExtension.DrawArrow(m_heelLBone.position, GetDownDirectionFromHeelsL() * currentHeelWorldTotalHeight * 0.99f, Color.red);
				DebugExtension.DrawArrow(m_heelRBone.position, GetDownDirectionFromHeelsR() * currentHeelWorldTotalHeight * 0.99f, Color.red);
				DebugExtension.DrawArrow(m_toeLBone.position, GetDownDirectionFromToesL() * currentToeWorldTotalHeight * 0.99f, Color.red);
				DebugExtension.DrawArrow(m_toeRBone.position, GetDownDirectionFromToesR() * currentToeWorldTotalHeight * 0.99f, Color.red);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Calcule Default Height",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Animator bodyAnimator = (this.GetComponentEnRoot<ICharacter>() ?? throw new ArgumentNullException("m_character", "m_character null reference.")).bodyAnimator;
			Transform obj = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ToeBase_L, bodyAnimator);
			Transform transform = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ToeBase_R, bodyAnimator);
			Transform obj2 = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Foot_L, bodyAnimator);
			Transform transform2 = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.Foot_R, bodyAnimator);
			Grounding solver = m_GrounderFBBIKUnificado.grounder.solver;
			Physics.Raycast(obj2.position, -bodyAnimator.transform.up, out var hitInfo, 0.1f, solver.layers, QueryTriggerInteraction.Ignore);
			Physics.Raycast(transform2.position, -bodyAnimator.transform.up, out var hitInfo2, 0.1f, solver.layers, QueryTriggerInteraction.Ignore);
			Physics.Raycast(obj.position, -bodyAnimator.transform.up, out var hitInfo3, 0.1f, solver.layers, QueryTriggerInteraction.Ignore);
			Physics.Raycast(transform.position, -bodyAnimator.transform.up, out var hitInfo4, 0.1f, solver.layers, QueryTriggerInteraction.Ignore);
			m_defaultHeelHeight = Mathf.Max(hitInfo.distance, hitInfo2.distance);
			m_defaultToeHeight = Mathf.Max(hitInfo3.distance, hitInfo4.distance);
		}
	}
}
