using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.Base.Bones.Runtime.V2.Systemas;
using Assets.Scripts.MeshCalcules;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class Skin : AplicableBehaviour, ISkinEvents
	{
		[Serializable]
		public class InitConfig
		{
			public bool isMainSkin;

			public bool isExtraMainSkin;

			public bool cloneMaterials;
		}

		[ReadOnlyUI]
		[SerializeField]
		private float m_materialZOffset;

		[ReadOnlyUI]
		[SerializeField]
		private LocalSystemSkinAndShapeTransformToTriangleSurface m_TriangleAttachmentSystem;

		private SimplePoolDeComponentesHijos<PedidoDePhyscisBakeDeSkin> m_poolDePedidos;

		private Transform m_rootParaPedidos;

		private Dictionary<int, PedidoDePhyscisBakeDeSkin> m_pedidosPorFrameID = new Dictionary<int, PedidoDePhyscisBakeDeSkin>();

		private bool m_CookingIsInit;

		[ReadOnlyUI]
		private InitConfig m_InitConfig = new InitConfig();

		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		[ReadOnlyUI]
		[SerializeField]
		private ArmatureSkins m_owner;

		private List<Material> m_cloned;

		public float materialZOffset => m_materialZOffset;

		public bool isTriangleAttachmentSystemInitiated
		{
			get
			{
				if (m_TriangleAttachmentSystem != null)
				{
					return m_TriangleAttachmentSystem.initiated;
				}
				return false;
			}
		}

		public LocalSystemSkinAndShapeTransformToTriangleSurface triangleAttachmentSystem => m_TriangleAttachmentSystem;

		protected virtual bool cookAfterPhysics => true;

		public bool isCookable => skinnedMeshRenderer != null;

		public virtual bool skinMeshIsHidden => false;

		public int? overrideLayer { get; set; }

		public InitConfig initConfig => m_InitConfig;

		public bool hidden => !base.enabled;

		public bool skinIsAdded => m_owner != null;

		public new string name
		{
			get
			{
				return base.name;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		public SkinnedMeshRenderer skinnedMeshRenderer => m_SkinnedMeshRenderer;

		public ArmatureSkins owner => m_owner;

		public virtual bool isDebug => m_owner?.isDebug == true;

		public virtual bool corregirLayer { get; set; } = true;

		public virtual bool corregirRootBone { get; set; } = true;

		public virtual bool cambiarBonesReferences { get; set; } = true;

		public event Action<Skin> skinAdded;

		public event Action<Skin> skinRemoved;

		private void StartTriangleAttachmentSystem()
		{
			if (!isTriangleAttachmentSystemInitiated && CheckIfIsTriangleAttachable())
			{
				StartCoroutine(InitTriangleAttachmentSystem());
			}
		}

		private void EnableTriangleAttachmentSystem()
		{
			if (m_TriangleAttachmentSystem != null && !m_TriangleAttachmentSystem.enabled)
			{
				m_TriangleAttachmentSystem.enabled = true;
			}
		}

		private void DisableTriangleAttachmentSystem()
		{
			if (m_TriangleAttachmentSystem != null && m_TriangleAttachmentSystem.enabled)
			{
				m_TriangleAttachmentSystem.enabled = false;
			}
		}

		private void DestroyTriangleAttachmentSystem()
		{
			if ((bool)m_TriangleAttachmentSystem)
			{
				UnityEngine.Object.Destroy(m_TriangleAttachmentSystem);
			}
		}

		public bool CheckIfIsTriangleAttachable()
		{
			if (isTriangleAttachmentSystemInitiated)
			{
				return true;
			}
			IShapeKeys component3;
			if (!TryGetComponent<ISkinIgnoreAttachments>(out var _) && TryGetComponent<IWorkingMesh>(out var _))
			{
				return TryGetComponent<IShapeKeys>(out component3);
			}
			return false;
		}

		public IEnumerator InitTriangleAttachmentSystem()
		{
			if (isTriangleAttachmentSystemInitiated || !CheckIfIsTriangleAttachable())
			{
				yield break;
			}
			if (m_TriangleAttachmentSystem == null)
			{
				m_TriangleAttachmentSystem = base.gameObject.AddComponent<LocalSystemSkinAndShapeTransformToTriangleSurface>();
				m_TriangleAttachmentSystem.updateScale = false;
				SystemaConUsuariosStandaloneScheduler systemaConUsuariosStandaloneScheduler = base.gameObject.AddComponent<SystemaConUsuariosStandaloneScheduler>();
				systemaConUsuariosStandaloneScheduler.doScheduleEvent = GlobalUpdater.UpdateType.meshGeneralModsUpdate1;
				systemaConUsuariosStandaloneScheduler.doScheduleEventPass = 1;
				systemaConUsuariosStandaloneScheduler.doCompleteEvent = GlobalUpdater.UpdateType.meshUpdate2;
				systemaConUsuariosStandaloneScheduler.doCompleteEventPass = 1;
			}
			while (!m_TriangleAttachmentSystem.initiated)
			{
				yield return null;
			}
			int nameID = Shader.PropertyToID("_HeightOffset");
			float a = 0f;
			for (int i = 0; i < m_SkinnedMeshRenderer.sharedMaterials.Length; i++)
			{
				Material material = m_SkinnedMeshRenderer.sharedMaterials[i];
				if (material.HasFloat(nameID))
				{
					float b = material.GetFloat(nameID) * 0.01f * 1.01f;
					a = Mathf.Max(a, b);
				}
			}
			m_materialZOffset = a;
		}

		private void StartCooking()
		{
		}

		private void InitCooking()
		{
			m_rootParaPedidos = base.transform.CreateChild("Pedidos De Bake Collider");
			m_poolDePedidos = new SimplePoolDeComponentesHijos<PedidoDePhyscisBakeDeSkin>(m_rootParaPedidos, delegate(PedidoDePhyscisBakeDeSkin p)
			{
				p.Init(this, cookAfterPhysics);
			}, null);
			m_CookingIsInit = true;
		}

		public void Cook(PedidoDePhyscisBakeDeSkin.IUser user, bool gpu, object extradata)
		{
			if (!m_CookingIsInit)
			{
				InitCooking();
			}
			if (!m_pedidosPorFrameID.TryGetValue(Time.frameCount, out var value))
			{
				value = m_poolDePedidos.GetItem();
				value.gameObject.SetActive(value: true);
				m_pedidosPorFrameID.Add(Time.frameCount, value);
			}
			value.Cook(user, gpu, extradata);
		}

		public PedidoDePhyscisBakeDeSkin GetStandAlonePedido()
		{
			PedidoDePhyscisBakeDeSkin item = m_poolDePedidos.GetItem();
			item.gameObject.SetActive(value: true);
			return item;
		}

		internal void OnCooked(PedidoDePhyscisBakeDeSkin pedido)
		{
			m_pedidosPorFrameID.Remove(pedido.id);
			m_poolDePedidos.ReturnItem(pedido);
		}

		private void DestroyCooking()
		{
			m_poolDePedidos?.Destroy();
			if (m_pedidosPorFrameID.Count > 0)
			{
				foreach (KeyValuePair<int, PedidoDePhyscisBakeDeSkin> item in m_pedidosPorFrameID)
				{
					UnityEngine.Object.Destroy(item.Value);
				}
			}
			if ((bool)m_rootParaPedidos)
			{
				UnityEngine.Object.Destroy(m_rootParaPedidos.gameObject);
			}
		}

		protected sealed override void OnAplicar5()
		{
			base.OnAplicar5();
			Cook(null, gpu: false, null);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Crear Pedido De Bake Physics",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar4()
		{
			base.OnAplicar4();
			Cook(null, gpu: true, null);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Crear Pedido De GPU Bake Physics",
				editorTimeVisible = false
			};
		}

		public static T AddSkin<T, Y>(SkinnedMeshRenderer render, Y owner, SkinConfig config, bool changeTransform, bool skinEsRendererParent) where T : Skin where Y : ArmatureSkins
		{
			return owner.AddSkin<T, T>(render, config, changeTransform, skinEsRendererParent);
		}

		public static T AddSkin<T, Y>(Transform skinTransform, Y owner, bool cloneMaterials, bool changeTransform) where T : Skin where Y : ArmatureSkins
		{
			return owner.AddSkin<T, T>(skinTransform, cloneMaterials, changeTransform);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SkinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
			base.name = base.name.Replace("(Clone)", "");
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_owner != null)
			{
				m_owner.ShowSkin(this);
			}
			EnableTriangleAttachmentSystem();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			StartCooking();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_owner != null && !quitting)
			{
				m_owner.HideSkin(this);
			}
			if (!quitting)
			{
				DisableTriangleAttachmentSystem();
			}
		}

		private void OnAddedInternal(ArmatureSkins owner)
		{
			if (m_owner != null)
			{
				throw new InvalidOperationException();
			}
			m_owner = owner;
			ConfigSkinOnAdded(m_InitConfig.isMainSkin, m_InitConfig.isExtraMainSkin, m_InitConfig.cloneMaterials);
			StartTriangleAttachmentSystem();
		}

		protected void ConfigSkinOnAdded(bool isMainSkin, bool isExtraMainSkin, bool cloneMaterials)
		{
			if (!isMainSkin)
			{
				if (corregirLayer)
				{
					SetLayer(base.gameObject, overrideLayer);
				}
				if (corregirRootBone)
				{
					CorregirRootBone(m_owner, skinnedMeshRenderer);
				}
				if (cambiarBonesReferences)
				{
					CambiarBonesReferences(m_owner, skinnedMeshRenderer);
				}
				if (cloneMaterials)
				{
					CloneMaterials(null);
				}
			}
			else
			{
				if (isExtraMainSkin)
				{
					if (corregirRootBone)
					{
						CorregirRootBone(m_owner, skinnedMeshRenderer);
					}
					if (cambiarBonesReferences)
					{
						CambiarBonesReferences(m_owner, skinnedMeshRenderer);
					}
				}
				MapaSingletonDeFemaleMainSkinsConfig.MainSkinConfig mainSkinConfig = MapaSingleton<MapaSingletonDeFemaleMainSkinsConfig>.instance.mainSkins.FirstOrDefault((MapaSingletonDeFemaleMainSkinsConfig.MainSkinConfig ms) => ms.ObtenerSkinName() == m_SkinnedMeshRenderer.name);
				if (mainSkinConfig != null && mainSkinConfig.layerConfig.overrideLayer)
				{
					overrideLayer = mainSkinConfig.layerConfig.overridingLayer;
				}
				SetLayer(base.gameObject, overrideLayer);
				if (cloneMaterials)
				{
					CloneMaterials(mainSkinConfig);
				}
			}
			if (m_SkinnedMeshRenderer != null)
			{
				m_SkinnedMeshRenderer.localBounds = new Bounds(Vector3.zero, Vector3.one * m_owner.character.defaultEstatura * 1.5f);
			}
		}

		private static void SetLayer(GameObject target, int? overrideLayer)
		{
			if (!overrideLayer.HasValue)
			{
				target.transform.ExecDeepChild(delegate(Transform t)
				{
					t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.skinsRenders;
				});
			}
			else
			{
				target.transform.ExecDeepChild(delegate(Transform t)
				{
					t.gameObject.layer = overrideLayer.Value;
				});
			}
		}

		protected void CloneMaterialsSimple()
		{
			if (m_cloned != null)
			{
				throw new InvalidOperationException();
			}
			m_cloned = new List<Material>();
			if ((bool)m_SkinnedMeshRenderer)
			{
				List<Material> collection = m_SkinnedMeshRenderer.materials.ToList();
				m_cloned.AddRange(collection);
			}
		}

		protected void CloneMaterials(MapaSingletonDeFemaleMainSkinsConfig.MainSkinConfig mainSkin)
		{
			if (m_cloned != null)
			{
				throw new InvalidOperationException();
			}
			m_cloned = new List<Material>();
			if (!m_SkinnedMeshRenderer)
			{
				return;
			}
			List<Material> list = m_SkinnedMeshRenderer.materials.ToList();
			m_cloned.AddRange(list);
			if (mainSkin == null || !mainSkin.usarTessellation)
			{
				return;
			}
			MapaSingletonDeFemaleMateriales instance = MapaSingleton<MapaSingletonDeFemaleMateriales>.instance;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				Material material = list[num];
				foreach (string item in mainSkin.ignorarTessellationEn)
				{
					string value = instance.ObtenerValorDeField(item);
					if (material.name.StartsWith(value, StringComparison.Ordinal))
					{
						list.RemoveAt(num);
						break;
					}
				}
			}
			MaterialFieldsDeTessellationIDs materialFieldsDeTessellationIDs = new MaterialFieldsDeTessellationIDs();
			materialFieldsDeTessellationIDs.Load(Singleton<MaterialesFieldsNombres>.instance.Obtener()?.tessellation);
			ConfiguracionGeneralDeGraficos.TesselationConfig skinsTesselationConfig = Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.skinsTesselationConfig;
			for (int i = 0; i < list.Count; i++)
			{
				Material mat = list[i];
				if (Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.usarTesselation)
				{
					TessellationDeMaterial.Set(mat, materialFieldsDeTessellationIDs, skinsTesselationConfig.amount, skinsTesselationConfig.phongSmoothing, skinsTesselationConfig.minCameraDistance, skinsTesselationConfig.maxCameraDistance);
				}
				else
				{
					TessellationDeMaterial.TurnOff(mat, materialFieldsDeTessellationIDs);
				}
			}
		}

		protected virtual void OnRemoved()
		{
			m_owner = null;
			throw new NotImplementedException();
		}

		public virtual bool IsTouchedBy(ICharacter character)
		{
			return false;
		}

		public static void CambiarBonesReferences(ArmatureSkins owner, SkinnedMeshRenderer skinnedMeshRenderer, Func<Transform, bool> boneIsValidDelegate = null)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			if (skinnedMeshRenderer == null)
			{
				return;
			}
			bool flag = boneIsValidDelegate != null;
			try
			{
				IDictionary<string, Transform> mainBones = owner.mainBones;
				List<Transform> list = new List<Transform>(skinnedMeshRenderer.bones);
				for (int i = 0; i < list.Count; i++)
				{
					Transform transform = list[i];
					if (!flag || boneIsValidDelegate(transform))
					{
						string key = transform.name;
						if (mainBones.TryGetValue(key, out var value))
						{
							list[i] = value;
						}
					}
				}
				skinnedMeshRenderer.bones = list.ToArray();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("error al intercambiar bones de skin", skinnedMeshRenderer);
				throw ex;
			}
		}

		public static void MountToSkeleton(GameObject target, Transform armature)
		{
			SkinnedMeshRenderer[] componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			Dictionary<string, Transform> dictionary = armature.GetComponentsInChildren<Transform>().ToDictionary((Transform t) => t.name);
			SkinnedMeshRenderer[] array = componentsInChildren;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
			{
				List<Transform> list = new List<Transform>(skinnedMeshRenderer.bones);
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					string key = list[num2].name;
					if (dictionary.TryGetValue(key, out var value))
					{
						list[num2] = value;
					}
				}
				skinnedMeshRenderer.bones = list.ToArray();
				if (dictionary.ContainsKey(skinnedMeshRenderer.rootBone.name))
				{
					skinnedMeshRenderer.rootBone = dictionary[skinnedMeshRenderer.rootBone.name];
				}
			}
		}

		private static void CorregirRootBone(ArmatureSkins owner, SkinnedMeshRenderer skinnedMeshRenderer)
		{
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.updateWhenOffscreen = true;
				if (skinnedMeshRenderer.rootBone == null || string.IsNullOrEmpty(skinnedMeshRenderer.rootBone.name))
				{
					skinnedMeshRenderer.rootBone = owner.animator.GetBoneTransform(HumanBodyBones.Hips);
				}
				else if (owner.mainBones.ContainsKey(skinnedMeshRenderer.rootBone.name))
				{
					skinnedMeshRenderer.rootBone = owner.mainBones[skinnedMeshRenderer.rootBone.name];
				}
				else if (owner.rootBone.name == skinnedMeshRenderer.rootBone.name)
				{
					skinnedMeshRenderer.rootBone = owner.rootBone;
				}
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_cloned != null)
			{
				foreach (Material item in m_cloned)
				{
					if ((bool)item)
					{
						UnityEngine.Object.Destroy(item);
					}
				}
			}
			DestroyCooking();
			if (!quitting)
			{
				DestroyTriangleAttachmentSystem();
			}
		}

		void ISkinEvents.Adding(ArmatureSkins owner)
		{
			Adding(owner);
			OnAddedInternal(owner);
		}

		void ISkinEvents.Added(ArmatureSkins owner)
		{
			Added(owner);
			this.skinAdded?.Invoke(this);
		}

		void ISkinEvents.Removing(ArmatureSkins owner)
		{
			Removing(owner);
		}

		void ISkinEvents.Removed(ArmatureSkins owner)
		{
			Removed(owner);
			this.skinRemoved?.Invoke(this);
			m_owner = null;
		}

		protected virtual void Adding(ArmatureSkins owner)
		{
		}

		protected virtual void Added(ArmatureSkins owner)
		{
		}

		protected virtual void Removing(ArmatureSkins owner)
		{
		}

		protected virtual void Removed(ArmatureSkins owner)
		{
		}
	}
}
