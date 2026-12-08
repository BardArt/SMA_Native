using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Tetas;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Tetas;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.SoftBody;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public sealed class BaseDeTetaSkin : JointedSkin<BaseDeTetaJoint>, IManualCollisionable
	{
		[Serializable]
		public class DistanciaEntreTetasConfig
		{
			public float minDistanceModAtOneScale = 0.45f;

			public float minDistanceModAtHalfScale = 0.95f;

			public float minDistanceModAtDoubleScale = 0.725f;

			public float minDistanceModToPhyscis = 1f;

			public float yScaleAtMinDistance = 1.65f;

			public float distanciaCostillasMod = 0.25f;
		}

		public struct TransformPose
		{
			public Vector3 localPosition;

			public Quaternion localRotation;

			public void Save(Transform t)
			{
				localPosition = t.localPosition;
				localRotation = t.localRotation;
			}

			public void Load(Transform t)
			{
				t.SetLocalPositionAndRotation(localPosition, localRotation);
			}
		}

		[Obsolete]
		public enum BraState
		{
			none,
			normal,
			sport
		}

		[SerializeField]
		private BaseDeTetaJoint m_Joint;

		[SerializeField]
		private IKBoneCopiador m_TrasnFormFollower;

		[SerializeField]
		private BraState m_BraState;

		private Side m_side;

		private bool m_softBodyDone;

		public bool activarCollisionesManuales = true;

		[SerializeField]
		private ManualCollision m_collisionesManuales;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		private ArmatureSkins m_ArmatureSkins;

		private Rigidbody m_physicTrackBoneRigid;

		private Transform m_baseDePechoBone;

		private Transform m_Scaler;

		public DistanciaEntreTetasConfig distanciaEntreTetasConfig = new DistanciaEntreTetasConfig();

		private TransformPose m_basePose;

		private TransformPose m_MedioPose;

		private TransformPose m_puntaPose;

		private TransformPose m_basePhysicPose;

		private TransformPose m_MedioPhysicPose;

		private TransformPose m_puntaPhysicPose;

		private ModificableDeFloat m_distanciaEntreTetasModificable = new ModificableDeFloat(1f);

		[ReadOnlyUI]
		[SerializeField]
		private BaseDeTetaToBaseDeTetaJoint m_juntarJoint;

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
					hitPart = HitPartEnum.seno000_L;
					break;
				case Side.R:
					hitPart = HitPartEnum.seno000_R;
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

		public BraState braState
		{
			get
			{
				return m_BraState;
			}
			set
			{
				m_BraState = value;
				FixTetas();
			}
		}

		public override BaseDeTetaJoint joint => m_Joint;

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

		public void Init(Side side, Transform SkinsJointsParent, Skin VisualSkin, BaseDeTetaJoint.Configuracion config)
		{
			m_side = side;
			HitPartEnum hitPartEnum;
			Side side2;
			switch (m_side)
			{
			case Side.L:
				hitPartEnum = HitPartEnum.seno000_L;
				side2 = Side.L;
				break;
			case Side.R:
				hitPartEnum = HitPartEnum.seno000_R;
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
			Transform transform = base.owner.animator.transform.FindDeepChild(tetasBonesMap.baseDeTeta.physcis.Get_FullName(side2));
			Transform some = base.owner.animator.transform.FindDeepChild(tetasBonesMap.baseJointTrack.Get_FullName(side2));
			m_Scaler = base.owner.animator.transform.FindDeepChild(tetasBonesMap.generalScaler.Get_FullName(side2));
			m_baseDePechoBone = base.owner.animator.transform.FindDeepChild(tetasBonesMap.alrededorDeTetas.Get_FullName(side2));
			if (m_baseDePechoBone == null)
			{
				throw new ArgumentNullException("m_baseDePechoBone", "m_baseDePechoBone null reference.");
			}
			if (m_Scaler == null)
			{
				throw new ArgumentNullException("m_Scaler", "m_Scaler null reference.");
			}
			m_TrasnFormFollower = transform.GetComponentNotNull<IKBoneCopiador>();
			m_TrasnFormFollower.Init(GlobalUpdater.UpdateType.yieldFixedUpdate2, rigid.transform, followScale: false);
			Transform transform2 = SkinsJointsParent.CreateChild("TetaBaseJoint_" + side2);
			m_physicTrackBoneRigid = some.GetComponentNotNull<Rigidbody>();
			m_physicTrackBoneRigid.isKinematic = true;
			m_physicTrackBoneRigid.useGravity = false;
			m_Joint = transform2.gameObject.AddComponent<BaseDeTetaJoint>();
			m_Joint.beforeFixActionGeneric = beforeFixActionGeneric_SetBraState;
			m_Joint.stared += M_Joint_stared;
			m_Joint.Init(this, config, rigid.transform, m_physicTrackBoneRigid, transform);
			LoadBroadcasters(m_Scaler);
			Init(hitPartEnum, transform, VisualSkin, side, BakerType.AltaPresicion);
		}

		protected override PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.senos);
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
				penetrationToMaxAcceleration = 0.055f,
				velocityMultiplicador = 0.1f,
				modAccPower = 0.555f,
				modVelPower = 1f,
				smoothAcc = ManualCollision.SmoothTipo.positivo,
				smoothContactDirectionSpeed = 50f,
				smoothAccSpeed = 20f
			}, () => joint.scalerBone.lossyScale.Escala());
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_ArmatureSkins != null)
			{
				m_ArmatureSkins.skinAdded -= M_ArmatureSkins_skinAdded;
				m_ArmatureSkins.skinRemoved -= M_ArmatureSkins_skinRemoved;
				m_ArmatureSkins.skinHidden -= M_ArmatureSkins_skinHidden;
				m_ArmatureSkins.skinShowed -= M_ArmatureSkins_skinShowed;
			}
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

		private void M_ArmatureSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				RemoveBraState(arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinHidden(ArmatureSkins arg1, Skin arg2)
		{
			if (!(arg2 as PiezaDeRopaBase == null))
			{
				RemoveBraState(arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				ChangeBraState(piezaDeRopaBase.dataDeRopa.senosConfig.modificadorDeFirmeza, piezaDeRopaBase.dataDeRopa.senosConfig.modificadorDeLargoDePunta, piezaDeRopaBase.dataDeRopa.senosConfig.distanciar, arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void M_ArmatureSkins_skinShowed(ArmatureSkins arg1, Skin arg2)
		{
			PiezaDeRopaBase piezaDeRopaBase = arg2 as PiezaDeRopaBase;
			if (!(piezaDeRopaBase == null))
			{
				ChangeBraState(piezaDeRopaBase.dataDeRopa.senosConfig.modificadorDeFirmeza, piezaDeRopaBase.dataDeRopa.senosConfig.modificadorDeLargoDePunta, piezaDeRopaBase.dataDeRopa.senosConfig.distanciar, arg2);
				FixTetasSuavizacionYEstiramiento();
			}
		}

		private void ChangeBraState(float suavizar, float estirar, float distanciarW, UnityEngine.Object skin)
		{
			FemaleSkins obj = (FemaleSkins)base.owner;
			FemaleSkins.HitSkins.ParPezones senos = obj.hitSkins.partes.senos002;
			FemaleSkins.HitSkins.ParMedioTetas senos2 = obj.hitSkins.partes.senos001;
			FemaleSkins.HitSkins.ParBaseTetas senos3 = obj.hitSkins.partes.senos000;
			PezonHitSkin pezonHitSkin;
			MedioDeTetaSkin medioDeTetaSkin;
			BaseDeTetaSkin baseDeTetaSkin;
			MedioDeTetaSkin otherSideMedio;
			switch (m_side)
			{
			case Side.L:
				pezonHitSkin = senos.l;
				medioDeTetaSkin = senos2.l;
				baseDeTetaSkin = null;
				otherSideMedio = null;
				break;
			case Side.R:
				pezonHitSkin = senos.r;
				medioDeTetaSkin = senos2.r;
				baseDeTetaSkin = senos3.l;
				otherSideMedio = senos2.l;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			Suavizar(suavizar, suavizar, silence: true, skin);
			medioDeTetaSkin.Suavizar(suavizar, suavizar, silence: true, skin);
			pezonHitSkin.Suavizar(suavizar, suavizar, silence: true, skin);
			pezonHitSkin.Distanciar(estirar, silence: true, skin);
			if (baseDeTetaSkin != null)
			{
				Juntar(distanciarW, skin);
				JuntarUpdate(medioDeTetaSkin, baseDeTetaSkin, otherSideMedio, out var _);
			}
		}

		private void RemoveBraState(UnityEngine.Object skin)
		{
			FemaleSkins obj = (FemaleSkins)base.owner;
			FemaleSkins.HitSkins.ParPezones senos = obj.hitSkins.partes.senos002;
			FemaleSkins.HitSkins.ParMedioTetas senos2 = obj.hitSkins.partes.senos001;
			FemaleSkins.HitSkins.ParBaseTetas senos3 = obj.hitSkins.partes.senos000;
			PezonHitSkin pezonHitSkin;
			MedioDeTetaSkin medioDeTetaSkin;
			BaseDeTetaSkin baseDeTetaSkin;
			MedioDeTetaSkin medioDeTetaSkin2;
			switch (m_side)
			{
			case Side.L:
				pezonHitSkin = senos.l;
				medioDeTetaSkin = senos2.l;
				baseDeTetaSkin = null;
				medioDeTetaSkin2 = null;
				break;
			case Side.R:
				pezonHitSkin = senos.r;
				medioDeTetaSkin = senos2.r;
				baseDeTetaSkin = senos3.l;
				medioDeTetaSkin2 = senos2.l;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			DejarDeSuavizar(skin);
			medioDeTetaSkin.DejarDeSuavizar(skin);
			pezonHitSkin.DejarDeSuavizar(skin);
			pezonHitSkin.DejarDeDistanciar(skin);
			if (baseDeTetaSkin != null && medioDeTetaSkin2 != null)
			{
				DejarDeJuntar(skin);
				JuntarUpdate(medioDeTetaSkin, baseDeTetaSkin, medioDeTetaSkin2, out var _);
			}
		}

		protected sealed override void OnEnter(Colision collision)
		{
			base.OnEnter(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.debugReport = customUpdatedConfig.profilePerformance;
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		protected sealed override void OnStay(Colision collision)
		{
			base.OnStay(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.debugReport = customUpdatedConfig.profilePerformance;
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		public sealed override void OnUpdateEvent5()
		{
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.debugReport = customUpdatedConfig.profilePerformance;
				m_collisionesManuales.AfterCollisions();
			}
		}

		private void LoadBroadcasters(Transform scaler)
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(scaler);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.update1;
			m_ScaleChangedBroadcaster.ScaleChanged += M_ScaleChangedBroadcaster_ScaleChanged;
		}

		private void M_Joint_stared(object obj)
		{
			FemaleSkins.HitSkins.ParPezones senos = ((FemaleSkins)base.owner).hitSkins.partes.senos002;
			PezonHitSkin pezonHitSkin;
			switch (m_side)
			{
			case Side.L:
				pezonHitSkin = senos.l;
				break;
			case Side.R:
				pezonHitSkin = senos.r;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (!pezonHitSkin.joint.isStared)
			{
				pezonHitSkin.joint.stared += PezonJointStared;
			}
			else
			{
				PezonJointStared(pezonHitSkin.joint);
			}
		}

		private void PezonJointStared(object obj)
		{
			StartMods();
			TrySetupBreastSoftBody();
		}

		private void TrySetupBreastSoftBody()
		{
			if (!SoftBodyJiggleManager.ClaudeSoftBodyEnabled || m_softBodyDone || m_physicTrackBoneRigid == null)
			{
				return;
			}
			MedioDeTetaSkin medioDeTetaSkin = ObtenerMedio();
			PezonHitSkin pezonHitSkin = ObtenerPunta();
			if (medioDeTetaSkin == null || pezonHitSkin == null)
			{
				return;
			}
			Rigidbody baseRigid = rigid;
			Rigidbody medioRigid = medioDeTetaSkin.rigid;
			Rigidbody puntaRigid = pezonHitSkin.rigid;
			if (baseRigid == null || medioRigid == null || puntaRigid == null)
			{
				return;
			}
			baseRigid.isKinematic = true;
			baseRigid.useGravity = false;
			medioRigid.isKinematic = true;
			medioRigid.useGravity = false;
			puntaRigid.isKinematic = true;
			puntaRigid.useGravity = false;
			float defaultSmoothTime = SoftBodyJiggleManager.DefaultSmoothTime;
			SoftBodyJiggleManager.Register(baseRigid.transform, m_physicTrackBoneRigid.transform, defaultSmoothTime);
			SoftBodyJiggleManager.Register(medioRigid.transform, baseRigid.transform, defaultSmoothTime);
			SoftBodyJiggleManager.Register(puntaRigid.transform, medioRigid.transform, defaultSmoothTime);
			m_softBodyDone = true;
		}

		public void ModCurrentBraState(float springMod, float damperMod, float pezonDistanceMod, UnityEngine.Object user = null)
		{
			if (joint.isStared)
			{
				UnityEngine.Object obj = this;
				if (user != null)
				{
					obj = user;
				}
				FemaleSkins obj2 = (FemaleSkins)base.owner;
				FemaleSkins.HitSkins.ParPezones senos = obj2.hitSkins.partes.senos002;
				FemaleSkins.HitSkins.ParMedioTetas senos2 = obj2.hitSkins.partes.senos001;
				PezonHitSkin pezonHitSkin;
				MedioDeTetaSkin medioDeTetaSkin;
				switch (m_side)
				{
				case Side.L:
					pezonHitSkin = senos.l;
					medioDeTetaSkin = senos2.l;
					break;
				case Side.R:
					pezonHitSkin = senos.r;
					medioDeTetaSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				if (springMod == 1f && damperMod == 1f && pezonDistanceMod == 1f)
				{
					DejarDeSuavizar(obj);
					medioDeTetaSkin.DejarDeSuavizar(obj);
					pezonHitSkin.DejarDeSuavizar(obj);
					pezonHitSkin.DejarDeDistanciar(obj);
				}
				else
				{
					Suavizar(springMod, damperMod, silence: true, obj);
					medioDeTetaSkin.Suavizar(springMod, damperMod, silence: true, obj);
					pezonHitSkin.Suavizar(springMod, damperMod, silence: true, obj);
					pezonHitSkin.Distanciar(pezonDistanceMod, silence: true, obj);
				}
			}
		}

		public void UpdateBraState()
		{
			ObtenerPunta().flagUpdatePezonCollider = true;
		}

		private void beforeFixActionGeneric_SetBraState(object jointBase)
		{
			UpdateBraState();
		}

		public MedioDeTetaSkin ObtenerMedio()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (femaleSkins == null)
			{
				return null;
			}
			FemaleSkins.HitSkins.ParMedioTetas senos = femaleSkins.hitSkins.partes.senos001;
			switch (m_side)
			{
			case Side.L:
				return senos.l;
			case Side.R:
				return senos.r;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public PezonHitSkin ObtenerPunta()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (femaleSkins == null)
			{
				return null;
			}
			FemaleSkins.HitSkins.ParPezones senos = femaleSkins.hitSkins.partes.senos002;
			switch (m_side)
			{
			case Side.L:
				return senos.l;
			case Side.R:
				return senos.r;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public void FixTetasSuavizacionYEstiramiento()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_Joint.suavizaciones.FixSuavizacion();
				m_Joint.estiraciones.FixEstiracion();
				medioDeTetaSkin.joint.suavizaciones.FixSuavizacion();
				medioDeTetaSkin.joint.estiraciones.FixEstiracion();
				pezonHitSkin.joint.suavizaciones.FixSuavizacion();
				pezonHitSkin.joint.estiraciones.FixEstiracion();
			}
		}

		public void FixTetas(bool fixJuntarJoint = true)
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_TrasnFormFollower.ResetBone();
				FollowTargetBone();
				joint.distancesAdmin.CalculeRelativePositions();
				joint.SelfFixAdmins();
				medioDeTetaSkin.boneFollower.ResetBone();
				medioDeTetaSkin.FollowTargetBone();
				medioDeTetaSkin.joint.distancesAdmin.CalculeRelativePositions();
				medioDeTetaSkin.joint.SelfFixAdmins();
				pezonHitSkin.boneFollower.ResetBone();
				pezonHitSkin.FollowTargetBone();
				pezonHitSkin.joint.distancesAdmin.CalculeRelativePositions();
				pezonHitSkin.joint.SelfFixAdmins();
				pezonHitSkin.flagUpdatePezonCollider = true;
				if (fixJuntarJoint && m_juntarJoint != null)
				{
					m_juntarJoint.SelfFixAdmins();
				}
			}
		}

		public void ResetPoseTetas()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin;
				PezonHitSkin pezonHitSkin;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_TrasnFormFollower.ResetBone();
				FollowTargetBone();
				medioDeTetaSkin.boneFollower.ResetBone();
				medioDeTetaSkin.FollowTargetBone();
				pezonHitSkin.boneFollower.ResetBone();
				pezonHitSkin.FollowTargetBone();
			}
		}

		public void SavePose()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_basePose.Save(base.boneTarget);
				m_MedioPose.Save(medioDeTetaSkin.boneTarget);
				m_puntaPose.Save(pezonHitSkin.boneTarget);
			}
		}

		public void LoadPose()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_basePose.Load(base.boneTarget);
				m_MedioPose.Load(medioDeTetaSkin.boneTarget);
				m_puntaPose.Load(pezonHitSkin.boneTarget);
			}
		}

		public void SavePhysicPose()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_basePhysicPose.Save(rigid.transform);
				m_MedioPhysicPose.Save(medioDeTetaSkin.rigid.transform);
				m_puntaPhysicPose.Save(pezonHitSkin.rigid.transform);
			}
		}

		public void LoadPhysicPose()
		{
			FemaleSkins femaleSkins = base.owner as FemaleSkins;
			if (!(femaleSkins == null))
			{
				FemaleSkins.HitSkins hitSkins = femaleSkins.hitSkins;
				FemaleSkins.HitSkins.ParMedioTetas senos = hitSkins.partes.senos001;
				FemaleSkins.HitSkins.ParPezones senos2 = hitSkins.partes.senos002;
				MedioDeTetaSkin medioDeTetaSkin = null;
				PezonHitSkin pezonHitSkin = null;
				switch (m_side)
				{
				case Side.L:
					medioDeTetaSkin = senos.l;
					pezonHitSkin = senos2.l;
					break;
				case Side.R:
					medioDeTetaSkin = senos.r;
					pezonHitSkin = senos2.r;
					break;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
				m_basePhysicPose.Load(rigid.transform);
				m_MedioPhysicPose.Load(medioDeTetaSkin.rigid.transform);
				m_puntaPhysicPose.Load(pezonHitSkin.rigid.transform);
			}
		}

		private void M_ScaleChangedBroadcaster_ScaleChanged(ScaleChangedBroadcaster.Target target)
		{
			FemaleSkins obj = (FemaleSkins)base.owner;
			FemaleSkins.HitSkins.ParBaseTetas senos = obj.hitSkins.partes.senos000;
			FemaleSkins.HitSkins.ParMedioTetas senos2 = obj.hitSkins.partes.senos001;
			BaseDeTetaSkin baseDeTetaSkin;
			MedioDeTetaSkin medioDeTetaSkin;
			MedioDeTetaSkin medioDeTetaSkin2;
			switch (m_side)
			{
			case Side.L:
				baseDeTetaSkin = senos.r;
				medioDeTetaSkin = senos2.l;
				medioDeTetaSkin2 = senos2.r;
				break;
			case Side.R:
				baseDeTetaSkin = senos.l;
				medioDeTetaSkin = senos2.r;
				medioDeTetaSkin2 = senos2.l;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			baseDeTetaSkin?.M_ScaleChangedBroadcasterOtherSide_ScaleChanged(medioDeTetaSkin2, this, medioDeTetaSkin, target);
			if (m_side == Side.R)
			{
				JuntarUpdate(medioDeTetaSkin, baseDeTetaSkin, medioDeTetaSkin2, out var fixOtherSide);
				if (fixOtherSide)
				{
					baseDeTetaSkin.FixTetas(fixJuntarJoint: false);
				}
			}
			FixTetas(fixJuntarJoint: false);
		}

		private void M_ScaleChangedBroadcasterOtherSide_ScaleChanged(MedioDeTetaSkin medio, BaseDeTetaSkin otherSideBase, MedioDeTetaSkin otherSideMase, ScaleChangedBroadcaster.Target target)
		{
			if (m_side == Side.R)
			{
				JuntarUpdate(medio, otherSideBase, otherSideMase, out var _);
			}
		}

		private void JuntarUpdate(MedioDeTetaSkin medio, BaseDeTetaSkin otherSideBase, MedioDeTetaSkin otherSideMedio, out bool fixOtherSide)
		{
			if (otherSideBase == this || m_side != Side.R || otherSideBase.m_side != Side.L)
			{
				throw new InvalidOperationException();
			}
			if (medio == otherSideMedio || medio.side != Side.R || otherSideMedio.side != Side.L)
			{
				throw new InvalidOperationException();
			}
			SavePose();
			otherSideBase.SavePose();
			FemaleSkins femaleSkins = (FemaleSkins)base.owner;
			FemaleChar obj = (FemaleChar)femaleSkins.character;
			float num = Mathf.Clamp01(m_distanciaEntreTetasModificable.ModificarValor(1f));
			fixOtherSide = num < 1f;
			StretchToPhysicsUserForSkeleton baseStretchToR = obj.senosConstraints.baseStretchToR;
			StretchToPhysicsUserForSkeleton baseStretchToL = obj.senosConstraints.baseStretchToL;
			BaseBone componentNotNull = m_physicTrackBoneRigid.GetComponentNotNull<BaseBone>();
			BaseBone componentNotNull2 = otherSideBase.m_physicTrackBoneRigid.GetComponentNotNull<BaseBone>();
			BaseBone componentNotNull3 = m_baseDePechoBone.GetComponentNotNull<BaseBone>();
			BaseBone componentNotNull4 = otherSideBase.m_baseDePechoBone.GetComponentNotNull<BaseBone>();
			BaseBone componentNotNull5 = m_Scaler.GetComponentNotNull<BaseBone>();
			BaseBone componentNotNull6 = otherSideBase.m_Scaler.GetComponentNotNull<BaseBone>();
			componentNotNull5.modificadoresEscaleWeigth = 1f;
			componentNotNull5.modificadorSpeedNext = 1.7014117E+38f;
			componentNotNull6.modificadoresEscaleWeigth = 1f;
			componentNotNull6.modificadorSpeedNext = 1.7014117E+38f;
			componentNotNull5.ActualizarScala();
			componentNotNull6.ActualizarScala();
			float t = MathfExtension.InverseLerpConMedio(0.5f, 1f, 2f, componentNotNull5.transform.localScale.Escala());
			float t2 = MathfExtension.InverseLerpConMedio(0.5f, 1f, 2f, componentNotNull6.transform.localScale.Escala());
			t = MathfExtension.LerpConMedio(distanciaEntreTetasConfig.minDistanceModAtHalfScale, distanciaEntreTetasConfig.minDistanceModAtOneScale, distanciaEntreTetasConfig.minDistanceModAtDoubleScale, t);
			t2 = MathfExtension.LerpConMedio(distanciaEntreTetasConfig.minDistanceModAtHalfScale, distanciaEntreTetasConfig.minDistanceModAtOneScale, distanciaEntreTetasConfig.minDistanceModAtDoubleScale, t2);
			if (num < 1f)
			{
				componentNotNull.modificadoresPositionWeigth2 = (componentNotNull.modificadoresRotationWeigth2 = 0f);
				componentNotNull.modificadoresPositionWeigth = (componentNotNull.modificadoresRotationWeigth = 0f);
				componentNotNull.modificadoresEscaleWeigth = 0f;
				componentNotNull.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull2.modificadoresPositionWeigth2 = (componentNotNull2.modificadoresRotationWeigth2 = 0f);
				componentNotNull2.modificadoresPositionWeigth = (componentNotNull2.modificadoresRotationWeigth = 0f);
				componentNotNull2.modificadoresEscaleWeigth = 0f;
				componentNotNull2.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull3.modificadoresPositionWeigth2 = (componentNotNull3.modificadoresRotationWeigth2 = 0f);
				componentNotNull3.modificadoresPositionWeigth = (componentNotNull3.modificadoresRotationWeigth = 0f);
				componentNotNull3.modificadoresEscaleWeigth = 0f;
				componentNotNull3.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull4.modificadoresPositionWeigth2 = (componentNotNull4.modificadoresRotationWeigth2 = 0f);
				componentNotNull4.modificadoresPositionWeigth = (componentNotNull4.modificadoresRotationWeigth = 0f);
				componentNotNull4.modificadoresEscaleWeigth = 0f;
				componentNotNull4.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull5.modificadoresPositionWeigth2 = (componentNotNull5.modificadoresRotationWeigth2 = 0f);
				componentNotNull5.modificadoresPositionWeigth = (componentNotNull5.modificadoresRotationWeigth = 0f);
				componentNotNull5.modificadoresEscaleWeigth = 0f;
				componentNotNull5.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull6.modificadoresPositionWeigth2 = (componentNotNull6.modificadoresRotationWeigth2 = 0f);
				componentNotNull6.modificadoresPositionWeigth = (componentNotNull6.modificadoresRotationWeigth = 0f);
				componentNotNull6.modificadoresEscaleWeigth = 0f;
				componentNotNull6.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull.Actualziar();
				componentNotNull2.Actualziar();
				componentNotNull3.Actualziar();
				componentNotNull4.Actualziar();
				componentNotNull5.Actualziar();
				componentNotNull6.Actualziar();
				SavePhysicPose();
				otherSideBase.SavePhysicPose();
				ResetPoseTetas();
				otherSideBase.ResetPoseTetas();
				float a = (t + t2) / 2f;
				a = Mathf.Lerp(a, 1f, num);
				a = Mathf.Lerp(1f, a, distanciaEntreTetasConfig.minDistanceModToPhyscis);
				a = MathfExtension.LerpConMedio(-1f, 0f, 1f, a);
				if (m_juntarJoint == null)
				{
					BaseDeTetaToBaseDeTetaJoint.Configuracion configuracion = new BaseDeTetaToBaseDeTetaJoint.Configuracion();
					configuracion.jointDistancesAdmin.targetPosition.freeTrackOptions.minDistanceMod = a;
					m_juntarJoint = recalculableJoint.transform.parent.CreateChild("JuntarTetasJoint", heredarLayer: true).gameObject.AddComponent<BaseDeTetaToBaseDeTetaJoint>();
					m_juntarJoint.Init(this, otherSideBase, configuracion, joint.jointRigidbody, otherSideBase.joint.jointRigidbody);
				}
				else
				{
					m_juntarJoint.configuracion.jointDistancesAdmin.targetPosition.freeTrackOptions.minDistanceMod = a;
					m_juntarJoint.SelfFixAdmins();
				}
				LoadPhysicPose();
				otherSideBase.LoadPhysicPose();
			}
			else
			{
				if (m_juntarJoint != null)
				{
					UnityEngine.Object.Destroy(m_juntarJoint.gameObject);
				}
				m_juntarJoint = null;
			}
			baseStretchToR.userScaleModificableY.ObtenerModificadorNotNull(this).valor.valor = Mathf.Lerp(Mathf.Lerp(distanciaEntreTetasConfig.yScaleAtMinDistance, 1f, t), 1f, num);
			baseStretchToL.userScaleModificableY.ObtenerModificadorNotNull(otherSideBase).valor.valor = Mathf.Lerp(Mathf.Lerp(distanciaEntreTetasConfig.yScaleAtMinDistance, 1f, t2), 1f, num);
			baseStretchToR.flagUpdateConfig = (baseStretchToL.flagUpdateConfig = true);
			Vector3 vector = componentNotNull.transform.parent.TransformPoint(componentNotNull.initialLocalPosition);
			Vector3 vector2 = componentNotNull2.transform.parent.TransformPoint(componentNotNull2.initialLocalPosition);
			Vector3 vector3 = componentNotNull3.transform.parent.TransformPoint(componentNotNull3.initialLocalPosition);
			Vector3 vector4 = componentNotNull4.transform.parent.TransformPoint(componentNotNull4.initialLocalPosition);
			Vector3 vector5 = componentNotNull5.transform.parent.TransformPoint(componentNotNull5.initialLocalPosition);
			Vector3 vector6 = componentNotNull6.transform.parent.TransformPoint(componentNotNull6.initialLocalPosition);
			Vector3 vector7 = (vector + vector2) / 2f;
			Vector3 vector8 = vector3 - vector;
			Vector3 vector9 = vector4 - vector2;
			Vector3 vector10 = vector5 - vector;
			Vector3 vector11 = vector6 - vector2;
			Vector3 vector12 = componentNotNull.transform.parent.InverseTransformPoint(vector7) - componentNotNull.initialLocalPosition;
			Vector3 vector13 = componentNotNull2.transform.parent.InverseTransformPoint(vector7) - componentNotNull2.initialLocalPosition;
			Vector3 vector14 = componentNotNull3.transform.parent.InverseTransformPoint(vector7 + vector8) - componentNotNull3.initialLocalPosition;
			Vector3 vector15 = componentNotNull4.transform.parent.InverseTransformPoint(vector7 + vector9) - componentNotNull4.initialLocalPosition;
			Vector3 vector16 = componentNotNull5.transform.parent.InverseTransformPoint(vector7 + vector10) - componentNotNull5.initialLocalPosition;
			Vector3 vector17 = componentNotNull6.transform.parent.InverseTransformPoint(vector7 + vector11) - componentNotNull6.initialLocalPosition;
			vector12 = Vector3.Lerp(vector12 * t.Inverse01(), Vector3.zero, num);
			vector13 = Vector3.Lerp(vector13 * t2.Inverse01(), Vector3.zero, num);
			vector14 = Vector3.Lerp(vector14 * t.Inverse01() * distanciaEntreTetasConfig.distanciaCostillasMod, Vector3.zero, num);
			vector15 = Vector3.Lerp(vector15 * t2.Inverse01() * distanciaEntreTetasConfig.distanciaCostillasMod, Vector3.zero, num);
			vector16 = Vector3.Lerp(vector16 * t.Inverse01(), Vector3.zero, num);
			vector17 = Vector3.Lerp(vector17 * t2.Inverse01(), Vector3.zero, num);
			componentNotNull.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector12.x;
			componentNotNull.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector12.y;
			componentNotNull.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector12.z;
			componentNotNull3.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector14.x;
			componentNotNull3.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector14.y;
			componentNotNull3.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector14.z;
			componentNotNull5.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector16.x;
			componentNotNull5.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector16.y;
			componentNotNull5.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(this).valor.valor = vector16.z;
			componentNotNull2.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector13.x;
			componentNotNull2.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector13.y;
			componentNotNull2.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector13.z;
			componentNotNull4.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector15.x;
			componentNotNull4.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector15.y;
			componentNotNull4.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector15.z;
			componentNotNull6.modificableDePosicionLocal.x2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector17.x;
			componentNotNull6.modificableDePosicionLocal.y2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector17.y;
			componentNotNull6.modificableDePosicionLocal.z2.modificable.ObtenerModificadorNotNull(otherSideBase).valor.valor = vector17.z;
			if (num < 1f)
			{
				femaleSkins.ignoreCollisionBetweenBreast = true;
				componentNotNull.modificadoresEscaleWeigth = (componentNotNull.modificadoresPositionWeigth2 = (componentNotNull.modificadoresRotationWeigth2 = 1f));
				componentNotNull.modificadoresPositionWeigth = (componentNotNull.modificadoresRotationWeigth = 0f);
				componentNotNull.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull2.modificadoresEscaleWeigth = (componentNotNull2.modificadoresPositionWeigth2 = (componentNotNull2.modificadoresRotationWeigth2 = 1f));
				componentNotNull2.modificadoresPositionWeigth = (componentNotNull2.modificadoresRotationWeigth = 0f);
				componentNotNull2.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull3.modificadoresEscaleWeigth = (componentNotNull3.modificadoresPositionWeigth2 = (componentNotNull3.modificadoresRotationWeigth2 = 1f));
				componentNotNull3.modificadoresPositionWeigth = (componentNotNull3.modificadoresRotationWeigth = 0f);
				componentNotNull3.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull4.modificadoresEscaleWeigth = (componentNotNull4.modificadoresPositionWeigth2 = (componentNotNull4.modificadoresRotationWeigth2 = 1f));
				componentNotNull4.modificadoresPositionWeigth = (componentNotNull4.modificadoresRotationWeigth = 0f);
				componentNotNull4.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull5.modificadoresEscaleWeigth = (componentNotNull5.modificadoresPositionWeigth2 = (componentNotNull5.modificadoresRotationWeigth2 = 1f));
				componentNotNull5.modificadoresPositionWeigth = (componentNotNull5.modificadoresRotationWeigth = 0f);
				componentNotNull5.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull6.modificadoresEscaleWeigth = (componentNotNull6.modificadoresPositionWeigth2 = (componentNotNull6.modificadoresRotationWeigth2 = 1f));
				componentNotNull6.modificadoresPositionWeigth = (componentNotNull6.modificadoresRotationWeigth = 0f);
				componentNotNull6.modificadorSpeedNext = 1.7014117E+38f;
				componentNotNull.Actualziar();
				componentNotNull2.Actualziar();
				componentNotNull3.Actualziar();
				componentNotNull4.Actualziar();
				componentNotNull5.Actualziar();
				componentNotNull6.Actualziar();
				medio.joint.motionsAdmin.overrides.xMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.overrides.yMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.overrides.zMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.overrides.angularXMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.overrides.angularYMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.overrides.angularZMotion = ConfigurableJointMotion.Locked;
				medio.joint.motionsAdmin.Fix();
				otherSideMedio.joint.motionsAdmin.overrides.xMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.overrides.yMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.overrides.zMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.overrides.angularXMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.overrides.angularYMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.overrides.angularZMotion = ConfigurableJointMotion.Locked;
				otherSideMedio.joint.motionsAdmin.Fix();
			}
			else
			{
				femaleSkins.ignoreCollisionBetweenBreast = false;
				componentNotNull.modificadoresPositionWeigth2 = (componentNotNull.modificadoresRotationWeigth2 = 0f);
				componentNotNull.modificadoresEscaleWeigth = (componentNotNull.modificadoresPositionWeigth = (componentNotNull.modificadoresRotationWeigth = 1f));
				componentNotNull2.modificadoresPositionWeigth2 = (componentNotNull2.modificadoresRotationWeigth2 = 0f);
				componentNotNull2.modificadoresEscaleWeigth = (componentNotNull2.modificadoresPositionWeigth = (componentNotNull2.modificadoresRotationWeigth = 1f));
				componentNotNull3.modificadoresPositionWeigth2 = (componentNotNull3.modificadoresRotationWeigth2 = 0f);
				componentNotNull3.modificadoresEscaleWeigth = (componentNotNull3.modificadoresPositionWeigth = (componentNotNull3.modificadoresRotationWeigth = 1f));
				componentNotNull4.modificadoresPositionWeigth2 = (componentNotNull4.modificadoresRotationWeigth2 = 0f);
				componentNotNull4.modificadoresEscaleWeigth = (componentNotNull4.modificadoresPositionWeigth = (componentNotNull4.modificadoresRotationWeigth = 1f));
				componentNotNull5.modificadoresPositionWeigth2 = (componentNotNull5.modificadoresRotationWeigth2 = 0f);
				componentNotNull5.modificadoresEscaleWeigth = (componentNotNull5.modificadoresPositionWeigth = (componentNotNull5.modificadoresRotationWeigth = 1f));
				componentNotNull6.modificadoresPositionWeigth2 = (componentNotNull6.modificadoresRotationWeigth2 = 0f);
				componentNotNull6.modificadoresEscaleWeigth = (componentNotNull6.modificadoresPositionWeigth = (componentNotNull6.modificadoresRotationWeigth = 1f));
				medio.joint.motionsAdmin.overrides.xMotion = null;
				medio.joint.motionsAdmin.overrides.yMotion = null;
				medio.joint.motionsAdmin.overrides.zMotion = null;
				medio.joint.motionsAdmin.overrides.angularXMotion = null;
				medio.joint.motionsAdmin.overrides.angularYMotion = null;
				medio.joint.motionsAdmin.overrides.angularZMotion = null;
				medio.joint.motionsAdmin.Fix();
				otherSideMedio.joint.motionsAdmin.overrides.xMotion = null;
				otherSideMedio.joint.motionsAdmin.overrides.yMotion = null;
				otherSideMedio.joint.motionsAdmin.overrides.zMotion = null;
				otherSideMedio.joint.motionsAdmin.overrides.angularXMotion = null;
				otherSideMedio.joint.motionsAdmin.overrides.angularYMotion = null;
				otherSideMedio.joint.motionsAdmin.overrides.angularZMotion = null;
				otherSideMedio.joint.motionsAdmin.Fix();
			}
			LoadPose();
			otherSideBase.LoadPose();
			femaleSkins.ReIgnoreSkinSelfCollisions();
		}

		private void Juntar(float distanciarW, UnityEngine.Object modificadorOrigen)
		{
			m_distanciaEntreTetasModificable.ObtenerModificadorNotNull(modificadorOrigen).valor.valor = distanciarW;
		}

		private void DejarDeJuntar(UnityEngine.Object modificadorOrigen)
		{
			m_distanciaEntreTetasModificable.RemoverModificador(modificadorOrigen);
		}
	}
}
