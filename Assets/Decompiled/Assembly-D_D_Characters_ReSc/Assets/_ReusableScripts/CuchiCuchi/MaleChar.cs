using System;
using System.Linq;
using Assets.SystemasConstraints._Abstract;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class MaleChar : AnimatorCharacter, IMaleCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		[SerializeField]
		private Vector3 m_boneForward;

		[SerializeField]
		private Vector3 m_boneUp;

		[SerializeField]
		private Vector3 m_localEarFormHeadR;

		[SerializeField]
		private Vector3 m_localEarFormHeadL;

		public const float maleMeshAltura = 1.83f;

		private ForcedUpdateId m_lastScaleUpdate;

		private float m_escala;

		[SerializeField]
		private ConstrainedSkeleton m_ConstrainedSkeleton;

		private SemenParaPene m_SemenParaPene;

		private Penis m_pene;

		private Finger m_dedo;

		private Transform m_rootBoneTransform;

		private RootMotionTransform m_RootMotionTransform;

		private MaleSkins m_ArmatureSkins;

		private RootBone m_RootBone;

		public override bool isAlive => true;

		public sealed override Vector3 localEarFormHeadR => m_localEarFormHeadR;

		public sealed override Vector3 localEarFormHeadL => m_localEarFormHeadL;

		public sealed override Vector3 boneForward => m_boneForward;

		public sealed override Vector3 boneUp => m_boneUp;

		public override float defaultEstatura => 1.83f;

		public override float altura => 1.83f * escala;

		public override float escala
		{
			get
			{
				if (!m_lastScaleUpdate.IsCurrent())
				{
					m_escala = Mathf.Clamp(base.bones.hips.transform.lossyScale.y, Mathf.Epsilon, 1000f);
					m_lastScaleUpdate = ForcedUpdateId.current;
				}
				return m_escala;
			}
		}

		public override Transform rootBoneTransform => m_rootBoneTransform;

		public Penis pene => m_pene;

		public Finger dedo => m_dedo;

		public SemenParaPene semenParaPene => m_SemenParaPene;

		public IPene peneDeCharacter => m_pene;

		public IPene dedoPeneDeCharacter => m_dedo;

		public override Sexo sexo => Sexo.masculino;

		public override Transform animatorRootMotionTransform
		{
			get
			{
				if (!base.isAwaken && m_RootMotionTransform == null)
				{
					m_RootMotionTransform = GetComponentInChildren<RootMotionTransform>();
					if (m_RootMotionTransform == null)
					{
						throw new ArgumentNullException("m_RootMotionTransform", "m_RootMotionTransform null reference.");
					}
				}
				return m_RootMotionTransform.transform;
			}
		}

		public override Vector3 posicion => animatorRootMotionTransform.position;

		public override Quaternion rotacion => animatorRootMotionTransform.rotation;

		public override Animator bodyAnimator => base.animator;

		public override Animator headAnimator => base.animator;

		public override Vector3 worldViewDirection
		{
			get
			{
				if (base.cameraAtada != null)
				{
					return base.cameraAtada.transform.forward;
				}
				return (base.bones.eyeL.currentForward + base.bones.eyeR.currentForward) / 2f;
			}
		}

		public RootBone rootBone => m_RootBone;

		public override IMapaDeHuesosDeCharacter mapaDeHuesos => MapaSingleton<MapaSingletonDeMaleBones>.instance;

		protected override GlobalUpdater.UpdateType postProcesadoDeAnimacionresEvento
		{
			get
			{
				switch (GlobalUpdater.instancia.tipoDeFixedUpdate)
				{
				case GlobalUpdater.TipoDeFixedUpdate.normal:
				case GlobalUpdater.TipoDeFixedUpdate.alFinal:
					return GlobalUpdater.UpdateType.afterAnimationConstraints;
				case GlobalUpdater.TipoDeFixedUpdate.despuesDeIKs:
					return GlobalUpdater.UpdateType.afterPhyscisConstraints;
				default:
					throw new ArgumentOutOfRangeException(GlobalUpdater.instancia.tipoDeFixedUpdate.ToString());
				}
			}
		}

		public sealed override ICharacter master => null;

		public override float defaultHandWidth
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override float defaultHandHeight
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override void AwakeUnityEvent()
		{
			m_rootBoneTransform = bodyAnimator.GetBoneTransform(HumanBodyBones.Hips).parent;
			m_RootMotionTransform = GetComponentInChildren<RootMotionTransform>();
			if (m_RootMotionTransform == null)
			{
				throw new ArgumentNullException("m_RootMotionTransform", "m_RootMotionTransform null reference.");
			}
			base.AwakeUnityEvent();
			m_ArmatureSkins = GetComponent<MaleSkins>();
			m_ArmatureSkins.SetManualStart();
			if (!m_ArmatureSkins.isAwaken)
			{
				m_ArmatureSkins.ManualAwake();
			}
			if (m_ConstrainedSkeleton == null)
			{
				m_ConstrainedSkeleton = m_rootBoneTransform.GetComponentNotNull<ConstrainedSkeleton>();
			}
			if (m_ConstrainedSkeleton == null)
			{
				throw new ArgumentNullException("m_ConstrainedSkeleton", "m_ConstrainedSkeleton null reference.");
			}
			if (!m_ConstrainedSkeleton.initiated)
			{
				m_ConstrainedSkeleton.Init(from s in m_ArmatureSkins.mainSkins
					select s.skinnedMeshRenderer into r
					where r != null
					select r);
			}
			if (m_RootBone == null)
			{
				m_RootBone = rootBoneTransform.GetComponentNotNull<RootBone>();
			}
			m_RootBone.isVisibleHandler = () => m_ArmatureSkins.areMainSkinsVisible;
			m_RootBone.Init(m_ConstrainedSkeleton, m_Animator, m_boneForward, m_boneUp);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_pene = GetComponentInChildren<Penis>();
			m_dedo = GetComponentInChildren<Finger>();
			m_SemenParaPene = GetComponentInChildren<SemenParaPene>();
			m_ArmatureSkins.ManualStart();
		}

		protected override void OnAnimatorMove()
		{
			base.OnAnimatorMove();
			m_AnimatorCallbacks.applyRootMotion = false;
		}

		public override bool ObjetoEsMiPierna(Collider col)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (m_ArmatureSkins.hitSkins.partes.piernas.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.piernas.r.skinCollidersSet.Contains(col))
				{
					return true;
				}
				if (m_ArmatureSkins.hitSkins.partes.canillas.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.canillas.r.skinCollidersSet.Contains(col))
				{
					return true;
				}
				if (m_ArmatureSkins.hitSkins.partes.pies.l.skinCollidersSet.Contains(col) || m_ArmatureSkins.hitSkins.partes.pies.r.skinCollidersSet.Contains(col))
				{
					return true;
				}
			}
			return base.ObjetoEsMiPierna(col);
		}

		public override bool ObjetoEsMiPierna(Rigidbody obj)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (m_ArmatureSkins.hitSkins.partes.piernas.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.piernas.r.rigid == obj)
				{
					return true;
				}
				if (m_ArmatureSkins.hitSkins.partes.canillas.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.canillas.r.rigid == obj)
				{
					return true;
				}
				if (m_ArmatureSkins.hitSkins.partes.pies.l.rigid == obj || m_ArmatureSkins.hitSkins.partes.pies.r.rigid == obj)
				{
					return true;
				}
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public override bool ObjetoEsMiPierna(Transform obj)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.piernas.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.piernas.r.rigid.transform))
				{
					return true;
				}
				if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.canillas.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.canillas.r.rigid.transform))
				{
					return true;
				}
				if (obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.pies.l.rigid.transform) || obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.pies.r.rigid.transform))
				{
					return true;
				}
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public override bool ObjetoEsMiTorzo(Collider col)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled() && m_ArmatureSkins.hitSkins.partes.torzo.skinCollidersSet.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(col);
		}

		public override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled() && m_ArmatureSkins.hitSkins.partes.torzo.rigid == obj)
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public override bool ObjetoEsMiTorzo(Transform obj)
		{
			if (m_ArmatureSkins.hitSkins.AreEnabled() && obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.torzo.rigid.transform))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public override bool ObjetoEsMiMano(Collider col)
		{
			if (base.ObjetoEsMiMano(col))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (!m_ArmatureSkins.hitSkins.partes.manos.l.skinCollidersSet.Contains(col))
				{
					return m_ArmatureSkins.hitSkins.partes.manos.r.skinCollidersSet.Contains(col);
				}
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiMano(Rigidbody rigid)
		{
			if (base.ObjetoEsMiMano(rigid))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (!(m_ArmatureSkins.hitSkins.partes.manos.l.rigid == rigid))
				{
					return m_ArmatureSkins.hitSkins.partes.manos.r.rigid == rigid;
				}
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiMano(Transform obj)
		{
			if (base.ObjetoEsMiMano(obj))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (!obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.manos.l.rigid.transform))
				{
					return obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.manos.r.rigid.transform);
				}
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			if (base.ObjetoEsMiAnteBrazo(obj))
			{
				return true;
			}
			if (m_ArmatureSkins.hitSkins.AreEnabled())
			{
				if (!obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.anteBrazos.l.rigid.transform))
				{
					return obj.IsChildOf(m_ArmatureSkins.hitSkins.partes.anteBrazos.r.rigid.transform);
				}
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiPene(Transform obj)
		{
			if (m_pene == null)
			{
				return false;
			}
			Transform puntoBaseTransform = m_pene.penisLinearChain.puntoBaseTransform;
			Transform parent = m_pene.penisLinearChain.transform;
			if (!obj.IsChildOf(parent))
			{
				return obj.IsChildOf(puntoBaseTransform);
			}
			return true;
		}

		public override bool ObjetoEsMiPene(Rigidbody obj)
		{
			return ObjetoEsMiPene(obj.transform);
		}

		public override bool ObjetoEsMiPene(Collider obj)
		{
			return ObjetoEsMiPene(obj.transform);
		}

		public sealed override bool ObjetoEsMiPene(Component obj)
		{
			if (m_pene == null)
			{
				return false;
			}
			if (obj == m_pene || obj == m_pene.penisLinearChain)
			{
				return true;
			}
			Penis penis = obj as Penis;
			if (penis != null && penis.GetRootOwner() == this)
			{
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiDedo(Transform obj)
		{
			if (m_dedo == null)
			{
				return false;
			}
			Transform puntoBaseTransform = m_dedo.penisLinearChain.puntoBaseTransform;
			Transform parent = m_dedo.penisLinearChain.transform;
			if (!obj.IsChildOf(parent))
			{
				return obj.IsChildOf(puntoBaseTransform);
			}
			return true;
		}

		public override bool ObjetoEsMiDedo(Rigidbody obj)
		{
			return ObjetoEsMiDedo(obj.transform);
		}

		public override bool ObjetoEsMiDedo(Collider obj)
		{
			return ObjetoEsMiDedo(obj.transform);
		}

		public sealed override bool ObjetoEsMiDedo(Component obj)
		{
			if (m_dedo == null)
			{
				return false;
			}
			if (obj == m_dedo || obj == m_dedo.penisLinearChain)
			{
				return true;
			}
			Finger finger = obj as Finger;
			if (finger != null && finger.GetRootOwner() == this)
			{
				return true;
			}
			return false;
		}

		public override void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
		}

		public override void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
		}

		public override Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum)
		{
			return null;
		}

		public override Rigidbody TryObtenerPartePhysica(Transform characterBone)
		{
			return null;
		}
	}
}
