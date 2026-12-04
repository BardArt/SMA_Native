using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using GPUTools.Common.Scripts.Tools.Ranges;
using GPUTools.Hair.Scripts;
using GPUTools.Hair.Scripts.Geometry.Constrains;
using GPUTools.Hair.Scripts.Settings;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public sealed class EstiloDeCabelloGpu : Skin
	{
		[Serializable]
		public class ConfigRender
		{
			public float maxRisosScaleMod = 1f;

			public float minLargoMod;

			public float minLargoReal = 0.333f;
		}

		[Serializable]
		[Obsolete]
		public class LazoData
		{
			[ReadOnlyUI]
			public GameObject prefab;

			[Obsolete]
			[ReadOnlyUI]
			public Vector3 localPosition;

			[Obsolete]
			[ReadOnlyUI]
			public Quaternion localRotation;
		}

		public float modLOD = 1f;

		[SerializeField]
		private Transform m_pivot;

		[SerializeField]
		private float m_largo;

		[SerializeField]
		private ConfigRender m_ConfigRender = new ConfigRender();

		[SerializeField]
		private List<GameObject> m_lazosPrefabs;

		[SerializeField]
		private List<HairJointArea> m_lazosJointsPrefabs;

		[NonSerialized]
		[Obsolete]
		[ReadOnlyUI]
		[SerializeField]
		private List<LazoData> m_lazosPrefabsData;

		[NonSerialized]
		private List<GameObject> m_lazosInstanciados = new List<GameObject>();

		[NonSerialized]
		private List<Skin> m_lazosAdded = new List<Skin>();

		[NonSerialized]
		private List<HairJointArea> m_jointsInstanciados = new List<HairJointArea>();

		private ICharacter m_ICharacter;

		private FollowAnimatorBone m_followerProvider;

		private FollowAnimatorBone m_followerSelf;

		private HairSettings m_HairSettings;

		private SkinnedMeshRenderer m_scalp;

		public float largo => m_largo;

		public float minLargoMod => m_ConfigRender.minLargoMod;

		public float maxRisosScaleMod => m_ConfigRender.maxRisosScaleMod;

		public float minLargoReal => m_ConfigRender.minLargoReal;

		public HairSettings hairSettings
		{
			get
			{
				if (m_HairSettings == null)
				{
					m_HairSettings = GetComponentInParent<HairSettings>();
				}
				return m_HairSettings;
			}
		}

		public SkinnedMeshRenderer gpuScalp
		{
			get
			{
				if (m_scalp == null)
				{
					m_scalp = GetComponent<SkinnedMeshRenderer>();
				}
				return m_scalp;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_pivot == null)
			{
				throw new ArgumentNullException("m_pivot", "m_pivot null reference.");
			}
			if (gpuScalp == null)
			{
				throw new ArgumentNullException("gpuScalp", "gpuScalp null reference.");
			}
			if (hairSettings == null)
			{
				throw new ArgumentNullException("m_HairSettings", "m_HairSettings null reference.");
			}
		}

		[Obsolete]
		private void UpdateLazosDataEditor()
		{
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter != null)
			{
				Transform head = m_ICharacter.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
				Vector3 localPosition = head.localPosition;
				Quaternion localRotation = head.localRotation;
				Vector3 localScale = head.localScale;
				Transform parent = head.parent;
				Matrix4x4 matrix4x;
				try
				{
					matrix4x = m_scalp.sharedMesh.bindposes[Array.FindIndex(m_scalp.bones, (Transform b) => b.name == head.name)];
				}
				catch (Exception ex)
				{
					throw ex;
				}
				Matrix4x4 matrix4x2 = base.owner.currentRootBoneOffset.inverse * base.owner.rootBoneInitialOffset;
				Matrix4x4 matrix = m_scalp.rootBone.localToWorldMatrix * matrix4x2 * matrix4x.inverse;
				head.parent = null;
				head.SetPositionAndRotation(Posicion(ref matrix), Rotacion(ref matrix));
				head.localScale = Scale(ref matrix);
				m_followerSelf = this.GetComponentNotNull<FollowAnimatorBone>();
				m_followerSelf.boneToFollow = HumanBodyBones.Head;
				m_followerSelf.followEvent = GlobalUpdater.UpdateType.afterAnimationConstraints;
				m_followerSelf.localRotOffset = new Vector3(-90f, 0f, 0f);
				m_followerSelf.followScale = true;
				m_followerSelf.followPosition = false;
				m_followerSelf.Init();
				head.parent = parent;
				head.localPosition = localPosition;
				head.localRotation = localRotation;
				head.localScale = localScale;
				m_pivot.GetComponentNotNull<HairReDrawOnScaleChanged>();
				m_followerProvider = m_pivot.GetComponentNotNull<FollowAnimatorBone>();
				m_followerProvider.customUpdate = true;
				m_followerProvider.boneToFollow = HumanBodyBones.Head;
				m_followerProvider.transform.position = head.position;
				m_followerProvider.Init();
				m_followerProvider.FollowAfter(m_followerSelf);
				if (m_lazosPrefabs.Count > 0)
				{
					ArmatureSkins componentEnRoot = m_ICharacter.GetComponentEnRoot<ArmatureSkins>();
					if (componentEnRoot != null)
					{
						foreach (GameObject lazosPrefab in m_lazosPrefabs)
						{
							GameObject gameObject = UnityEngine.Object.Instantiate(lazosPrefab, componentEnRoot.animator.transform.position, componentEnRoot.animator.transform.rotation, componentEnRoot.animator.transform);
							gameObject.gameObject.SetActive(value: true);
							gameObject.name = lazosPrefab.name;
							m_lazosInstanciados.Add(gameObject);
							SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
							foreach (SkinnedMeshRenderer render in componentsInChildren)
							{
								SkinConfig nothing = SkinConfig.nothing;
								nothing.copiaShapesDe.Add(MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
								Skin item = componentEnRoot.AddSkin<Skin, Skin>(render, nothing, changeTransform: true, skinEsRendererParent: false);
								m_lazosAdded.Add(item);
							}
						}
					}
				}
				if (m_lazosJointsPrefabs.Count > 0)
				{
					foreach (HairJointArea lazosJointsPrefab in m_lazosJointsPrefabs)
					{
						HairJointArea hairJointArea = UnityEngine.Object.Instantiate(lazosJointsPrefab, m_scalp.rootBone);
						hairJointArea.transform.localPosition = lazosJointsPrefab.transform.localPosition;
						hairJointArea.transform.localRotation = lazosJointsPrefab.transform.localRotation;
						hairJointArea.gameObject.SetActive(value: true);
						hairJointArea.name = lazosJointsPrefab.name;
						hairSettings.PhysicsSettings.JointAreas.Add(hairJointArea);
						m_jointsInstanciados.Add(hairJointArea);
					}
				}
			}
			else
			{
				Debug.LogError("Hair No se Acoplo A Ningun Character", this);
			}
			if (hairSettings.isStared)
			{
				HairSettings_stared(hairSettings);
			}
			else
			{
				hairSettings.stared += HairSettings_stared;
			}
			Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.onHairQualityChanged += Graficas_onHairQualityChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeGraficos>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.onHairQualityChanged -= Graficas_onHairQualityChanged;
			}
			if (m_ICharacter != null)
			{
				ArmatureSkins componentEnRoot = m_ICharacter.GetComponentEnRoot<ArmatureSkins>();
				if (componentEnRoot != null)
				{
					foreach (Skin item in m_lazosAdded)
					{
						componentEnRoot.RemoveSkin(item, destroy: false, unparent: false);
					}
				}
			}
			foreach (HairJointArea jointsInstanciado in m_jointsInstanciados)
			{
				UnityEngine.Object.Destroy(jointsInstanciado.gameObject);
			}
			foreach (GameObject lazosInstanciado in m_lazosInstanciados)
			{
				UnityEngine.Object.Destroy(lazosInstanciado.gameObject);
			}
		}

		public static Vector3 Posicion(ref Matrix4x4 matrix)
		{
			return matrix.GetColumn(3);
		}

		public static Quaternion Rotacion(ref Matrix4x4 matrix)
		{
			return Quaternion.LookRotation(matrix.GetColumn(2), matrix.GetColumn(1));
		}

		public static Vector3 Scale(ref Matrix4x4 m)
		{
			return new Vector3(m.GetColumn(0).magnitude, m.GetColumn(1).magnitude, m.GetColumn(2).magnitude);
		}

		private void HairSettings_stared(HairSettings obj)
		{
			Graficas_onHairQualityChanged(Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas);
			FloatRange distance = hairSettings.LODSettings.Distance;
			distance.Min *= modLOD;
			distance.Max *= modLOD;
			hairSettings.LODSettings.Distance = distance;
		}

		private void Graficas_onHairQualityChanged(ConfiguracionGeneralDeGraficos obj)
		{
			if (!hairSettings.isStared)
			{
				Debug.LogWarning("Cant shange hair Quality: hairSettings not stared", this);
				return;
			}
			HairLODSettings lODSettings = hairSettings.LODSettings;
			Debug.Log("Changing hair Quality to " + obj.hairQuality.ToString() + ". camera is: " + (lODSettings.ViewCamera ? lODSettings.ViewCamera.name : Camera.main?.ToString()), this);
			CollectionGpuHairQuality.Config config = obj.hairQuality switch
			{
				ConfiguracionGeneralDeGraficos.HairQuality.Low => Singleton<CollectionGpuHairQuality>.instance.low, 
				ConfiguracionGeneralDeGraficos.HairQuality.Medium => Singleton<CollectionGpuHairQuality>.instance.med, 
				ConfiguracionGeneralDeGraficos.HairQuality.High => Singleton<CollectionGpuHairQuality>.instance.hi, 
				ConfiguracionGeneralDeGraficos.HairQuality.VeryHigh => Singleton<CollectionGpuHairQuality>.instance.veryHigh, 
				_ => throw new ArgumentOutOfRangeException(obj.hairQuality.ToString()), 
			};
			lODSettings.Distance.Min = config.Distance.min;
			lODSettings.Distance.Max = config.Distance.max;
			lODSettings.Detail.Min = config.Detail.min;
			lODSettings.Detail.Max = config.Detail.max;
			lODSettings.Density.Min = config.Density.min;
			lODSettings.Density.Max = config.Density.max;
			lODSettings.Width.Min = config.Ticness.min;
			lODSettings.Width.Max = config.Ticness.max;
			hairSettings.ReStart();
		}
	}
}
