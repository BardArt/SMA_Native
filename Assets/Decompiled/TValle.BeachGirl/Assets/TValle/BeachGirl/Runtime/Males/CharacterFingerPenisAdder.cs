using System;
using Assets.Base.BeachGirl.Mapas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Males
{
	[RequireComponent(typeof(ICharacter))]
	public class CharacterFingerPenisAdder : BaseCharacterPenisAdder<Finger>
	{
		public const int cantidadDePuntos = 2;

		[SerializeField]
		private PenisPoint.Configuracion puntosConfig = new PenisPoint.FingerPenisConfiguracion();

		[SerializeField]
		[Tooltip("Si es null se usara el animator para buscarlo")]
		private Transform pushingBone;

		public float localRadiusProximal = 0.0095f;

		public float localRadiusMiddle = 0.0082f;

		public float localRadiusDistal = 0.007f;

		public Vector3 localUpAxis = -Vector3.right;

		public Vector3 localRightAxis = -Vector3.forward;

		[ReadOnlyUI]
		[SerializeField]
		protected Quaternion m_rotationOffset;

		[SerializeField]
		[Tooltip("Si es null se usara el animator para crear uno")]
		protected Transform m_baseDelDedoParaPhyscis;

		protected Transform m_RootDelDedoParaPhyscis;

		[Obsolete("", true)]
		protected Transform m_baseDelDedoBone;

		protected Transform m_holderForPhyscis;

		protected TrasnformCopier m_RootToHandFollower;

		protected sealed override IPenisBoneMap penisBoneMap => Singleton<MapasDeHuesos>.instance.mapas.fingerBoneMap;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_initailSize = 1f;
			m_initailErection = 100f;
			m_angleAgaintsGravity = 0f;
		}

		protected sealed override PenisPoint.Configuracion GetConfig()
		{
			return puntosConfig;
		}

		protected sealed override PenisPointColliderSizeGetterHandler SizeGetter()
		{
			return PenisPointColliderSizeGetterHandler;
		}

		protected sealed override Transform GetChainHolder()
		{
			Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
			m_holderForPhyscis = boneTransform.transform.CreateChild("Finger Physics");
			m_holderForPhyscis.parent = m_Character.bodyAnimator.transform;
			return m_holderForPhyscis.CreateChild("Chain");
		}

		protected sealed override void Awaking(Transform chainHolder)
		{
			m_rotationOffset = Quaternion.LookRotation(Vector3.Cross(localRightAxis.normalized, localUpAxis.normalized).normalized, localUpAxis.normalized);
			Transform some = (m_overrideSkinSurfaceTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightIndexProximal));
			if (m_baseDelDedoParaPhyscis == null)
			{
				Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
				m_RootDelDedoParaPhyscis = boneTransform.CreateChild(boneTransform.name);
				m_RootDelDedoParaPhyscis.rotation *= m_rotationOffset;
				m_RootDelDedoParaPhyscis.parent = m_holderForPhyscis;
				m_RootToHandFollower = m_RootDelDedoParaPhyscis.GetComponentNotNull<TrasnformCopier>();
				m_RootToHandFollower.Init(copyScale: true, m_RootToHandFollower.transform, boneTransform, GlobalUpdater.UpdateType.beforeFixedUpdates1, 0, useEvent2: false, m_rotationOffset.eulerAngles);
				m_baseDelDedoParaPhyscis = some.CreateChild(penisBoneMap.penisBase);
				m_baseDelDedoParaPhyscis.parent = m_holderForPhyscis;
			}
			m_baseDelDedoParaPhyscis.rotation *= m_rotationOffset;
		}

		protected override Transform GetConnstraintsRootBone()
		{
			return m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
		}

		protected override void OnRootConfigCreated(PenisPoint.Configuracion arg1, PenisLinearChain arg2)
		{
			base.OnRootConfigCreated(arg1, arg2);
			arg1.jointAnglesAdmin = (JointAnglesAdmin.Configuracion)arg1.jointAnglesAdmin.Clone();
			arg1.jointDrivesAdminV2 = (JointDrivesAdminV2.Configuracion)arg1.jointDrivesAdminV2.Clone();
			arg1.jointMotionsAdmin = (JointMotionsAdmin.Configuracion)arg1.jointMotionsAdmin.Clone();
			FixRootPoint(arg1, arg2);
			arg2.jointsFixing += delegate(LinearChainTipo2<PenisPoint, PenisPoint.Configuracion> c)
			{
				FixRootPoint(c.rootPunto.configuracion, (PenisLinearChain)c);
			};
		}

		private static void FixRootPoint(PenisPoint.Configuracion arg1, PenisLinearChain arg2)
		{
			arg1.jointMotionsAdmin.angularXMotion = ConfigurableJointMotion.Free;
			arg1.jointMotionsAdmin.angularYMotion = ConfigurableJointMotion.Free;
			arg1.jointMotionsAdmin.angularZMotion = ConfigurableJointMotion.Free;
			arg1.jointAnglesAdmin.lowAngularXLimit = -55f;
			arg1.jointAnglesAdmin.angularYLimit = 55f;
			arg1.jointAnglesAdmin.angularZLimit = 45f;
			arg1.jointDrivesAdminV2.xAngularDrive.CopyFrom(arg2.puntosConfig.jointDrivesAdminV2.xAngularDrive);
			arg1.jointDrivesAdminV2.yzAngularDrive.CopyFrom(arg2.puntosConfig.jointDrivesAdminV2.yzAngularDrive);
			arg1.jointDrivesAdminV2.xAngularDrive.Modificar(0.75f);
			arg1.jointDrivesAdminV2.yzAngularDrive.Modificar(0.75f);
		}

		protected override void OnSettingConfigToPoint(PenisPoint point, int index, ref PenisPoint.Configuracion config, LinearChainTipo2<PenisPoint, PenisPoint.Configuracion> sender)
		{
			base.OnSettingConfigToPoint(point, index, ref config, sender);
			if (index.IsLastIndex(2))
			{
				config = (PenisPoint.Configuracion)config.Clone();
				config.jointAnglesAdmin = (JointAnglesAdmin.Configuracion)config.jointAnglesAdmin.Clone();
				config.jointDrivesAdminV2 = (JointDrivesAdminV2.Configuracion)config.jointDrivesAdminV2.Clone();
				FixTipPoint(config, (PenisLinearChain)sender);
				sender.jointsFixing += delegate(LinearChainTipo2<PenisPoint, PenisPoint.Configuracion> c)
				{
					FixTipPoint(sender.last.configuracion, (PenisLinearChain)c);
				};
			}
		}

		private static void FixTipPoint(PenisPoint.Configuracion arg1, PenisLinearChain arg2)
		{
			arg1.jointAnglesAdmin.lowAngularXLimit = arg2.puntosConfig.jointAnglesAdmin.lowAngularXLimit * 3f;
			arg1.jointDrivesAdminV2.xAngularDrive.CopyFrom(arg2.puntosConfig.jointDrivesAdminV2.xAngularDrive);
			arg1.jointDrivesAdminV2.xAngularDrive.Modificar(0.75f);
		}

		protected override void AfterReferencesSetted()
		{
			base.AfterReferencesSetted();
			m_Penis.partesConfig.freeAngularMotionsOnPenetracion = true;
			m_Penis.partesConfig.colRadiusInfluenceOnCollision = 0.2f;
			m_Penis.partesConfig.colRadiusInfluenceOnHelperVag = 0.2f;
			m_Penis.partesConfig.colRadiusInfluenceOnHelperAnus = 0.666f;
			m_Penis.partesConfig.colRadiusInfluenceOnHelperFace = 0f;
			m_Penis.partesConfig.maxColRadiusWhenCloseToHoleVag = 0.666f;
			m_Penis.partesConfig.maxColRadiusWhenCloseToHoleAnus = 0.333f;
			m_Penis.partesConfig.maxColRadiusWhenCloseToHoleFace = 1f;
			m_Penis.apuntarVelocidadAlEntrar *= 100f;
			m_Penis.apuntarVelocidadAlSalir *= 100f;
			m_PenisLinearChain.SetInitialConfig(FollowerInBones: false, 2, m_rotationOffset.eulerAngles);
			m_PenisLinearChain.SetCustomTransforms(m_RootDelDedoParaPhyscis, m_baseDelDedoParaPhyscis);
			m_PenisLinearChain.SetFollowerEventDelegate(FolowerEventGetter);
		}

		private static void FolowerEventGetter(int index, out int updateIndex, out GlobalUpdater.UpdateType updateEvent)
		{
			updateIndex = index + 1;
			updateEvent = GlobalUpdater.UpdateType.lateUpdateAfterMalePupetMaster;
		}

		protected sealed override Transform GetPushingBone()
		{
			if (pushingBone != null)
			{
				return pushingBone;
			}
			return m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
		}

		protected override Transform GetSkeletonRoot()
		{
			return m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
		}

		private void PenisPointColliderSizeGetterHandler(PenisPoint punto, int index, Transform current, Transform next, out float localLargo, out float localRadius)
		{
			switch (index)
			{
			case 0:
				localLargo = current.InverseTransformPoint(next.position).magnitude;
				localRadius = localRadiusProximal;
				break;
			case 1:
				localLargo = current.InverseTransformPoint(next.position).magnitude;
				localRadius = localRadiusMiddle;
				break;
			case 2:
				localLargo = current.InverseTransformPoint(next.position).magnitude;
				localRadius = localRadiusDistal;
				localLargo -= localRadius;
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			}
		}

		protected override void BeforeStartPenis()
		{
			base.BeforeStartPenis();
			m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand).GetComponentNotNull<FingerPenisDedosParentFix>();
			m_Penis.SetPhysicMaterial(Singleton<ColecionDePhysicsMaterials>.instance.dedo);
			m_PenisLinearChain.redistribuirMasa = false;
			m_PenisLinearChain.addingFollowers += M_PenisLinearChain_addingFollowers;
		}

		private void M_PenisLinearChain_addingFollowers(TrasnformCopier follower, int index, ref Vector3 poitionOffset, ref Quaternion rotationOffset, ref bool followScale, ref bool usarScaleMod, PenisLinearChain sender)
		{
			usarScaleMod = false;
			followScale = true;
			switch (index)
			{
			case 0:
				poitionOffset += new Vector3(0f, 0.002f, 0f);
				rotationOffset *= Quaternion.Euler(new Vector3(0f, 0f, -10f));
				break;
			case 1:
				poitionOffset += new Vector3(0f, -0.001f, 0f);
				rotationOffset *= Quaternion.Euler(new Vector3(0f, 0f, 5f));
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			case -1:
				break;
			}
		}
	}
}
