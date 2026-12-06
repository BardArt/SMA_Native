using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Behaviours.Runtime.Physcis;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Semens
{
	public sealed class SemenPunto : AplicableCustomMonobehaviour
	{
		public class OnBindingEventArgs
		{
			private bool m_aborted;

			private bool m_forced;

			private bool m_ignorarColliderPhysics;

			private bool m_ignorarColliderScript;

			private float m_durationTimeMod;

			public bool aborted
			{
				get
				{
					if (!m_forced)
					{
						return m_aborted;
					}
					return false;
				}
			}

			public bool forced => m_forced;

			public bool ignorarColliderPhysics => m_ignorarColliderPhysics;

			public bool ignorarColliderScript => m_ignorarColliderScript;

			public float durationTimeMod => m_durationTimeMod;

			[Obsolete("", true)]
			public void Abort(bool IgnorarCollider)
			{
				m_aborted = true;
			}

			public void AbortV2(bool IgnorarColliderPhysics, bool IgnorarColliderScript, float durationTimeMod = 1f)
			{
				m_aborted = true;
				m_ignorarColliderPhysics = IgnorarColliderPhysics;
				m_ignorarColliderScript = IgnorarColliderScript;
				m_durationTimeMod = durationTimeMod;
			}

			public void ForceBind()
			{
				m_forced = true;
			}

			public void Clear()
			{
				m_aborted = false;
				m_forced = false;
				m_ignorarColliderPhysics = false;
				m_ignorarColliderScript = false;
				m_durationTimeMod = 1f;
			}
		}

		public delegate void OnBindingHandler(Collision collision, Collider other, OnBindingEventArgs args, SemenPunto sender);

		public delegate void OnBindedHandler(Collision collision, Collider other, SemenPunto sender);

		public class Pose
		{
			public Vector3 position;

			public Quaternion rotation;

			public Vector3 scale;
		}

		[Serializable]
		public class Config
		{
			public float colliderRadius = 0.002f;

			public float maxVelocityOnBreak = 60f;

			public float duracion = 120f;

			public StretchToConfig stretchToConfig = new StretchToConfig();
		}

		public const float defaultParticleRadius = 0.002f;

		[SerializeField]
		private ModificableDeFloat m_duracionModificador = new ModificableDeFloat(1f);

		public bool reduceScaleByLifeTime;

		public Config config = new Config();

		[SerializeReference]
		private ModificadorDeFloat m_ownDurationModPorBindState;

		[SerializeReference]
		private ModificadorDeFloat m_ownDurationModPorNextIsLost;

		[SerializeReference]
		private ModificadorDeFloat m_ownDurationModPorPreviusIsLost;

		[ReadOnlyUI]
		[SerializeField]
		private PuntoGenerico m_PuntoGenerico;

		[ReadOnlyUI]
		[SerializeField]
		private Renderer m_Renderer;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lifeTimeWeight;

		[ReadOnlyUI]
		[SerializeField]
		private Rigidbody m_rigid;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_rigidTransform;

		[ReadOnlyUI]
		[SerializeField]
		private SphereCollider m_collider;

		[ReadOnlyUI]
		[SerializeField]
		private CollisionEnterBroadcasterTValle m_CollisionBroadCaster;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isBinded;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isManualMode;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_lastVelocityChangeApplyed;

		[SerializeField]
		private TipoDeSemen m_tipo;

		[ConstraintType(typeof(ICharacter), true)]
		[SerializeField]
		private UnityEngine.Object m_owner;

		[ConstraintType(typeof(IPeneSimple), true)]
		[SerializeField]
		private UnityEngine.Object m_ownerPene;

		[ReadOnlyUI]
		[SerializeField]
		private SemenPunto m_previus;

		[ReadOnlyUI]
		[SerializeField]
		private SemenPunto m_next;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_skeleton;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_bone1;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_bone2;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_StretchedBone;

		[ReadOnlyUI]
		[SerializeField]
		private TransformFollowersNoScaleLastUser m_BodyFollower;

		[ReadOnlyUI]
		[SerializeField]
		private TransformFollowersAfterLastUser m_NextFollower;

		[ReadOnlyUI]
		[SerializeField]
		private StretchToAfterLastStandaloneUser m_StretchTo;

		private Vector3 m_bone2InitialLocalPositionFromBone1;

		[ReadOnlyUI]
		[SerializeField]
		private EmulatedStepVelocitySaver m_EmulatedStepVelocitySaver;

		[ReadOnlyUI]
		[SerializeField]
		private Joint m_BindJoint;

		[ReadOnlyUI]
		[SerializeField]
		private Collider m_BindCollider;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_BindJointLocalPosition;

		private OnBindingEventArgs m_OnBindingEventArgs = new OnBindingEventArgs();

		private Pose m_defaultLocalSkeletonPose = new Pose();

		private CoroutineCapsule m_CheckDistanceToNextCoroutine;

		private CoroutineCapsule m_WaitToBindCoroutine;

		private CoroutineCapsule m_CheckDurationCoroutine;

		[SerializeField]
		[ReadOnlyUI]
		private float m_distanceToBreak;

		[SerializeField]
		[ReadOnlyUI]
		private float m_distanceToBreakMod;

		[SerializeField]
		[ReadOnlyUI]
		private float m_waitToBindTime;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_puedeHacerBind;

		[SerializeField]
		private ModificableDeBool m_puedeHacerBindAnd = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[ReadOnlyUI]
		[SerializeField]
		private float m_startTime;

		[ReadOnlyUI]
		[SerializeField]
		private PhysicsMaterial m_PhysicMaterialInstance;

		[ReadOnlyUI]
		[SerializeField]
		private PhysicsMaterial m_PhysicMaterialOriginal;

		private HashSet<Collider> m_ignoringColliders = new HashSet<Collider>();

		public ModificableDeFloat duracionModificador => m_duracionModificador;

		public IStepVelocitySaverEmulated stepVelocity => m_EmulatedStepVelocitySaver;

		public bool isBinded => m_isBinded;

		public bool isManualMode => m_isManualMode;

		public Rigidbody body => m_rigid;

		public Transform bodyTransform => m_rigidTransform;

		public SphereCollider semenCollider => m_collider;

		public Vector3 lastImpulseApplyed => m_lastVelocityChangeApplyed;

		public float particleWorldRarius
		{
			get
			{
				if (m_collider == null)
				{
					return 0f;
				}
				return m_collider.radius * m_collider.transform.lossyScale.Escala();
			}
		}

		public CollisionEnterBroadcasterTValle collisionBroadCaster => m_CollisionBroadCaster;

		public ICharacter owner
		{
			get
			{
				return m_owner as ICharacter;
			}
			private set
			{
				m_owner = value as UnityEngine.Object;
			}
		}

		public IPeneSimple ownerPene
		{
			get
			{
				return m_ownerPene as IPeneSimple;
			}
			private set
			{
				m_ownerPene = value as UnityEngine.Object;
			}
		}

		public SemenPunto previus => m_previus;

		public SemenPunto next => m_next;

		public float distanceToBreakMod
		{
			get
			{
				return m_distanceToBreakMod;
			}
			set
			{
				m_distanceToBreakMod = value;
			}
		}

		public ModificableDeBool puedeHacerBindAnd => m_puedeHacerBindAnd;

		public float startTime => m_startTime;

		public TipoDeSemen tipo => m_tipo;

		public event OnBindingHandler onBinding;

		public event OnBindedHandler onBinded;

		public event Action<SemenPunto> onUnBinded;

		public event Action<SemenPunto> onBreak;

		public event Action<SemenPunto> onBreakRested;

		public void SetTipo(TipoDeSemen Tipo)
		{
			m_tipo = Tipo;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		public void Init(ICharacter Owner, IPeneSimple OwnerPene, int indexInChain, SemenPunto previus, SemenPunto next, Rigidbody rigid, SphereCollider collider, Renderer renderer)
		{
			owner = Owner;
			ownerPene = OwnerPene;
			m_previus = previus;
			m_next = next;
			m_rigid = rigid;
			m_rigidTransform = m_rigid.transform;
			m_Renderer = renderer;
			m_collider = collider;
			m_CollisionBroadCaster = m_rigid.GetComponentNotNull<CollisionEnterBroadcasterTValle>();
			m_CollisionBroadCaster.onCollision += M_CollisionBoradCaster_onCollision;
			m_PuntoGenerico = rigid.GetComponent<PuntoGenerico>();
			FindSemenBones(base.transform, out m_skeleton, out var _, out m_bone1, out m_bone2, out m_StretchedBone);
			m_defaultLocalSkeletonPose.position = m_skeleton.localPosition;
			m_defaultLocalSkeletonPose.rotation = m_skeleton.localRotation;
			m_defaultLocalSkeletonPose.scale = m_skeleton.localScale;
			m_EmulatedStepVelocitySaver = m_rigid.GetComponentNotNull<EmulatedStepVelocitySaver>();
			m_bone2InitialLocalPositionFromBone1 = m_bone1.InverseTransformPoint(m_bone2.position);
			m_distanceToBreak = m_bone2InitialLocalPositionFromBone1.magnitude * 11f;
			m_PhysicMaterialOriginal = collider.sharedMaterial;
			Initialize();
		}

		public static void FindSemenBones(Transform semen, out Transform skeleton, out Transform bone0, out Transform bone1, out Transform bone2, out Transform StretchedBone)
		{
			skeleton = semen.FindDeepChildStartWith("Skeleton");
			if (skeleton == null)
			{
				throw new ArgumentNullException("m_skeleton", "m_skeleton null reference.");
			}
			bone0 = semen.FindDeepChildStartWith("Bone0");
			if (bone0 == null)
			{
				throw new ArgumentNullException("m_bone0", "m_bone0 null reference.");
			}
			bone1 = semen.FindDeepChildStartWith("Bone1");
			if (bone1 == null)
			{
				throw new ArgumentNullException("m_bone1", "m_bone1 null reference.");
			}
			bone2 = semen.FindDeepChildStartWith("Bone2");
			if (bone2 == null)
			{
				throw new ArgumentNullException("m_bone2", "m_bone2 null reference.");
			}
			StretchedBone = semen.FindDeepChildStartWith("Stretched");
			if (StretchedBone == null)
			{
				throw new ArgumentNullException("m_StretchedBone", "m_StretchedBone null reference.");
			}
		}

		public static void GetSemenBonesLocalScales(SemenPunto semen, out Vector3 skeletonLocalScales, out Vector3 bone1LocalScales, out Vector3 bone2LocalScales, out Vector3 StretchedBoneLocalScales)
		{
			skeletonLocalScales = semen.m_skeleton.lossyScale;
			bone1LocalScales = semen.m_bone1.localScale;
			bone2LocalScales = semen.m_bone2.localScale;
			StretchedBoneLocalScales = semen.m_StretchedBone.localScale;
		}

		public static void GetSemenStretchedBoneLocalRotation(SemenPunto semen, out Quaternion stretchedBoneLocalRotation)
		{
			stretchedBoneLocalRotation = Quaternion.Inverse(semen.m_bone1.rotation) * semen.m_StretchedBone.rotation;
		}

		public void ChangeVelocity(Vector3 impulseDirection, float magniture)
		{
			impulseDirection = impulseDirection.normalized;
			m_lastVelocityChangeApplyed = impulseDirection * magniture;
			changeVelocity(m_lastVelocityChangeApplyed);
		}

		public void ReApplyLastVelocityChange()
		{
			changeVelocity(m_lastVelocityChangeApplyed);
		}

		private void changeVelocity(Vector3 velocityChange)
		{
			m_rigid.AddForce(velocityChange, ForceMode.VelocityChange);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_BodyFollower = m_bone1.GetComponentNotNull<TransformFollowersNoScaleLastUser>();
			m_BodyFollower.Init(m_bone1, m_rigidTransform);
			if (m_next != null)
			{
				m_NextFollower = m_bone2.GetComponentNotNull<TransformFollowersAfterLastUser>();
				m_NextFollower.Init(m_bone2, base.transform, m_next.m_bone1, m_next.transform);
			}
			else
			{
				OnBreak(force: false);
			}
			m_StretchTo = m_StretchedBone.GetComponentNotNull<StretchToAfterLastStandaloneUser>();
			m_StretchTo.stretchToConfig = config.stretchToConfig;
			m_StretchTo.Init(m_StretchedBone, m_bone2);
			m_CheckDistanceToNextCoroutine = new CoroutineCapsule(CheckDistanceToNextRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		public void StartCheckDuration()
		{
			if (m_CheckDurationCoroutine != null)
			{
				Debug.LogError("Solo se puede estableser CheckDuration una sola vez", this);
				return;
			}
			m_startTime = Time.time;
			m_CheckDurationCoroutine = new CoroutineCapsule(CheckDurationRutine(config.duracion / 20f), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			if (base.isStared && !m_CheckDurationCoroutine.ejecutandose)
			{
				m_CheckDurationCoroutine.Start();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ownDurationModPorBindState = m_duracionModificador.ObtenerModificadorNotNull(this);
			m_ownDurationModPorNextIsLost = m_duracionModificador.ObtenerModificadorNotNull("NextIsLost");
			m_ownDurationModPorPreviusIsLost = m_duracionModificador.ObtenerModificadorNotNull("PreviusIsLost");
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ownDurationModPorBindState?.TryRemoverDeOwner();
			m_ownDurationModPorBindState = null;
			m_ownDurationModPorNextIsLost?.TryRemoverDeOwner();
			m_ownDurationModPorNextIsLost = null;
			m_ownDurationModPorPreviusIsLost?.TryRemoverDeOwner();
			m_ownDurationModPorPreviusIsLost = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_previus?.OnNextIsLost(this);
			m_next?.OnPreviusIsLost(this);
			if (m_PhysicMaterialInstance != null)
			{
				UnityEngine.Object.Destroy(m_PhysicMaterialInstance);
			}
			m_PhysicMaterialInstance = null;
		}

		public void SetWaitToBind(float waitToBindtime)
		{
			m_waitToBindTime = waitToBindtime;
		}

		public void StartWaitToBind()
		{
			if (m_WaitToBindCoroutine != null)
			{
				Debug.LogError("Solo se puede estableser waitToBind una sola vez", this);
				return;
			}
			if (isBinded)
			{
				Debug.LogError("WaitToBind debe ser establecido antes", this);
				return;
			}
			m_WaitToBindCoroutine = new CoroutineCapsule(WaitToBindRutine(m_waitToBindTime), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			if (base.isStared && !m_WaitToBindCoroutine.ejecutandose)
			{
				m_WaitToBindCoroutine.Start();
			}
		}

		private IEnumerator WaitToBindRutine(float timeLeft)
		{
			float timeLeftInicial = timeLeft;
			m_puedeHacerBind = false;
			if (m_PhysicMaterialInstance != null)
			{
				UnityEngine.Object.Destroy(m_PhysicMaterialInstance);
			}
			m_PhysicMaterialInstance = null;
			m_collider.sharedMaterial = m_PhysicMaterialOriginal;
			if (timeLeft > 0f)
			{
				m_PhysicMaterialInstance = UnityEngine.Object.Instantiate(m_collider.sharedMaterial);
				m_collider.sharedMaterial = m_PhysicMaterialInstance;
				m_PhysicMaterialInstance.frictionCombine = PhysicsMaterialCombine.Average;
				PhysicsMaterial physicMaterialInstance = m_PhysicMaterialInstance;
				float dynamicFriction = (m_PhysicMaterialInstance.staticFriction = 0f);
				physicMaterialInstance.dynamicFriction = dynamicFriction;
			}
			yield return null;
			while (timeLeft > 0f)
			{
				timeLeft -= Time.deltaTime;
				if (m_PhysicMaterialInstance != null)
				{
					PhysicsMaterial physicMaterialInstance2 = m_PhysicMaterialInstance;
					float dynamicFriction = (m_PhysicMaterialInstance.staticFriction = Mathf.InverseLerp(timeLeftInicial, 0f, timeLeft).OutPow(3f));
					physicMaterialInstance2.dynamicFriction = dynamicFriction;
				}
				yield return null;
			}
			if (m_PhysicMaterialInstance != null)
			{
				UnityEngine.Object.Destroy(m_PhysicMaterialInstance);
			}
			m_PhysicMaterialInstance = null;
			m_collider.sharedMaterial = m_PhysicMaterialOriginal;
			m_puedeHacerBind = true;
			m_WaitToBindCoroutine.Stop();
		}

		private IEnumerator CheckDistanceToNextRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.1f.Random(0.333f));
			while (true)
			{
				yield return w;
				if (m_next == null)
				{
					break;
				}
				if (DistanceToNextSuperada())
				{
					OnNextIsLost(m_next);
					break;
				}
			}
			m_CheckDistanceToNextCoroutine.Stop();
		}

		private IEnumerator CheckDistanceToBindedRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.1f.Random(0.333f));
			while (true)
			{
				yield return w;
				if (!(m_BindJoint == null))
				{
					if (m_BindJoint.connectedBody == null || DistanceToBindJointSuperada(0.333f))
					{
						UnBind();
						break;
					}
					continue;
				}
				break;
			}
		}

		public void DisableVisual(bool disable)
		{
			if (!(m_Renderer == null))
			{
				if (disable)
				{
					m_Renderer.gameObject.layer = ConfiguracionGlobal.layersStatic.ignoreAll;
				}
				else
				{
					m_Renderer.gameObject.layer = ConfiguracionGlobal.layersStatic.@default;
				}
			}
		}

		public void SendVisualToLayer(int layer)
		{
			if (!(m_Renderer == null))
			{
				m_Renderer.gameObject.layer = layer;
			}
		}

		public bool DistanceToNextSuperada(float distanceMod = 1f)
		{
			if (m_next == null)
			{
				return false;
			}
			return DistanceToSuperada(m_next.m_rigidTransform, distanceMod);
		}

		public bool DistanceToNextSuperadaUnSafe(float distanceMod = 1f)
		{
			return DistanceToSuperada(m_next.m_rigidTransform, distanceMod);
		}

		public bool DistanceToPreviusSuperada(float distanceMod = 1f)
		{
			if (m_previus == null)
			{
				return false;
			}
			return DistanceToSuperada(m_previus.m_rigidTransform, distanceMod);
		}

		public float GetLocalDistanceToBreak()
		{
			return m_distanceToBreak * m_distanceToBreakMod;
		}

		private bool DistanceToSuperada(Transform trans, float distanceMod = 1f)
		{
			float sqrMagnitude = m_rigidTransform.InverseTransformPoint(trans.position).sqrMagnitude;
			float num = GetLocalDistanceToBreak() * distanceMod;
			return sqrMagnitude >= num * num;
		}

		private bool DistanceToBindJointSuperada(float distanceMod = 1f)
		{
			Transform transform = m_BindJoint?.connectedBody?.transform;
			if (transform == null)
			{
				return true;
			}
			Vector3 position = transform.TransformPoint(m_BindJointLocalPosition);
			float sqrMagnitude = m_rigidTransform.InverseTransformPoint(position).sqrMagnitude;
			float num = GetLocalDistanceToBreak() * distanceMod;
			return sqrMagnitude >= num * num;
		}

		public void SyncToBody()
		{
			m_bone1.parent = null;
			if (m_bone2.parent != m_bone1)
			{
				m_bone2.parent = null;
			}
			m_rigidTransform.parent = null;
			base.transform.SetPositionAndRotation(m_rigidTransform.position, m_rigidTransform.rotation);
			m_skeleton.localPosition = m_defaultLocalSkeletonPose.position;
			m_skeleton.localRotation = m_defaultLocalSkeletonPose.rotation;
			m_skeleton.localScale = m_defaultLocalSkeletonPose.scale;
			m_bone1.SetPositionAndRotation(m_rigidTransform.position, m_rigidTransform.rotation);
			m_bone1.parent = m_skeleton;
			if (m_bone2.parent == null)
			{
				m_bone2.parent = m_skeleton;
			}
			m_rigidTransform.parent = base.transform;
		}

		public void SetManualMode()
		{
			UnBind();
			SyncToBody();
			m_isManualMode = true;
			m_rigid.isKinematic = true;
			m_collider.enabled = false;
			m_EmulatedStepVelocitySaver.enabled = false;
			m_CollisionBroadCaster.enabled = false;
			m_BodyFollower.enabled = false;
			if (IsJointUnnecessary())
			{
				DestroySemenJoint();
			}
			m_previus?.OnNextManualMode(this);
			m_next?.OnPreviusManualMode(this);
			foreach (Component item in from c in m_rigid.GetComponentsInChildren<Component>()
				where c != m_rigid && !(c is Transform)
				select c)
			{
				UnityEngine.Object.Destroy(item);
			}
			UnityEngine.Object.Destroy(m_rigid);
			m_ownDurationModPorBindState.valor.valor = 1f;
		}

		public void OnPreviusManualMode(SemenPunto previus)
		{
		}

		public void OnNextManualMode(SemenPunto next)
		{
			if (IsJointUnnecessary())
			{
				DestroySemenJoint();
			}
		}

		public void OnPreviusIsLost(SemenPunto previus)
		{
			if (!base.isDestroyed && !(this == null))
			{
				m_previus = null;
				if (m_ownDurationModPorPreviusIsLost != null)
				{
					m_ownDurationModPorPreviusIsLost.valor.valor = 0.3333f;
				}
			}
		}

		public void OnNextIsLost(SemenPunto next)
		{
			if (!base.isDestroyed && !(this == null))
			{
				DestroySemenJoint();
				OnBreak(force: true);
				m_next = null;
				if (m_ownDurationModPorNextIsLost != null)
				{
					m_ownDurationModPorNextIsLost.valor.valor = 0.3333f;
				}
			}
		}

		public void DestroySemenJoint()
		{
			if (m_PuntoGenerico?.joint != null)
			{
				m_PuntoGenerico.OnJointBreak(float.PositiveInfinity);
				UnityEngine.Object.Destroy(m_PuntoGenerico.joint);
				m_PuntoGenerico = null;
			}
		}

		public bool IsJointUnnecessary()
		{
			if (m_isManualMode)
			{
				if (m_next != null)
				{
					return m_next.m_isManualMode;
				}
				return false;
			}
			return false;
		}

		private void M_CollisionBoradCaster_onCollision(Collision collision, Rigidbody arg2, Collider arg3)
		{
			if (!m_puedeHacerBindAnd.And(m_puedeHacerBind) || m_isManualMode || !base.isActiveAndEnabled || m_isBinded)
			{
				return;
			}
			Collider collider = collision.collider;
			if (m_ignoringColliders.Contains(collider) || collider.GetComponentInParent<SemenPunto>() != null)
			{
				return;
			}
			m_OnBindingEventArgs.Clear();
			this.onBinding?.Invoke(collision, collider, m_OnBindingEventArgs, this);
			if (m_OnBindingEventArgs.aborted)
			{
				if (m_OnBindingEventArgs.ignorarColliderPhysics)
				{
					Physics.IgnoreCollision(collider, m_collider, ignore: true);
				}
				if (m_OnBindingEventArgs.ignorarColliderScript)
				{
					m_ignoringColliders.Add(collider);
				}
				m_ownDurationModPorBindState.valor.valor = m_OnBindingEventArgs.durationTimeMod;
				return;
			}
			if (collider.attachedRigidbody == null)
			{
				m_BindCollider = collider;
				m_isBinded = true;
				Physics.IgnoreCollision(m_BindCollider, m_collider, ignore: true);
				SetManualMode();
				this.onBinded?.Invoke(collision, m_BindCollider, this);
				m_ownDurationModPorBindState.valor.valor = 0.5f;
				return;
			}
			m_BindCollider = collider;
			if (m_BindCollider.attachedRigidbody.isKinematic)
			{
				m_BindJoint = m_rigid.gameObject.AddComponent<FixedJoint>();
			}
			else
			{
				ConfigurableJoint configurableJoint = m_rigid.gameObject.AddComponent<ConfigurableJoint>();
				ConfigurableJointMotion configurableJointMotion = (configurableJoint.angularZMotion = ConfigurableJointMotion.Free);
				ConfigurableJointMotion configurableJointMotion3 = (configurableJoint.angularYMotion = configurableJointMotion);
				ConfigurableJointMotion configurableJointMotion5 = (configurableJoint.angularXMotion = configurableJointMotion3);
				ConfigurableJointMotion configurableJointMotion7 = (configurableJoint.zMotion = configurableJointMotion5);
				ConfigurableJointMotion xMotion = (configurableJoint.yMotion = configurableJointMotion7);
				configurableJoint.xMotion = xMotion;
				m_BindJoint = configurableJoint;
				float positionSpring = 10000f * body.mass;
				float positionSpring2 = 500f * body.mass;
				configurableJoint.xDrive = new JointDrive
				{
					maximumForce = float.MaxValue,
					positionSpring = positionSpring
				};
				configurableJoint.yDrive = new JointDrive
				{
					maximumForce = float.MaxValue,
					positionSpring = positionSpring
				};
				configurableJoint.zDrive = new JointDrive
				{
					maximumForce = float.MaxValue,
					positionSpring = positionSpring
				};
				configurableJoint.angularXDrive = new JointDrive
				{
					maximumForce = float.MaxValue,
					positionSpring = positionSpring2
				};
				configurableJoint.angularYZDrive = new JointDrive
				{
					maximumForce = float.MaxValue,
					positionSpring = positionSpring2
				};
			}
			m_BindJoint.connectedBody = m_BindCollider.attachedRigidbody;
			m_BindJointLocalPosition = m_BindJoint.connectedBody.transform.InverseTransformPoint(bodyTransform.position);
			m_isBinded = true;
			Physics.IgnoreCollision(m_BindCollider, m_collider, ignore: true);
			this.onBinded?.Invoke(collision, m_BindCollider, this);
			m_ownDurationModPorBindState.valor.valor = 0.25f;
			StartCoroutine(CheckDistanceToBindedRutine());
		}

		private void OnBreak(bool force)
		{
			if (force || m_next == null || !m_next.m_isManualMode)
			{
				StartCoroutine(ActivateFollowBone2());
				m_next?.OnPreviusIsLost(this);
				this.onBreak?.Invoke(this);
			}
		}

		public void UnBind()
		{
			if ((bool)m_BindCollider && (bool)m_collider)
			{
				Physics.IgnoreCollision(m_BindCollider, m_collider, ignore: false);
				m_ignoringColliders.Clear();
			}
			if (m_rigid != null)
			{
				m_rigid.isKinematic = false;
			}
			if ((bool)m_BindJoint)
			{
				UnityEngine.Object.Destroy(m_BindJoint);
			}
			m_BindJoint = null;
			m_BindCollider = null;
			m_BindJoint = null;
			m_isBinded = false;
			if (m_ownDurationModPorBindState != null)
			{
				m_ownDurationModPorBindState.valor.valor = 1f;
			}
			this.onUnBinded?.Invoke(this);
		}

		private IEnumerator ActivateFollowBone2()
		{
			if (m_NextFollower != null)
			{
				UnityEngine.Object.Destroy(m_NextFollower);
			}
			m_NextFollower = null;
			Vector3 smoothDampVelocity = Vector3.zero;
			Vector3 forward = m_bone2.forward;
			m_bone2.parent = null;
			m_bone2.parent = m_bone1;
			Vector3 localTargetOnBreak = m_bone1.InverseTransformDirection(forward).normalized * (config.colliderRadius * 0.25f);
			while (!ExtendedMonoBehaviour.AlmostEqual(m_bone2.localPosition, localTargetOnBreak) || !ExtendedMonoBehaviour.AlmostEqual(m_bone2.localRotation, Quaternion.identity))
			{
				yield return null;
				m_bone2.localPosition = Vector3.SmoothDamp(m_bone2.localPosition, localTargetOnBreak, ref smoothDampVelocity, 0.001f, config.maxVelocityOnBreak);
				m_bone2.localRotation = Quaternion.RotateTowards(m_bone2.localRotation, Quaternion.identity, 180f * Time.deltaTime * 0.2f);
			}
			this.onBreakRested?.Invoke(this);
		}

		public float DuracionTotal()
		{
			return m_duracionModificador.ModificarValor(config.duracion) * Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.semenDurationMod;
		}

		private IEnumerator CheckDurationRutine(float interval)
		{
			WaitForSeconds w = new WaitForSeconds(interval.Random(0.2f));
			yield return null;
			float num = DuracionTotal();
			while (Time.time - m_startTime < num)
			{
				m_lifeTimeWeight = Mathf.InverseLerp(0f, num, Time.time - m_startTime);
				if (reduceScaleByLifeTime)
				{
					m_skeleton.localScale = Vector3.one * Mathf.Clamp(1f - m_lifeTimeWeight, 0.01f, 1f).InPow(3f);
				}
				yield return w;
				num = DuracionTotal();
			}
			m_CheckDurationCoroutine.Stop();
			if (base.gameObject != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Detener todas las corutines DEBUG",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_CheckDistanceToNextCoroutine?.Stop();
			m_WaitToBindCoroutine?.Stop();
			m_CheckDurationCoroutine?.Stop();
		}
	}
}
