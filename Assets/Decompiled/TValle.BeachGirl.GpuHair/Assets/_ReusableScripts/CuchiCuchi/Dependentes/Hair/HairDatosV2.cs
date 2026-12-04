using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Shapes;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using GPUTools.Hair.Scripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public sealed class HairDatosV2 : CustomUpdatedMonobehaviourBase
	{
		public Camera overridingCamera;

		public float modLOD = 1f;

		public float modMovement = 1f;

		public bool alwaysDraw;

		public Transform cabeza;

		public Transform cuello;

		public Transform hombro_l;

		public Transform hombro_r;

		public Transform pecho;

		public Transform seno_l;

		public Transform senoMedio_l;

		public Transform senoPunta_l;

		public Transform seno_r;

		public Transform senoMedio_r;

		public Transform senoPunta_r;

		public Transform spine;

		public Transform hips;

		public Vector3 headCenterLocalOffset;

		private Animator m_Animator;

		private ICharacter m_char;

		public List<ModificadorDeEscalableSegunFemaleShape.Info> headModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> cuelloModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> hombroLModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> hombroRModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> pechoModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> spineModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		public List<ModificadorDeEscalableSegunFemaleShape.Info> hipsModificaciones = new List<ModificadorDeEscalableSegunFemaleShape.Info>();

		private Transform m_headBone;

		public int lightLayer;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = GetComponentInParent<ICharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			if (m_char.isStared)
			{
				throw new NotSupportedException();
			}
			m_Animator = m_char.GetComponentInChildren<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_headBone = m_Animator.GetBoneTransform(HumanBodyBones.Head);
			CookColiders(cabeza);
			CookColiders(cuello);
			CookColiders(hombro_l);
			CookColiders(hombro_r);
			CookColiders(pecho);
			CookColiders(seno_l);
			CookColiders(senoMedio_l);
			CookColiders(senoPunta_l);
			CookColiders(seno_r);
			CookColiders(senoMedio_r);
			CookColiders(senoPunta_r);
			CookColiders(spine);
			CookColiders(hips);
			cabeza.SetParent(cuello.transform, worldPositionStays: true);
			MatrixFollower headFollowe = AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.Head), cabeza, 1f, MatrixFollower.ScaleMod.local);
			headFollowe.customUpdate = true;
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.Neck), cuello, 1f).followed += delegate
			{
				if (headFollowe.isActiveAndEnabled)
				{
					headFollowe.Follow();
				}
			};
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.LeftShoulder), hombro_l, 1f);
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.RightShoulder), hombro_r, 1f);
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.Chest), pecho, 1f);
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.Spine), spine, 1f);
			AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.Hips), hips, 1f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSSCALERPecho_L), m_Animator, seno_l, 0.33f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSPecho_L_001), m_Animator, senoMedio_l, 0.475f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSPecho_L_002), m_Animator, senoPunta_l, 1f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSSCALERPecho_R), m_Animator, seno_r, 0.33f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSPecho_R_001), m_Animator, senoMedio_r, 0.475f);
			AddFollwoer(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.PHYSICSPecho_R_002), m_Animator, senoPunta_r, 1f);
			AddModificable(cabeza, headModificaciones);
			AddModificable(cuello, cuelloModificaciones);
			AddModificable(hombro_l, hombroLModificaciones);
			AddModificable(hombro_r, hombroRModificaciones);
			AddModificable(pecho, pechoModificaciones);
			AddModificable(spine, spineModificaciones);
			AddModificable(hips, hipsModificaciones);
		}

		public static MatrixFollower AddFollwoer(string toFollowe, Animator animator, Transform followerTransform, float scaleW, MatrixFollower.ScaleMod scaleMod = MatrixFollower.ScaleMod.lossy)
		{
			return AddFollwoer(animator.GetBoneTransform(HumanBodyBones.Hips).FindDeepChild(toFollowe), followerTransform, scaleW);
		}

		public static MatrixFollower AddFollwoer(Transform toFollowe, Transform followerTransform, float scaleW, MatrixFollower.ScaleMod scaleMod = MatrixFollower.ScaleMod.lossy)
		{
			MatrixFollower matrixFollower = followerTransform.gameObject.AddComponent<MatrixFollower>();
			matrixFollower.initType = MatrixFollowerBase.InitType.custom;
			matrixFollower.updateEvent = GlobalUpdater.UpdateType.lateUpdateAfterPupetMaster;
			matrixFollower.target = toFollowe;
			if (scaleW <= 0f)
			{
				matrixFollower.scaleConfig.follow = false;
			}
			else
			{
				matrixFollower.scaleConfig.w = scaleW;
			}
			matrixFollower.scaleMod = scaleMod;
			matrixFollower.Init();
			return matrixFollower;
		}

		public static FollowAnimatorBone AddFollwoer(HumanBodyBones toFollow, Transform followerTransform, bool followLossyScale = true)
		{
			FollowAnimatorBone followAnimatorBone = followerTransform.gameObject.AddComponent<FollowAnimatorBone>();
			followAnimatorBone.followEvent = GlobalUpdater.UpdateType.afterAnimationConstraints;
			followAnimatorBone.boneToFollow = toFollow;
			followAnimatorBone.followLossyScale = followLossyScale;
			followAnimatorBone.Init();
			return followAnimatorBone;
		}

		public static TrasnformCopiadorManual AddCopiador(Transform toFollowe, Transform followerTransform, bool followScale = true)
		{
			TrasnformCopiadorManual trasnformCopiadorManual = followerTransform.gameObject.AddComponent<TrasnformCopiadorManual>();
			trasnformCopiadorManual.Init(followScale, trasnformCopiadorManual.transform, toFollowe);
			return trasnformCopiadorManual;
		}

		public static void AddModificable(Transform followerTransform, List<ModificadorDeEscalableSegunFemaleShape.Info> configInfos)
		{
			followerTransform.gameObject.AddComponent<ModificadorDeEscalableSegunFemaleShape>().modificacionInfo = configInfos;
		}

		public void LoadTo(HairSettings hairSettings, EstiloDeCabelloGpu stylo)
		{
			UpdateColliderProviders(hairSettings);
			hairSettings.StandsSettings.HeadCenter = headCenterLocalOffset;
			if (!hairSettings.isStared)
			{
				hairSettings.stared += M_HairSettings_stared;
			}
			else
			{
				M_HairSettings_stared(hairSettings);
			}
			if (overridingCamera != null)
			{
				hairSettings.LODSettings.ViewCamera = overridingCamera;
			}
			else if (Singleton<CurrentMainChar>.IsInScene)
			{
				hairSettings.LODSettings.ViewCamera = Singleton<CurrentMainChar>.instance.camara?.camara;
				if (hairSettings.LODSettings.ViewCamera == null)
				{
					Character obj = Singleton<CurrentMainChar>.instance.main?.character;
					hairSettings.LODSettings.ViewCamera = obj?.cameraAtada?.GetCamara();
				}
			}
			stylo.modLOD = modLOD;
			hairSettings.PhysicsSettings.Drag = Mathf.LerpUnclamped(1f, hairSettings.PhysicsSettings.Drag, modMovement);
			hairSettings.PhysicsSettings.Gravity.y = Mathf.LerpUnclamped(0f, hairSettings.PhysicsSettings.Gravity.y, modMovement);
		}

		public void UpdateColliderProviders(HairSettings hairSettings)
		{
			hairSettings.PhysicsSettings.ColliderProviders.Clear();
			hairSettings.PhysicsSettings.ColliderProviders.AddRange(new List<GameObject>
			{
				cabeza.gameObject, cuello.gameObject, hombro_l.gameObject, hombro_r.gameObject, pecho.gameObject, seno_l.gameObject, senoMedio_l.gameObject, senoPunta_l.gameObject, seno_r.gameObject, senoMedio_r.gameObject,
				senoPunta_r.gameObject, spine.gameObject, hips.gameObject
			});
			if (MainChar.current != null)
			{
				HairDatosV2Hands componentInChildren = MainChar.current.GetComponentInChildren<HairDatosV2Hands>();
				if (componentInChildren != null && componentInChildren.isAwaken)
				{
					hairSettings.PhysicsSettings.ColliderProviders.AddRange(new List<GameObject>
					{
						componentInChildren.hand_l.gameObject,
						componentInChildren.hand_r.gameObject,
						componentInChildren.index_l.gameObject,
						componentInChildren.index_r.gameObject
					});
				}
			}
		}

		private void M_HairSettings_stared(HairSettings hairSettings)
		{
			SetLayer(hairSettings);
			hairSettings.hairBuilded += HairSettings_hairBuilded;
			if (!Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.dibujarCabello)
			{
				hairSettings.GetComponent<IHairUpdaterTValle>().enabled = false;
				hairSettings.enabled = false;
				hairSettings.HairBuidCommand.hairRender.enabled = false;
				hairSettings.HairBuidCommand.hairRender.meshRenderer.enabled = false;
			}
		}

		private void HairSettings_hairBuilded(HairSettings hairSettings)
		{
			SetLayer(hairSettings);
		}

		private void SetLayer(HairSettings hairSettings)
		{
			hairSettings.HairBuidCommand.hairRender.meshRenderer.renderingLayerMask = (uint)lightLayer.ToLayerMask();
			hairSettings.alwaysDraw = alwaysDraw;
		}

		public static void CookColiders(Transform target)
		{
			if (!Application.isPlaying)
			{
				throw new NotSupportedException();
			}
			SphereCollider[] componentsInChildren = target.GetComponentsInChildren<SphereCollider>();
			HashSet<Transform> hashSet = new HashSet<Transform>();
			SphereCollider[] array = componentsInChildren;
			foreach (SphereCollider sphereCollider in array)
			{
				if (!(sphereCollider.transform == target))
				{
					SphereCollider sphereCollider2 = target.gameObject.AddComponent<SphereCollider>();
					ExtendedMonoBehaviour.CopyCollider(sphereCollider2, sphereCollider);
					Vector3 position = sphereCollider.transform.TransformPoint(sphereCollider.center);
					sphereCollider2.center = target.InverseTransformPoint(position);
					hashSet.Add(sphereCollider.transform);
				}
			}
			foreach (Transform item in hashSet)
			{
				UnityEngine.Object.DestroyImmediate(item.gameObject);
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying && !(m_headBone == null))
			{
				Gizmos.DrawSphere(m_headBone.TransformPoint(headCenterLocalOffset), 0.01f);
			}
		}
	}
}
