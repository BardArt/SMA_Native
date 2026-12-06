using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas;
using Assets.SystemasConstraints._Abstract;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	public sealed class PenisLinearChain : LinearChainTipo2<PenisPoint, PenisPoint.Configuracion>
	{
		[Header("IPeneEstirable")]
		[ReadOnlyUI]
		[SerializeField]
		private bool m_puedeEstirar;

		[SerializeField]
		private ModificableDeBool m_puedeEstirarModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public PenisPointColliderSizeGetterHandler colliderSizeGetter;

		[Header("PenisLinearChain")]
		[SerializeField]
		private GlobalUpdater.UpdateType m_event1 = GlobalUpdater.UpdateType.lateUpdateAfterMalePupetMaster;

		private PenisLinearChainAddingFollowerUpdateEvent m_delegateGetFollowerUpdateEventOfIndex;

		[ReadOnlyUI]
		[SerializeField]
		private GlobalUpdater.UpdateType m_followerUpdateEvent = GlobalUpdater.UpdateType.afterFixedUpdates1;

		public bool redistribuirMasa = true;

		[SerializeField]
		private float m_angleAgaintsGravity;

		[SerializeField]
		private float m_maxLocalDistanceBetweenPoints = 0.04f;

		[SerializeField]
		private float m_fixerStepSpeed = 20f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_totalMass;

		[ReadOnlyUI]
		[SerializeField]
		private int m_cantidadDePuntos = -1;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_rotationOffset = Vector3.zero;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_followersInBones;

		[Tooltip("puede generar glitches")]
		public bool correctChainTransformOnScaleChange;

		[Tooltip("puede generar glitches")]
		public bool correctChainScaleOnScaleChange = true;

		public bool ignorarCollsiionesEntrePuntos = true;

		public bool ignorarCollsiionesConPadres;

		private IPenisBoneMap m_map;

		[ReadOnlyUI]
		[SerializeField]
		private ConstrainedSkeleton m_ConstrainedSkeleton;

		[SerializeField]
		private List<Rigidbody> m_RigidBodiesParaIgnorar = new List<Rigidbody>();

		public List<Collider> collidersParaIgnorar = new List<Collider>();

		[Obsolete("", true)]
		private PenisPointCollider m_puntaCollider;

		public bool rootPointEsKinematico = true;

		private PenisPointCollider m_puntaMainCollider;

		private PenisPointCollider m_puntaComplementoCollider;

		public bool fixPositions = true;

		[Header("Usar si no hay animator")]
		[SerializeField]
		private Transform m_penisRoot;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_PenisRoot;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_puntoBaseTransform;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_tipPhysicBone;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_tipBone;

		private PenisPoint.Configuracion rootConfig;

		private Dictionary<Transform, Transform> m_CharBonesDic = new Dictionary<Transform, Transform>();

		[SerializeField]
		[ReadOnlyUI]
		private float m_maxBoneZAxisRotation = 25f;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_skeletonRoot;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_pushBone;

		private Vector3 m_worldUpwardsDirection;

		private Action<PenisPoint> pointPorblemFixerHandler;

		private Vector3? m_InitialGravityLocalToRoot;

		private Vector3 m_baseInitialUp;

		private Vector3 m_defaultLocalPosition;

		private Quaternion m_defaultLocalRotation;

		private Quaternion m_userLocalRotation = Quaternion.identity;

		private Quaternion m_defaultLocalRotationCorrectedAgainstGravity;

		private Transform m_constraintRootOverride;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultTipLocalPositionFromBase;

		private PenisLinearChainRenderer m_PenisLinearChainRenderer;

		public bool puedeEstirar => m_puedeEstirar;

		public ModificableDeBool puedeEstirarModificable => m_puedeEstirarModificable;

		public override int updateEvent2Index => (int)m_event1;

		public float angleAgaintsGravity
		{
			get
			{
				return m_angleAgaintsGravity;
			}
			set
			{
				m_angleAgaintsGravity = value;
			}
		}

		public float totalMass => m_totalMass;

		public override int cantidadDePuntos => m_cantidadDePuntos;

		public Transform penisRoot => m_PenisRoot;

		public override Transform puntoBaseTransform => m_puntoBaseTransform;

		public Vector3 boneBaseWorldInitialUp => puntoBaseTransform.TransformDirection(m_baseInitialUp);

		[Obsolete("", true)]
		public PenisPointCollider puntaCollider => m_puntaCollider;

		public PenisPointCollider puntaMainCollider => m_puntaMainCollider;

		public PenisPointCollider puntaComplementoCollider => m_puntaComplementoCollider;

		public Rigidbody punta => base.last.joint.connectedBody;

		public Vector3 tipBoneWorldPosition
		{
			get
			{
				if (m_tipBone != null)
				{
					return m_tipBone.position;
				}
				throw new NotSupportedException();
			}
		}

		public Vector3 tipPhysicsWorldPosition
		{
			get
			{
				if (m_tipPhysicBone != null)
				{
					return m_tipPhysicBone.position;
				}
				throw new NotSupportedException();
			}
		}

		public Transform tipPhysicBone => m_tipPhysicBone;

		public Transform tipBone => m_tipBone;

		public Vector3 currentDefaultWorldForwardDirection => m_PenisRoot.rotation * m_defaultLocalRotationCorrectedAgainstGravity * Vector3.forward;

		public PenisPoint.Configuracion rootConfiguracion => rootConfig;

		public Transform skeletonRoot => m_skeletonRoot;

		public Transform pushBone => m_pushBone;

		public PenisLinearChainRenderer penisLinearChainRenderer => m_PenisLinearChainRenderer;

		public Vector3 defaultTipLocalPositionFromBase => m_defaultTipLocalPositionFromBase;

		public float anchoLocalDePunta => Mathf.Max(m_puntaMainCollider.radius * 2f, m_puntaComplementoCollider.radius * 2f);

		public float largoLocalDePunta => Mathf.Max(m_puntaMainCollider.height, m_puntaComplementoCollider.height);

		public event PenisLinearChainAddingFollowersHandler addingFollowers;

		public event Action<PenisLinearChain> updatedTotalMass;

		public event Action<PenisPoint.Configuracion, PenisLinearChain> onRootConfigCreated;

		protected override void AwakeUnityEvent()
		{
			pointPorblemFixerHandler = PositionProblemFix;
			base.AwakeUnityEvent();
		}

		public void SetFollowerEvent(GlobalUpdater.UpdateType FollowerUpdateEvent)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_followerUpdateEvent = FollowerUpdateEvent;
		}

		public void SetFollowerEventDelegate(PenisLinearChainAddingFollowerUpdateEvent FollowerUpdateEventDelegate)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_delegateGetFollowerUpdateEventOfIndex = FollowerUpdateEventDelegate;
		}

		public void SetRefereces(IPenisBoneMap penisBoneMap, Vector3 WorldUpwardsDirection, Transform SkeletonRoot, Transform PushBone, Transform ConstraintRootOverride, PenisPoint.Configuracion PuntosConfig, PenisPointColliderSizeGetterHandler ColliderSizeGetter = null)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_worldUpwardsDirection = WorldUpwardsDirection;
			m_skeletonRoot = SkeletonRoot;
			m_pushBone = PushBone;
			m_constraintRootOverride = ConstraintRootOverride;
			puntosConfig = PuntosConfig;
			if (penisBoneMap == null)
			{
				throw new ArgumentNullException("penisBoneMap", "penisBoneMap null reference.");
			}
			m_map = penisBoneMap;
			colliderSizeGetter = ColliderSizeGetter;
		}

		public void SetCustomTransforms(Transform RootBone, Transform BaseBone)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_PenisRoot = RootBone;
			m_puntoBaseTransform = BaseBone;
		}

		public void SetInitialConfig(bool FollowerInBones, int CantidadDePuntos, Vector3 RotationOffset)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_followersInBones = FollowerInBones;
			m_rotationOffset = RotationOffset;
			if (CantidadDePuntos <= 0)
			{
				throw new NotSupportedException();
			}
			m_cantidadDePuntos = CantidadDePuntos;
		}

		protected override void StartUnityEvent()
		{
			foreach (Rigidbody item in m_RigidBodiesParaIgnorar)
			{
				collidersParaIgnorar.AddRange(item.GetComponentsInChildren<Collider>());
			}
			rootConfig = (PenisPoint.Configuracion)puntosConfig.Clone();
			rootConfig.jointBodyAdmin = (JointBodyAdmin.Configuracion)rootConfig.jointBodyAdmin.Clone();
			rootConfig.jointBodyAdmin.ownRigidIsKinematic = rootPointEsKinematico;
			this.onRootConfigCreated?.Invoke(rootConfig, this);
			this.onRootConfigCreated = null;
			if (m_pushBone == null && m_penisRoot == null)
			{
				throw new ArgumentNullException("animator/m_root", "animator/m_root null reference.");
			}
			if (m_pushBone != null)
			{
				if (m_PenisRoot == null)
				{
					m_PenisRoot = skeletonRoot.FindDeepChild(m_map.penisRoot);
				}
				if (m_PenisRoot == null)
				{
					m_PenisRoot = skeletonRoot.FindDeepChildEndsWith(m_map.penisRoot);
				}
				if (m_puntoBaseTransform == null)
				{
					m_puntoBaseTransform = m_PenisRoot.FindDeepChild(m_map.penisBase);
				}
				m_baseInitialUp = m_puntoBaseTransform.InverseTransformDirection(m_worldUpwardsDirection);
			}
			else
			{
				m_PenisRoot = m_penisRoot;
				m_puntoBaseTransform = m_PenisRoot;
				m_baseInitialUp = m_puntoBaseTransform.InverseTransformDirection(m_worldUpwardsDirection);
			}
			m_PenisLinearChainRenderer = m_PenisRoot.transform.parent.GetComponentInChildren<PenisLinearChainRenderer>();
			SkinnedMeshRenderer skinnedMeshRenderer = m_PenisLinearChainRenderer?.skinnedMeshRenderer;
			if (skinnedMeshRenderer != null)
			{
				m_ConstrainedSkeleton = m_PenisRoot.GetComponentNotNull<ConstrainedSkeleton>();
				if (!m_ConstrainedSkeleton.initiated)
				{
					m_ConstrainedSkeleton.Init(skinnedMeshRenderer);
				}
				m_PenisRoot.GetComponentNotNull<RootBone>().Init(m_ConstrainedSkeleton, GetComponentInParent<Animator>(), Vector3.forward, Vector3.up);
			}
			else
			{
				Transform rootBoneTransform = GetComponentInParent<ICharacter>().rootBoneTransform;
				m_ConstrainedSkeleton = rootBoneTransform.GetComponentNotNull<ConstrainedSkeleton>();
				if (!m_ConstrainedSkeleton.initiated)
				{
					Debug.LogError("el chain de pene deberia comenzar despues de iniciar el ConstrainedSkeleton");
					throw new NotSupportedException("el chain de pene deberia comenzar despues de iniciar el ConstrainedSkeleton");
				}
				if (!rootBoneTransform.GetComponentNotNull<RootBone>().initiated)
				{
					throw new NotSupportedException("el chain de pene deberia comenzar despues de iniciar el RootBone");
				}
			}
			base.StartUnityEvent();
			m_defaultLocalPosition = m_puntoBaseTransform.localPosition;
			m_defaultLocalRotationCorrectedAgainstGravity = (m_defaultLocalRotation = Quaternion.Inverse(m_PenisRoot.rotation) * m_puntoBaseTransform.rotation);
			m_InitialGravityLocalToRoot = m_puntoBaseTransform.InverseTransformDirection(Physics.gravity).normalized;
			SetAngleAgainsGravity(m_angleAgaintsGravity);
			CorrectChainTransform(correctChainScaleOnScaleChange);
			LoadPuntos();
			AddConstraintsToBone(base.rootPunto, -1);
			for (int i = 0; i < base.puntosExcluyendoRootList.Count; i++)
			{
				AddConstraintsToBone(base.puntosExcluyendoRootList[i], i);
			}
			this.addingFollowers = null;
			if (!string.IsNullOrEmpty(m_map.penisTip))
			{
				m_tipBone = m_pushBone.FindDeepChild(m_map.penisTip);
				if (m_tipBone == null)
				{
					Debug.LogWarning("no se encontro penis Tip");
				}
			}
			m_defaultTipLocalPositionFromBase = m_puntoBaseTransform.InverseTransformPoint(m_tipBone.position);
			StartPoints();
			ConfigPunta();
			LoadRootScaleChager();
			StartRootScaleChager();
			base.rootPunto.UpdateMass();
			FixPointsEnOrdenAsc();
			UpdateTotalMass();
			EjecutarEnOrdenAsc(SetDefaultLocalPositions);
			Transform transform = punta.transform;
			m_tipPhysicBone = transform.CreateChild(m_tipBone.name, heredarLayer: true);
			m_tipPhysicBone.localPosition = transform.InverseTransformPoint(m_tipBone.position);
			m_tipPhysicBone.localRotation = Quaternion.identity;
			m_tipPhysicBone.localScale = m_tipBone.localScale;
		}

		protected override void FixingPointsEnOrdenAsc()
		{
			base.FixingPointsEnOrdenAsc();
			rootConfig.jointBodyAdmin.ownRigidIsKinematic = rootPointEsKinematico;
		}

		public override void OnUpdateEvent2()
		{
			m_puedeEstirar = m_puedeEstirarModificable.Or(valor: false);
			if (fixPositions)
			{
				ForceFirstPointToRoot();
				EjecutarEnOrdenAsc(pointPorblemFixerHandler);
			}
		}

		protected override void OnAplicar()
		{
			CorrectChainTransform(correctChainScaleOnScaleChange);
			base.rootPunto.UpdateMass();
			FixPointsEnOrdenAsc();
			UpdateTotalMass();
			ReSubscribeToGlobalUpdater();
		}

		public void RestoreBasePositionRotation()
		{
			m_puntoBaseTransform.localPosition = m_defaultLocalPosition;
			m_puntoBaseTransform.rotation = m_PenisRoot.rotation * m_defaultLocalRotation;
		}

		private void SetDefaultLocalPositions(PenisPoint current)
		{
			Rigidbody connectedBody = current.joint.connectedBody;
			current.connectedDefautLocalPosition = current.jointRigidbody.transform.InverseTransformPoint(connectedBody.transform.position);
		}

		private void ForceFirstPointToRoot(bool debug = false)
		{
			PenisPoint penisPoint = base.rootPunto;
			PenisPoint penisPoint2 = base[0];
			penisPoint2.jointRigidbody.transform.position = penisPoint.jointRigidbody.transform.position;
			penisPoint2.jointRigidbody.transform.rotation = penisPoint.jointRigidbody.transform.rotation;
		}

		private void PositionProblemFix(PenisPoint current)
		{
			bool flag = false;
			bool flag2 = false;
			bool isRoot = current.isRoot;
			Rigidbody connectedBody = current.joint.connectedBody;
			Transform transform = connectedBody.transform;
			Transform transform2 = current.jointRigidbody.transform;
			Vector3 zero = Vector3.zero;
			Vector3 forward = Vector3.forward;
			Vector3 vector = transform2.InverseTransformPoint(transform.position);
			float num = Vector3.Dot(forward, vector.normalized);
			Vector3 vector2 = vector;
			if (!isRoot && num <= 0f)
			{
				vector2 = Math3d.ProjectPointOnPlane(forward, zero, vector);
				flag = (flag2 = true);
			}
			if (vector2.magnitude > m_maxLocalDistanceBetweenPoints)
			{
				flag = (flag2 = true);
				float maxDistanceDelta = m_fixerStepSpeed * Time.fixedDeltaTime;
				vector2 = Vector3.MoveTowards(vector2, vector2.normalized * m_maxLocalDistanceBetweenPoints, maxDistanceDelta);
			}
			if (flag2)
			{
				Vector3 position = transform2.TransformPoint(vector2);
				transform.position = position;
			}
			if (flag)
			{
				Vector3 angularVelocity = (connectedBody.linearVelocity = Vector3.zero);
				connectedBody.angularVelocity = angularVelocity;
				connectedBody.Sleep();
			}
		}

		private void ConfigPunta()
		{
			int capsuleDirection = ExtendedMonoBehaviour.GetCapsuleDirection(puntosConfig.jointAxisAdmin.localUpAxis, puntosConfig.jointAxisAdmin.localRightAxis);
			PenisPoint penisPoint = base.last;
			PenisPointCollider mainCollider = penisPoint.mainCollider;
			Rigidbody connectedBody = penisPoint.joint.connectedBody;
			m_puntaMainCollider = connectedBody.GetComponentNotNull<PenisPointCollider>();
			m_puntaMainCollider.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.penes;
			if (colliderSizeGetter != null)
			{
				if (m_tipBone == null)
				{
					throw new NotSupportedException();
				}
				colliderSizeGetter(null, cantidadDePuntos, m_puntaMainCollider.transform, m_tipBone, out var localLargo, out var localRadius);
				m_puntaMainCollider.Crear(this, localLargo, localRadius, capsuleDirection);
			}
			else
			{
				m_puntaMainCollider.Crear(this, mainCollider, capsuleDirection);
			}
			Transform transform = connectedBody.transform.CreateChild(connectedBody.name + "_Complementario", heredarLayer: false);
			transform.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.penesComplemento;
			m_puntaComplementoCollider = transform.GetComponentNotNull<PenisPointCollider>();
			m_puntaComplementoCollider.CrearCopiando(this, m_puntaMainCollider);
		}

		public void SetUserLocalRotation(Quaternion localRotation)
		{
			m_userLocalRotation = localRotation;
			Quaternion quaternion = m_defaultLocalRotation * m_userLocalRotation;
			puntoBaseTransform.rotation = m_PenisRoot.rotation * quaternion;
			m_defaultLocalRotationCorrectedAgainstGravity = quaternion;
		}

		public void FixUnderSkinPenetrationProyection(Transform skinSurface, float w)
		{
			Vector3 vector = (Vector3.LerpUnclamped(skinSurface.position, m_PenisRoot.position, w) - m_PenisRoot.position) * Mathf.Lerp(1f, m_PenisRoot.localScale.Escala(), 0.5f);
			Vector3 onNormal = m_PenisRoot.rotation * m_defaultLocalRotation * Vector3.forward;
			Vector3 position = Vector3.Project(vector, onNormal) + m_PenisRoot.position;
			puntoBaseTransform.position = position;
		}

		public void SetAngleAgainsGravity(float angle)
		{
			Vector3 normalized = Vector3.Cross(m_InitialGravityLocalToRoot.Value, Vector3.forward).normalized;
			Quaternion quaternion = m_defaultLocalRotation * m_userLocalRotation * Quaternion.AngleAxis(angle, normalized);
			puntoBaseTransform.rotation = m_PenisRoot.rotation * quaternion;
			m_defaultLocalRotationCorrectedAgainstGravity = quaternion;
		}

		protected override void OnRootScaleChanged(object target)
		{
			base.OnRootScaleChanged(target);
			if (correctChainTransformOnScaleChange)
			{
				CorrectChainTransform(correctChainScaleOnScaleChange);
			}
			else if (correctChainScaleOnScaleChange)
			{
				CorrectChainTransformScale();
			}
			base.rootPunto.UpdateMass();
			FixPointsEnOrdenAsc();
			UpdateTotalMass();
		}

		public void UpdateTotalMass()
		{
			m_totalMass = base.rootPunto.principal.mass;
			for (int i = 0; i < base.puntosExcluyendoRootList.Count; i++)
			{
				PenisPoint penisPoint = base.puntosExcluyendoRootList[i];
				m_totalMass += penisPoint.principal.mass;
			}
			this.updatedTotalMass?.Invoke(this);
		}

		public PenisPoint Next(PenisPoint current)
		{
			if (current.isLast)
			{
				return null;
			}
			return base[current.index + 1];
		}

		public PenisPoint previus(PenisPoint current)
		{
			if (current.isRoot)
			{
				return null;
			}
			return base[current.index - 1];
		}

		protected override Transform GetJointTransformOfPoint(int index)
		{
			string nameOfIndex = m_map.GetNameOfIndex(index);
			Transform bone = m_skeletonRoot.FindDeepChild(nameOfIndex);
			Transform copy = GetCopy(bone);
			copy.rotation *= Quaternion.Euler(m_rotationOffset);
			return copy;
		}

		protected override Transform GetTargetBodyTransformOfPoint(int index)
		{
			string nameOfIndex = m_map.GetNameOfIndex(index + 1);
			Transform bone = m_skeletonRoot.FindDeepChild(nameOfIndex);
			Transform copy = GetCopy(bone);
			copy.rotation *= Quaternion.Euler(m_rotationOffset);
			return copy;
		}

		protected override Transform GetCharBoneTargetTransformOfPoint(int index)
		{
			string nameOfIndex = m_map.GetNameOfIndex(index);
			return m_skeletonRoot.FindDeepChild(nameOfIndex);
		}

		public Transform GetCharBoneTarget(int index)
		{
			return GetCharBoneTargetTransformOfPoint(index);
		}

		private Transform GetCopy(Transform bone)
		{
			Transform transform = base.transform.FindChildNotNull(bone.name);
			transform.CopyPositionRotation(bone);
			if (!m_CharBonesDic.ContainsKey(transform))
			{
				m_CharBonesDic.Add(transform, bone);
			}
			return transform;
		}

		protected override Transform GetTargetBodyTransformOfRootPoint()
		{
			return GetJointTransformOfPoint(0);
		}

		protected override void CustomizarPuntoRoot(PenisPoint punto)
		{
			base.CustomizarPuntoRoot(punto);
			punto.configuracion = rootConfig;
			AddComponentsToBone(punto, -1);
			AddPuntoParams(punto);
		}

		protected override void CustomizarPunto(PenisPoint punto, int index)
		{
			base.CustomizarPunto(punto, index);
			punto.colliderSizeGetter = colliderSizeGetter;
			AddComponentsToBone(punto, index);
			AddPuntoParams(punto, index);
		}

		protected override void AfterStartPoint(PenisPoint point)
		{
			base.AfterStartPoint(point);
			LimitarPolaridadDeAxis component = point.joint.GetComponent<LimitarPolaridadDeAxis>();
			if (component != null)
			{
				component.estaLimitando = (LimitarPolaridadDeAxis p) => !m_puedeEstirar;
			}
		}

		private void AddPuntoParams(PenisPoint punto, int index = -1)
		{
			punto.chain = this;
			punto.index = index;
		}

		private void AddComponentsToBone(PenisPoint punto, int index)
		{
			Transform targetBodyTransform = punto.targetBodyTransform;
			Transform transform = m_CharBonesDic[punto.targetBodyTransform];
			if (m_followersInBones)
			{
				punto.trasnformCopier = transform.gameObject.AddComponent<TrasnformCopier>();
			}
			else
			{
				punto.trasnformCopier = targetBodyTransform.gameObject.AddComponent<TrasnformCopier>();
			}
			GlobalUpdater.UpdateType updateEvent = m_followerUpdateEvent;
			int updateIndex = 0;
			if (m_delegateGetFollowerUpdateEventOfIndex != null)
			{
				m_delegateGetFollowerUpdateEventOfIndex(index, out updateIndex, out updateEvent);
			}
			Quaternion rotationOffset = Quaternion.Inverse(Quaternion.Euler(m_rotationOffset));
			Vector3 poitionOffset = Vector3.zero;
			bool followScale = false;
			bool usarScaleMod = false;
			this.addingFollowers?.Invoke(punto.trasnformCopier, index, ref poitionOffset, ref rotationOffset, ref followScale, ref usarScaleMod, this);
			Vector3? scaleMod = ((!usarScaleMod) ? ((Vector3?)null) : new Vector3?(Vector3.one));
			punto.trasnformCopier.Init(followScale, transform, targetBodyTransform, updateEvent, updateIndex, useEvent2: false, rotationOffset.eulerAngles, poitionOffset, scaleMod);
		}

		public void OverrideMaxBoneZAxisRotation(float value)
		{
			if (base.isStared)
			{
				Debug.LogError("debe hacerse antes del start");
			}
			else
			{
				m_maxBoneZAxisRotation = value;
			}
		}

		private void AddConstraintsToBone(PenisPoint punto, int index)
		{
			Transform transform = m_CharBonesDic[punto.targetBodyTransform];
			if (m_ConstrainedSkeleton != null)
			{
				LimitAxisRotationPhysicsUserForSkeleton componentNotNull = transform.GetComponentNotNull<LimitAxisRotationPhysicsUserForSkeleton>();
				componentNotNull.limitAxisRotationConfig.maxAngle = m_maxBoneZAxisRotation;
				componentNotNull.limitAxisRotationConfig.rotationAxis = m_ConstrainedSkeleton.GetComponent<RootBone>().boneLocalForward;
				componentNotNull.Init(m_ConstrainedSkeleton, transform, m_constraintRootOverride);
			}
			else
			{
				Debug.LogWarning(punto.name + " no tendra contraints.", punto);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Fix Penis Puntos",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			FixPointsEnOrdenAsc();
		}
	}
}
