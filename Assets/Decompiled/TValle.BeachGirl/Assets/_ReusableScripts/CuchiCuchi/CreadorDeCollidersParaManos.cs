using System;
using System.Collections.Generic;
using Assets._ReusableScripts.BoneColliders;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Colliders;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Serializable]
	public class CreadorDeCollidersParaManos
	{
		[Serializable]
		public class Medidas
		{
			public float handAncho = 0.022f;

			public float handAncho2 = 0.0225f;

			public float handAncho2Offset = 0.333f;

			public float thumbProximal = 0.022f;

			public float thumbIntermediate = 0.019f;

			public float thumbDistal = 0.015f;

			public float indexProximal = 0.019f;

			public float indexIntermediate = 0.0165f;

			public float indexDistal = 0.0145f;

			public float middleProximal = 0.02f;

			public float middleIntermediate = 0.017f;

			public float middleDistal = 0.015f;

			public float ringProximal = 0.018f;

			public float ringIntermediate = 0.0155f;

			public float ringDistal = 0.0135f;

			public float littleProximal = 0.013f;

			public float littleIntermediate = 0.0115f;

			public float littleDistal = 0.0105f;

			public void MultiplicarManoPor(float mult)
			{
				handAncho *= mult;
			}

			public void MultiplicarThumpPor(float mult)
			{
				thumbProximal *= mult;
				thumbIntermediate *= mult;
				thumbDistal *= mult;
			}

			public void MultiplicarDedosPorIgnorandoThump(float mult)
			{
				indexProximal *= mult;
				indexIntermediate *= mult;
				indexDistal *= mult;
				middleProximal *= mult;
				middleIntermediate *= mult;
				middleDistal *= mult;
				ringProximal *= mult;
				ringIntermediate *= mult;
				ringDistal *= mult;
				littleProximal *= mult;
				littleIntermediate *= mult;
				littleDistal *= mult;
			}

			public void MultiplicarDedosPor(float mult)
			{
				thumbProximal *= mult;
				thumbIntermediate *= mult;
				thumbDistal *= mult;
				indexProximal *= mult;
				indexIntermediate *= mult;
				indexDistal *= mult;
				middleProximal *= mult;
				middleIntermediate *= mult;
				middleDistal *= mult;
				ringProximal *= mult;
				ringIntermediate *= mult;
				ringDistal *= mult;
				littleProximal *= mult;
				littleIntermediate *= mult;
				littleDistal *= mult;
			}

			public void MultiplicarTodoPor(float mult)
			{
				handAncho *= mult;
				thumbProximal *= mult;
				thumbIntermediate *= mult;
				thumbDistal *= mult;
				indexProximal *= mult;
				indexIntermediate *= mult;
				indexDistal *= mult;
				middleProximal *= mult;
				middleIntermediate *= mult;
				middleDistal *= mult;
				ringProximal *= mult;
				ringIntermediate *= mult;
				ringDistal *= mult;
				littleProximal *= mult;
				littleIntermediate *= mult;
				littleDistal *= mult;
			}
		}

		[Serializable]
		public class Colliders
		{
			[SerializeField]
			[ReadOnlyUI]
			private CreadorDeCollidersParaManos m_parent;

			public HandCenterCollider handCenter;

			public SphereParteCollider handCenter2;

			public CapsuleParteCollider handTothumb;

			public CapsuleParteCollider handToindex;

			public CapsuleParteCollider handTomiddle;

			public CapsuleParteCollider handToring;

			public CapsuleParteCollider handTolittle;

			public AnimatorDedoParteCollider thumbProximal;

			public AnimatorDedoParteCollider thumbIntermediate;

			public AnimatorDedoParteCollider thumbDistal;

			public AnimatorDedoParteCollider indexProximal;

			public AnimatorDedoParteCollider indexIntermediate;

			public AnimatorDedoParteCollider indexDistal;

			public AnimatorDedoParteCollider middleProximal;

			public AnimatorDedoParteCollider middleIntermediate;

			public AnimatorDedoParteCollider middleDistal;

			public AnimatorDedoParteCollider ringProximal;

			public AnimatorDedoParteCollider ringIntermediate;

			public AnimatorDedoParteCollider ringDistal;

			public AnimatorDedoParteCollider littleProximal;

			public AnimatorDedoParteCollider littleIntermediate;

			public AnimatorDedoParteCollider littleDistal;

			public void Init(CreadorDeCollidersParaManos parent)
			{
				if (parent == null)
				{
					throw new ArgumentNullException("parent", "parent null reference.");
				}
				m_parent = parent;
			}

			public AnimatorDedoParteCollider GetAnimatorCollider(HumanBodyBones bone)
			{
				switch (bone)
				{
				case HumanBodyBones.RightThumbProximal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return thumbProximal;
				case HumanBodyBones.LeftThumbProximal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return thumbProximal;
				case HumanBodyBones.RightThumbIntermediate:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return thumbIntermediate;
				case HumanBodyBones.LeftThumbIntermediate:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return thumbIntermediate;
				case HumanBodyBones.RightThumbDistal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return thumbDistal;
				case HumanBodyBones.LeftThumbDistal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return thumbDistal;
				case HumanBodyBones.RightIndexProximal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return indexProximal;
				case HumanBodyBones.LeftIndexProximal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return indexProximal;
				case HumanBodyBones.RightIndexIntermediate:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return indexIntermediate;
				case HumanBodyBones.LeftIndexIntermediate:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return indexIntermediate;
				case HumanBodyBones.RightIndexDistal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return indexDistal;
				case HumanBodyBones.LeftIndexDistal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return indexDistal;
				case HumanBodyBones.RightMiddleProximal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return middleProximal;
				case HumanBodyBones.LeftMiddleProximal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return middleProximal;
				case HumanBodyBones.RightMiddleIntermediate:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return middleIntermediate;
				case HumanBodyBones.LeftMiddleIntermediate:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return middleIntermediate;
				case HumanBodyBones.RightMiddleDistal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return middleDistal;
				case HumanBodyBones.LeftMiddleDistal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return middleDistal;
				case HumanBodyBones.RightRingProximal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return ringProximal;
				case HumanBodyBones.LeftRingProximal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return ringProximal;
				case HumanBodyBones.RightRingIntermediate:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return ringIntermediate;
				case HumanBodyBones.LeftRingIntermediate:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return ringIntermediate;
				case HumanBodyBones.RightRingDistal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return ringDistal;
				case HumanBodyBones.LeftRingDistal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return ringDistal;
				case HumanBodyBones.RightLittleProximal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return littleProximal;
				case HumanBodyBones.LeftLittleProximal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return littleProximal;
				case HumanBodyBones.RightLittleIntermediate:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return littleIntermediate;
				case HumanBodyBones.LeftLittleIntermediate:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return littleIntermediate;
				case HumanBodyBones.RightLittleDistal:
					if (m_parent.m_side != Side.r)
					{
						throw new InvalidOperationException();
					}
					return littleDistal;
				case HumanBodyBones.LeftLittleDistal:
					if (m_parent.m_side != Side.l)
					{
						throw new InvalidOperationException();
					}
					return littleDistal;
				default:
					throw new ArgumentOutOfRangeException(bone.ToString());
				}
			}
		}

		[Serializable]
		public class Bones : HumanHandBonesConTips<Transform>
		{
		}

		public enum Side
		{
			error,
			l,
			r
		}

		public bool followScale = true;

		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private Rigidbody m_rigid;

		public GlobalUpdater.UpdateType? overrideUpdateEvent;

		public Bones bones = new Bones();

		public UnityHandHumanBones humanBones;

		public Medidas localMedidas = new Medidas();

		public Colliders colliders = new Colliders();

		[Tooltip("solo funciona si no se definen los huesos nub")]
		public float nubLargoMod = 0.9f;

		private List<BoneCollider> m_manoColliders = new List<BoneCollider>();

		[Tooltip("direction to next finger bone")]
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_localForward = Vector3.forward;

		public Func<Vector3> sizeModDelegate;

		private Animator m_Animator;

		private Transform m_boneTarget;

		private CustomMonobehaviourBase m_owner;

		private Transform m_root;

		public IHandBoneMap handBonesMap { get; set; }

		public Rigidbody rigid => m_rigid;

		public Vector3 localForward
		{
			get
			{
				return m_localForward;
			}
			set
			{
				m_localForward = value;
			}
		}

		public List<BoneCollider> manoBoneColliders => m_manoColliders;

		public Transform rootToColliders
		{
			get
			{
				if (m_root != null)
				{
					return m_root;
				}
				return m_owner.transform;
			}
		}

		public CreadorDeCollidersParaManos(Side side, IHandBoneMap handBonesMap, Vector3 localForward, Animator animator, CustomMonobehaviourBase owner, Transform boneTarget)
			: this(side, handBonesMap, animator, owner, boneTarget)
		{
			m_localForward = localForward;
		}

		public CreadorDeCollidersParaManos(Side side, Vector3 localForward, Animator animator, CustomMonobehaviourBase owner, Transform boneTarget)
			: this(side, animator, owner, boneTarget)
		{
			m_localForward = localForward;
		}

		public CreadorDeCollidersParaManos(Side side, IHandBoneMap handBonesMap, Animator animator, CustomMonobehaviourBase owner, Transform boneTarget)
			: this(side, animator, owner, boneTarget)
		{
			if (handBonesMap == null)
			{
				throw new ArgumentNullException("handBonesMap", "handBonesMap null reference.");
			}
			this.handBonesMap = handBonesMap;
		}

		public CreadorDeCollidersParaManos(Side side, Animator animator, CustomMonobehaviourBase owner, Transform boneTarget, Rigidbody Rigid = null)
		{
			m_side = side;
			if (boneTarget == null)
			{
				throw new ArgumentNullException("boneTarget", "boneTarget null reference.");
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			if (animator == null)
			{
				throw new ArgumentNullException("animator", "animator null reference.");
			}
			m_Animator = animator;
			m_boneTarget = boneTarget;
			m_owner = owner;
			m_rigid = Rigid;
		}

		public void GetColliders(List<Collider> result)
		{
			foreach (BoneCollider manoCollider in m_manoColliders)
			{
				result.Add(manoCollider.col);
			}
		}

		public void SetRoot(Transform trans)
		{
			m_root = trans;
		}

		public void Follow()
		{
			for (int i = 0; i < m_manoColliders.Count; i++)
			{
				m_manoColliders[i].FollowTarget(force: false);
			}
		}

		public void Crear()
		{
			Transform boneTransform = m_Animator.GetBoneTransform(HumanBodyBones.Hips);
			bones.hand = m_boneTarget;
			switch (m_side)
			{
			case Side.error:
				throw new InvalidOperationException();
			case Side.l:
				bones.thumbProximal = m_Animator.GetBoneTransform(HumanBodyBones.LeftThumbProximal);
				bones.thumbIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.LeftThumbIntermediate);
				bones.thumbDistal = m_Animator.GetBoneTransform(HumanBodyBones.LeftThumbDistal);
				bones.indexProximal = m_Animator.GetBoneTransform(HumanBodyBones.LeftIndexProximal);
				bones.indexIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.LeftIndexIntermediate);
				bones.indexDistal = m_Animator.GetBoneTransform(HumanBodyBones.LeftIndexDistal);
				bones.middleProximal = m_Animator.GetBoneTransform(HumanBodyBones.LeftMiddleProximal);
				bones.middleIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.LeftMiddleIntermediate);
				bones.middleDistal = m_Animator.GetBoneTransform(HumanBodyBones.LeftMiddleDistal);
				bones.ringProximal = m_Animator.GetBoneTransform(HumanBodyBones.LeftRingProximal);
				bones.ringIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.LeftRingIntermediate);
				bones.ringDistal = m_Animator.GetBoneTransform(HumanBodyBones.LeftRingDistal);
				bones.littleProximal = m_Animator.GetBoneTransform(HumanBodyBones.LeftLittleProximal);
				bones.littleIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.LeftLittleIntermediate);
				bones.littleDistal = m_Animator.GetBoneTransform(HumanBodyBones.LeftLittleDistal);
				humanBones = UnityHandHumanBones.l;
				if (handBonesMap != null)
				{
					if (!string.IsNullOrEmpty(handBonesMap.LeftThumbNub))
					{
						bones.thumbNub = boneTransform.FindDeepChild(handBonesMap.LeftThumbNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.LeftIndexNub))
					{
						bones.indexNub = boneTransform.FindDeepChild(handBonesMap.LeftIndexNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.LeftMiddleNub))
					{
						bones.middleNub = boneTransform.FindDeepChild(handBonesMap.LeftMiddleNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.LeftRingNub))
					{
						bones.ringNub = boneTransform.FindDeepChild(handBonesMap.LeftRingNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.LeftLittleNub))
					{
						bones.littleNub = boneTransform.FindDeepChild(handBonesMap.LeftLittleNub);
					}
				}
				break;
			case Side.r:
				bones.thumbProximal = m_Animator.GetBoneTransform(HumanBodyBones.RightThumbProximal);
				bones.thumbIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.RightThumbIntermediate);
				bones.thumbDistal = m_Animator.GetBoneTransform(HumanBodyBones.RightThumbDistal);
				bones.indexProximal = m_Animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
				bones.indexIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.RightIndexIntermediate);
				bones.indexDistal = m_Animator.GetBoneTransform(HumanBodyBones.RightIndexDistal);
				bones.middleProximal = m_Animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
				bones.middleIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.RightMiddleIntermediate);
				bones.middleDistal = m_Animator.GetBoneTransform(HumanBodyBones.RightMiddleDistal);
				bones.ringProximal = m_Animator.GetBoneTransform(HumanBodyBones.RightRingProximal);
				bones.ringIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.RightRingIntermediate);
				bones.ringDistal = m_Animator.GetBoneTransform(HumanBodyBones.RightRingDistal);
				bones.littleProximal = m_Animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
				bones.littleIntermediate = m_Animator.GetBoneTransform(HumanBodyBones.RightLittleIntermediate);
				bones.littleDistal = m_Animator.GetBoneTransform(HumanBodyBones.RightLittleDistal);
				humanBones = UnityHandHumanBones.r;
				if (handBonesMap != null)
				{
					if (!string.IsNullOrEmpty(handBonesMap.RightThumbNub))
					{
						bones.thumbNub = boneTransform.FindDeepChild(handBonesMap.RightThumbNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.RightIndexNub))
					{
						bones.indexNub = boneTransform.FindDeepChild(handBonesMap.RightIndexNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.RightMiddleNub))
					{
						bones.middleNub = boneTransform.FindDeepChild(handBonesMap.RightMiddleNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.RightRingNub))
					{
						bones.ringNub = boneTransform.FindDeepChild(handBonesMap.RightRingNub);
					}
					if (!string.IsNullOrEmpty(handBonesMap.RightLittleNub))
					{
						bones.littleNub = boneTransform.FindDeepChild(handBonesMap.RightLittleNub);
					}
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			CrearCollidersDeMano();
			if (overrideUpdateEvent.HasValue)
			{
				foreach (BoneCollider manoCollider in m_manoColliders)
				{
					manoCollider.updateEvent = overrideUpdateEvent.Value;
					manoCollider.ActualizarEvento();
				}
			}
			foreach (BoneCollider manoCollider2 in m_manoColliders)
			{
				manoCollider2.followScale = followScale;
			}
		}

		protected virtual void CrearCollidersDeMano()
		{
			localMedidas.MultiplicarDedosPor(1.25f);
			colliders.thumbProximal = CrearColliderDedo(humanBones.thumbProximal, bones.thumbProximal, bones.thumbIntermediate, localMedidas.thumbProximal, isNub: false);
			colliders.thumbIntermediate = CrearColliderDedo(humanBones.thumbIntermediate, bones.thumbIntermediate, bones.thumbDistal, localMedidas.thumbIntermediate, isNub: false);
			if ((bool)bones.thumbNub)
			{
				colliders.thumbDistal = CrearColliderDedo(humanBones.thumbDistal, bones.thumbDistal, bones.thumbNub, localMedidas.thumbDistal, isNub: true);
			}
			else
			{
				colliders.thumbDistal = CrearColliderDedo(humanBones.thumbDistal, bones.thumbDistal, bones.thumbIntermediate, localMedidas.thumbDistal, nubLargoMod);
			}
			colliders.indexProximal = CrearColliderDedo(humanBones.indexProximal, bones.indexProximal, bones.indexIntermediate, localMedidas.indexProximal, isNub: false);
			colliders.indexIntermediate = CrearColliderDedo(humanBones.indexIntermediate, bones.indexIntermediate, bones.indexDistal, localMedidas.indexIntermediate, isNub: false);
			if ((bool)bones.indexNub)
			{
				colliders.indexDistal = CrearColliderDedo(humanBones.indexDistal, bones.indexDistal, bones.indexNub, localMedidas.indexDistal, isNub: true);
			}
			else
			{
				colliders.indexDistal = CrearColliderDedo(humanBones.indexDistal, bones.indexDistal, bones.indexIntermediate, localMedidas.indexDistal, nubLargoMod);
			}
			colliders.middleProximal = CrearColliderDedo(humanBones.middleProximal, bones.middleProximal, bones.middleIntermediate, localMedidas.middleProximal, isNub: false);
			colliders.middleIntermediate = CrearColliderDedo(humanBones.middleIntermediate, bones.middleIntermediate, bones.middleDistal, localMedidas.middleIntermediate, isNub: false);
			if ((bool)bones.middleNub)
			{
				colliders.middleDistal = CrearColliderDedo(humanBones.middleDistal, bones.middleDistal, bones.middleNub, localMedidas.middleDistal, isNub: true);
			}
			else
			{
				colliders.middleDistal = CrearColliderDedo(humanBones.middleDistal, bones.middleDistal, bones.middleIntermediate, localMedidas.middleDistal, nubLargoMod);
			}
			colliders.ringProximal = CrearColliderDedo(humanBones.ringProximal, bones.ringProximal, bones.ringIntermediate, localMedidas.ringProximal, isNub: false);
			colliders.ringIntermediate = CrearColliderDedo(humanBones.ringIntermediate, bones.ringIntermediate, bones.ringDistal, localMedidas.ringIntermediate, isNub: false);
			if ((bool)bones.ringNub)
			{
				colliders.ringDistal = CrearColliderDedo(humanBones.ringDistal, bones.ringDistal, bones.ringNub, localMedidas.ringDistal, isNub: true);
			}
			else
			{
				colliders.ringDistal = CrearColliderDedo(humanBones.ringDistal, bones.ringDistal, bones.ringIntermediate, localMedidas.ringDistal, nubLargoMod);
			}
			colliders.littleProximal = CrearColliderDedo(humanBones.littleProximal, bones.littleProximal, bones.littleIntermediate, localMedidas.littleProximal, isNub: false);
			colliders.littleIntermediate = CrearColliderDedo(humanBones.littleIntermediate, bones.littleIntermediate, bones.littleDistal, localMedidas.littleIntermediate, isNub: false);
			if ((bool)bones.littleNub)
			{
				colliders.littleDistal = CrearColliderDedo(humanBones.littleDistal, bones.littleDistal, bones.littleNub, localMedidas.littleDistal, isNub: true);
			}
			else
			{
				colliders.littleDistal = CrearColliderDedo(humanBones.littleDistal, bones.littleDistal, bones.littleIntermediate, localMedidas.littleDistal, nubLargoMod);
			}
			colliders.handCenter = CrearCentroMano(bones.hand, localMedidas.handAncho, bones.indexProximal, bones.littleProximal);
			colliders.handCenter2 = CrearCentroMano2(bones.hand, bones.indexProximal, localMedidas.handAncho2, localMedidas.handAncho2Offset);
			colliders.handTothumb = CrearColliderManoToDedo(bones.hand, bones.thumbProximal, localMedidas.thumbProximal);
			colliders.handToindex = CrearColliderManoToDedo(bones.hand, bones.indexProximal, localMedidas.indexProximal);
			colliders.handTomiddle = CrearColliderManoToDedo(bones.hand, bones.middleProximal, localMedidas.middleProximal);
			colliders.handToring = CrearColliderManoToDedo(bones.hand, bones.ringProximal, localMedidas.ringProximal);
			colliders.handTolittle = CrearColliderManoToDedo(bones.hand, bones.littleProximal, localMedidas.littleProximal);
			colliders.Init(this);
		}

		protected virtual HandCenterCollider CrearCentroMano(Transform targetBone, float altura, Transform middleProximalBone, Transform littleProximal)
		{
			HandCenterCollider handCenterCollider = HandCenterCollider.Crear<HandCenterCollider>(m_owner, targetBone, altura, m_localForward, rootToColliders, middleProximalBone, littleProximal);
			m_manoColliders.Add(handCenterCollider);
			handCenterCollider.sizeModDelegate = sizeModDelegate;
			return handCenterCollider;
		}

		protected virtual SphereParteCollider CrearCentroMano2(Transform targetBone, Transform middleProximalBone, float radius, float toTargetOffset)
		{
			SphereParteCollider sphereParteCollider = SphereParteCollider.Crear<SphereParteCollider>(m_owner, rootToColliders, targetBone, middleProximalBone, radius, toTargetOffset);
			m_manoColliders.Add(sphereParteCollider);
			sphereParteCollider.sizeModDelegate = sizeModDelegate;
			return sphereParteCollider;
		}

		protected virtual AnimatorDedoParteCollider CrearColliderDedo(HumanBodyBones humanbone, Transform start, Transform last, float ancho, float largoMod = 1f)
		{
			float num = Vector3.Distance(start.position, last.position);
			AnimatorDedoParteCollider animatorDedoParteCollider = AnimatorDedoParteCollider.Crear(humanbone, m_owner, start, num / 1.618f * largoMod * 1.666f, ancho, rootToColliders, m_localForward);
			m_manoColliders.Add(animatorDedoParteCollider);
			animatorDedoParteCollider.sizeModDelegate = sizeModDelegate;
			return animatorDedoParteCollider;
		}

		protected virtual AnimatorDedoParteCollider CrearColliderDedo(HumanBodyBones humanbone, Transform start, Transform end, float ancho, bool isNub)
		{
			AnimatorDedoParteCollider animatorDedoParteCollider = AnimatorDedoParteCollider.Crear(humanbone, m_owner, start, end, ancho, rootToColliders, m_localForward, isNub);
			m_manoColliders.Add(animatorDedoParteCollider);
			animatorDedoParteCollider.sizeModDelegate = sizeModDelegate;
			return animatorDedoParteCollider;
		}

		protected virtual CapsuleParteCollider CrearColliderManoToDedo(Transform hand, Transform baseDedo, float ancho, bool debugDraw = false)
		{
			CapsuleParteCollider capsuleParteCollider = CapsuleParteCollider.CrearConColliderHijo<CapsuleParteCollider>(m_owner, hand, baseDedo, ancho, rootToColliders);
			m_manoColliders.Add(capsuleParteCollider);
			capsuleParteCollider.sizeModDelegate = sizeModDelegate;
			return capsuleParteCollider;
		}
	}
}
