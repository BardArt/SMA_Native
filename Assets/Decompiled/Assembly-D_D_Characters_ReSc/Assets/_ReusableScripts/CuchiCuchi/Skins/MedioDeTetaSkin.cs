using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Tetas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public sealed class MedioDeTetaSkin : JointedSkin<MedioDeTetaJoint>, IManualCollisionable
	{
		[SerializeField]
		private MedioDeTetaJoint m_Joint;

		[SerializeField]
		private IKBoneCopiador m_TrasnFormFollower;

		private Side m_side;

		public bool activarCollisionesManuales = true;

		[SerializeField]
		private ManualCollision m_collisionesManuales;

		public sealed override int updateEvent5Index => 29;

		public ManualCollision manualCollision => m_collisionesManuales;

		protected sealed override BodyPartEnum? requiereBodyPartEnumCalculoConvex
		{
			get
			{
				HitPartEnum hitPart;
				switch (m_side)
				{
				case Side.L:
					hitPart = HitPartEnum.seno001_L;
					break;
				case Side.R:
					hitPart = HitPartEnum.seno001_R;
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

		public IKBoneCopiador boneFollower => m_TrasnFormFollower;

		public override Side side => m_side;

		public override MedioDeTetaJoint joint => m_Joint;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_TrasnFormFollower.enabled = true;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!quitting)
			{
				m_TrasnFormFollower.enabled = false;
			}
		}

		protected override PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.senos);
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (GetComponentInParent<Character>() == null)
			{
				throw new ArgumentNullException("cha", "cha null reference.");
			}
			m_collisionesManuales = new ManualCollision(rigid, new ManualCollision.Configuracion
			{
				maxAcceleration = 50f,
				penetrationToMaxAcceleration = 0.035f,
				velocityMultiplicador = 0.1f,
				modAccPower = 0.555f,
				modVelPower = 1f,
				smoothAcc = ManualCollision.SmoothTipo.positivo,
				smoothContactDirectionSpeed = 50f,
				smoothAccSpeed = 20f
			}, () => joint.scalerBone.lossyScale.Escala());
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
				m_collisionesManuales.AfterCollisions();
			}
		}

		public void Init(Side side, Transform SkinsJointsParent, Skin VisualSkin, BaseDeTetaSkin baseSkin, MedioDeTetaJoint.Configuracion config)
		{
			m_side = side;
			HitPartEnum hitPartEnum;
			Side side2;
			switch (side)
			{
			case Side.L:
				hitPartEnum = HitPartEnum.seno001_L;
				side2 = Side.L;
				break;
			case Side.R:
				hitPartEnum = HitPartEnum.seno001_R;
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
			TetasBonesMap tetasBonesMap = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap;
			Transform transform = base.owner.animator.transform.FindDeepChild(tetasBonesMap.medioDeTeta.physcis.Get_FullName(side2));
			m_TrasnFormFollower = transform.GetComponentNotNull<IKBoneCopiador>();
			m_TrasnFormFollower.Init(GlobalUpdater.UpdateType.yieldFixedUpdate2, rigid.transform, followScale: false);
			Transform transform2 = SkinsJointsParent.CreateChild("TetaMedioJoint_" + side2);
			m_Joint = transform2.gameObject.AddComponent<MedioDeTetaJoint>();
			m_Joint.Init(this, config, rigid.transform, baseSkin.rigid, transform, baseSkin);
			Init(hitPartEnum, transform, VisualSkin, side, BakerType.AltaPresicion);
		}
	}
}
