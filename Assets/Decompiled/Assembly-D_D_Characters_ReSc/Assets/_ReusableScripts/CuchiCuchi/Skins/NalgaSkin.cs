using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Nalgas;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.SoftBody;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public sealed class NalgaSkin : JointedSkin<NalgaJoint>, IManualCollisionable
	{
		public bool activarCollisionesManuales = true;

		public bool debugCollisionesManuales;

		[SerializeField]
		private ManualCollision m_collisionesManuales;

		[SerializeField]
		private NalgaJoint m_NalgaJoint;

		[SerializeField]
		private BoneFollower m_TrasnFormFollower;

		private ArmatureSkins m_ArmatureSkins;

		private Side m_side;

		private Transform m_softBodyAnchor;

		private SoftBodyJiggleDriver m_softBodyDriver;

		public ManualCollision manualCollision => m_collisionesManuales;

		public sealed override int updateEvent5Index => 29;

		protected sealed override BodyPartEnum? requiereBodyPartEnumCalculoConvex
		{
			get
			{
				HitPartEnum hitPart;
				switch (m_side)
				{
				case Side.L:
					hitPart = HitPartEnum.nalga_L;
					break;
				case Side.R:
					hitPart = HitPartEnum.nalga_R;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				return Singleton<FemaleHeroBodyPartHitCalculador>.instance.DefaultResult(hitPart);
			}
		}

		public sealed override Side side => m_side;

		public sealed override NalgaJoint joint => m_NalgaJoint;

		public void Init(Side side, Transform SkinsJointsParent, Skin VisualSkin, NalgaJoint.Configuracion config)
		{
			m_side = side;
			HitPartEnum hitPartEnum;
			Side side2;
			switch (side)
			{
			case Side.L:
				hitPartEnum = HitPartEnum.nalga_L;
				side2 = Side.L;
				break;
			case Side.R:
				hitPartEnum = HitPartEnum.nalga_R;
				side2 = Side.R;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			base.autoFollowTarget = false;
			NalgasBonesMap nalgasBonesMap = Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap;
			Transform transform = base.owner.animator.transform.FindDeepChild(nalgasBonesMap.centerOfMass.Get_FullName(side2));
			Transform physicsBone = base.owner.animator.transform.FindDeepChild(nalgasBonesMap.physicsTrack.Get_FullName(side2));
			m_softBodyAnchor = physicsBone;
			Transform scaler = base.owner.animator.transform.FindDeepChild(nalgasBonesMap.scaler.Get_FullName(side2));
			Transform damper = base.owner.animator.transform.FindDeepChild(nalgasBonesMap.damperTrack.Get_FullName(side2));
			m_TrasnFormFollower = transform.GetComponentNotNull<BoneFollower>();
			m_TrasnFormFollower.Init(copyScale: false, m_TrasnFormFollower.transform, rigid.transform, GlobalUpdater.UpdateType.yieldFixedUpdate2);
			Transform transform2 = SkinsJointsParent.CreateChild("NalgaJoint_" + side2);
			m_NalgaJoint = transform2.gameObject.AddComponent<NalgaJoint>();
			m_NalgaJoint.stared += M_NalgaJoint_stared;
			m_NalgaJoint.Init(this, config, physicsBone, rigid, scaler, damper, transform);
			Init(hitPartEnum, transform, VisualSkin, side, BakerType.AltaPresicion);
		}

		protected override PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.cola);
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("cha", "cha null reference.");
			}
			m_ArmatureSkins = componentInParent.GetComponentInChildren<ArmatureSkins>();
			if (m_ArmatureSkins == null)
			{
				throw new ArgumentNullException("m_ArmatureSkins", "m_ArmatureSkins null reference.");
			}
			m_ArmatureSkins.skinAdded += M_ArmatureSkins_skinAdded;
			m_ArmatureSkins.skinRemoved += M_ArmatureSkins_skinRemoved;
			m_ArmatureSkins.skinHidden += M_ArmatureSkins_skinHidden;
			m_ArmatureSkins.skinShowed += M_ArmatureSkins_skinShowed;
			m_collisionesManuales = new ManualCollision(rigid, new ManualCollision.Configuracion
			{
				maxAcceleration = 65f,
				penetrationToMaxAcceleration = 0.15f,
				velocityMultiplicador = 0.75f,
				modAccPower = 0.5f,
				modVelPower = 1f
			}, () => joint.scalerBone.lossyScale.Escala());
		}

		private void M_NalgaJoint_stared(object obj)
		{
			StartMods();
			TrySetupSoftBody();
		}

		private void TrySetupSoftBody()
		{
			if (!SoftBodyJiggleManager.ClaudeSoftBodyEnabled || m_softBodyDriver != null || m_softBodyAnchor == null || rigid == null)
			{
				return;
			}
			rigid.isKinematic = true;
			rigid.useGravity = false;
			m_softBodyDriver = SoftBodyJiggleManager.Register(rigid.transform, m_softBodyAnchor, SoftBodyJiggleManager.DefaultSmoothTime);
		}

		private void StartMods()
		{
			foreach (Skin addedSkin in m_ArmatureSkins.addedSkins)
			{
				if (!addedSkin.hidden)
				{
					M_ArmatureSkins_skinAdded(m_ArmatureSkins, addedSkin);
				}
			}
		}

		private void M_ArmatureSkins_skinShowed(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				Suavizar(piezaDeRopaBase.dataDeRopa.nalgasConfig.modificadorDeFirmeza, 1f, silence: true, arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinHidden(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				DejarDeSuavizar(arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				Suavizar(piezaDeRopaBase.dataDeRopa.nalgasConfig.modificadorDeFirmeza, piezaDeRopaBase.dataDeRopa.nalgasConfig.modificadorDeFirmeza, silence: true, arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				DejarDeSuavizar(arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		public void FixTetasSuavizacionYEstiramiento()
		{
			if (!(base.owner as FemaleSkins == null))
			{
				m_NalgaJoint.suavizaciones.FixSuavizacion();
				m_NalgaJoint.estiraciones.FixEstiracion();
			}
		}

		protected sealed override void OnEnter(Colision collision)
		{
			base.OnEnter(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		protected sealed override void OnStay(Colision collision)
		{
			base.OnStay(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		public sealed override void OnUpdateEvent5()
		{
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.debugDraw = debugCollisionesManuales;
				m_collisionesManuales.AfterCollisions();
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_TrasnFormFollower.enabled = true;
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!quitting)
			{
				m_TrasnFormFollower.enabled = false;
			}
		}
	}
}
