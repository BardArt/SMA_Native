using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class ArmatureSkins : AplicableBehaviour
	{
		private Animator m_Animator;

		[SerializeField]
		private List<SkinnedMeshRenderer> m_ignoreRenders;

		[SerializeField]
		private List<GameObject> m_toMountAtStart;

		[ReadOnlyUI]
		[SerializeField]
		private List<Skin> m_addedAtStart;

		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_addedAtStartMaterials;

		[ReadOnlyUI]
		[SerializeField]
		protected List<Skin> m_MainSkins;

		[ReadOnlyUI]
		[SerializeField]
		protected Skin m_MainSkin;

		[ReadOnlyUI]
		[SerializeField]
		protected List<SkinnedMeshRenderer> m_MainSkinsRenders;

		private Dictionary<string, Skin> m_MainSkinsDic;

		private Dictionary<string, Transform> m_MainBones = new Dictionary<string, Transform>();

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_RootBone;

		private Matrix4x4 m_RootBoneInitialOffset;

		private ICharacter m_Character;

		private ICharacterRoot m_CharacterRoot;

		public bool isDebug;

		private List<Skin> m_AddedSkins = new List<Skin>();

		private HashSet<SkinnedMeshRenderer> m_AddedSkinsRenders = new HashSet<SkinnedMeshRenderer>();

		private HashSet<string> m_AddedSkinsNames = new HashSet<string>();

		[Obsolete("reemplazar con un objeto global, elcual tiene una lista de MapaCorrectorDeSkinBoneRoot")]
		public MapaCorrectorDeSkinBoneRoot mapaCorrectorDeSkinBoneRoot => null;

		public IReadOnlyList<SkinnedMeshRenderer> mainSkinsRenderers => m_MainSkinsRenders;

		public IDictionary<string, Transform> mainBones => m_MainBones;

		public Transform rootBone => m_RootBone;

		public Matrix4x4 rootBoneInitialOffset => m_RootBoneInitialOffset;

		public Matrix4x4 currentRootBoneOffset => base.transform.worldToLocalMatrix * m_RootBone.localToWorldMatrix;

		public ICharacter character => m_Character;

		public IList<Skin> mainSkins => m_MainSkins;

		public virtual Skin mainSkin => null;

		public Animator animator
		{
			get
			{
				if (m_Animator == null)
				{
					m_Animator = GetComponentInChildren<Animator>();
				}
				return m_Animator;
			}
		}

		public IReadOnlyList<Skin> addedSkins => m_AddedSkins;

		public bool areMainSkinsVisible
		{
			get
			{
				for (int i = 0; i < m_MainSkins.Count; i++)
				{
					Skin skin = m_MainSkins[i];
					if ((bool)skin.skinnedMeshRenderer && skin.skinnedMeshRenderer.isVisible)
					{
						return true;
					}
				}
				return false;
			}
		}

		public event Action<object> mainSkinsAdded;

		public event Action<ArmatureSkins, Skin> skinAdded;

		public event Action<ArmatureSkins, Skin> skinRemoved;

		public event Action<ArmatureSkins, Skin> skinHidden;

		public event Action<ArmatureSkins, Skin> skinShowed;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_Character = GetComponent<ICharacter>();
			m_CharacterRoot = GetComponentInParent<ICharacterRoot>();
			if (m_CharacterRoot == null)
			{
				throw new ArgumentNullException("m_CharacterRoot", "m_CharacterRoot null reference.");
			}
			List<SkinnedMeshRenderer> first = ObtenerMainRenderers();
			first = first.Except(m_ignoreRenders).ToList();
			if (first.Count == 0)
			{
				Debug.LogWarning("Char: " + base.name + ", no posee ningun Main Skin.", base.gameObject);
			}
			StartMainBones(first);
			StartMainSkins(first);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_addedAtStart = new List<Skin>();
			SkinConfig nothing = SkinConfig.nothing;
			nothing.copiaShapesDe.Add(MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			for (int i = 0; i < m_toMountAtStart.Count; i++)
			{
				SkinnedMeshRenderer[] componentsInChildren = m_toMountAtStart[i].GetComponentsInChildren<SkinnedMeshRenderer>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = UnityEngine.Object.Instantiate(componentsInChildren[j]);
					int layer = skinnedMeshRenderer.gameObject.layer;
					Skin skin = AddSkin<Skin, Skin>(skinnedMeshRenderer, nothing, changeTransform: true, skinEsRendererParent: false);
					skin.gameObject.layer = layer;
					m_addedAtStart.Add(skin);
					m_addedAtStartMaterials.AddRange(skinnedMeshRenderer.materials);
				}
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			for (int i = 0; i < m_addedAtStart.Count; i++)
			{
				if (m_addedAtStart[i]?.gameObject != null)
				{
					UnityEngine.Object.Destroy(m_addedAtStart[i].gameObject);
				}
			}
			for (int j = 0; j < m_addedAtStartMaterials.Count; j++)
			{
				if (m_addedAtStartMaterials[j] != null)
				{
					UnityEngine.Object.Destroy(m_addedAtStartMaterials[j]);
				}
			}
		}

		protected virtual void StartMainSkins(List<SkinnedMeshRenderer> mains)
		{
			StartMainSkins<Skin, ArmatureSkins>(this, mains);
		}

		protected virtual List<SkinnedMeshRenderer> ObtenerMainRenderers()
		{
			return animator.GetComponentsInChildren<SkinnedMeshRenderer>().ToList();
		}

		protected virtual bool EsExtraMainSkin(SkinnedMeshRenderer mainSkin)
		{
			return false;
		}

		protected virtual void StartMainSkins<T, Y>(Y owner, List<SkinnedMeshRenderer> mains) where T : Skin where Y : ArmatureSkins
		{
			IEnumerable<SkinnedMeshRenderer> enumerable = mains.Distinct();
			int capacity = enumerable.Count();
			m_MainSkins = new List<Skin>(capacity);
			m_MainSkinsDic = new Dictionary<string, Skin>(capacity);
			foreach (SkinnedMeshRenderer item in enumerable)
			{
				if (item.gameObject.activeInHierarchy)
				{
					T componentNotNull = item.transform.GetComponentNotNull<T>();
					componentNotNull.initConfig.isMainSkin = true;
					componentNotNull.initConfig.isExtraMainSkin = EsExtraMainSkin(item);
					componentNotNull.initConfig.cloneMaterials = true;
					OnMainSkinCreating(componentNotNull, item);
					((ISkinEvents)componentNotNull).Adding(this);
					m_MainSkins.Add(componentNotNull);
					if ((bool)componentNotNull.skinnedMeshRenderer)
					{
						m_MainSkinsRenders.Add(componentNotNull.skinnedMeshRenderer);
					}
					m_MainSkinsDic.Add(item.name, componentNotNull);
					((ISkinEvents)componentNotNull).Added(this);
					OnMainSkinCreated(componentNotNull, item);
				}
			}
			OnMainSkinsCreated(m_MainSkins, mains);
			this.mainSkinsAdded?.Invoke(this);
		}

		protected virtual void StartMainBones(List<SkinnedMeshRenderer> mains)
		{
			foreach (SkinnedMeshRenderer main in mains)
			{
				Transform[] bones = main.bones;
				foreach (Transform transform in bones)
				{
					if (transform.IsChildOf(animator.transform) && !m_MainBones.ContainsKey(transform.name))
					{
						m_MainBones.Add(transform.name, transform);
					}
				}
			}
			Transform boneTransform = animator.GetBoneTransform(HumanBodyBones.Hips);
			m_RootBone = boneTransform;
			while (m_RootBone.parent != animator.transform && m_RootBone.IsChildOf(animator.transform))
			{
				m_RootBone = m_RootBone.parent;
			}
			m_RootBoneInitialOffset = base.transform.worldToLocalMatrix * m_RootBone.localToWorldMatrix;
		}

		protected virtual void OnMainSkinCreating(Skin s, SkinnedMeshRenderer renderer)
		{
		}

		protected virtual void OnMainSkinCreated(Skin s, SkinnedMeshRenderer renderer)
		{
		}

		protected virtual void OnMainSkinsCreated(List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers)
		{
		}

		public virtual void ReIgnoreSkinSelfCollisions()
		{
		}

		public virtual void IgnoreSkinCollisionsVersus(Collider other, bool ignore = true)
		{
		}

		public virtual bool ContineCollider(Collider col)
		{
			return false;
		}

		public bool IsMain(Skin skin)
		{
			if (!m_MainSkinsDic.TryGetValue(skin.name, out var value))
			{
				return false;
			}
			return value == skin;
		}

		public bool RemoveSkin(Skin skin, bool destroy, bool unparent, bool hide = true)
		{
			unparent = unparent && !destroy;
			((ISkinEvents)skin).Removing(this);
			m_AddedSkinsRenders.Remove(skin.skinnedMeshRenderer);
			m_AddedSkins.Remove(skin);
			m_AddedSkinsNames.Remove(skin.name);
			if (unparent)
			{
				skin.transform.parent = null;
			}
			if (Application.isPlaying)
			{
				if (hide)
				{
					HideSkin(skin);
				}
				((ISkinEvents)skin).Removed(this);
				this.skinRemoved?.Invoke(this, skin);
				if (destroy)
				{
					UnityEngine.Object.Destroy(skin.gameObject);
				}
			}
			else
			{
				((ISkinEvents)skin).Removed(this);
				this.skinRemoved?.Invoke(this, skin);
				if (destroy)
				{
					UnityEngine.Object.DestroyImmediate(skin.gameObject);
				}
			}
			return true;
		}

		public void HideSkin(Skin skin)
		{
			if (skin.gameObject.activeInHierarchy && (skin.enabled || (skin.skinnedMeshRenderer.enabled && skin.skinnedMeshRenderer.enabled)))
			{
				if (skin.skinnedMeshRenderer != null)
				{
					skin.skinnedMeshRenderer.enabled = false;
				}
				skin.enabled = false;
				this.skinHidden?.Invoke(this, skin);
			}
		}

		public void ShowSkin(Skin skin)
		{
			if (!skin.enabled || (skin.skinnedMeshRenderer != null && !skin.skinnedMeshRenderer.enabled))
			{
				if (!skin.skinMeshIsHidden && skin.skinnedMeshRenderer != null)
				{
					skin.skinnedMeshRenderer.enabled = true;
				}
				skin.enabled = true;
				this.skinShowed?.Invoke(this, skin);
			}
		}

		public TSkinAbstract AddSkin<TSkinAbstract, TSkin>(Transform target, bool cloneMaterials, bool changeTransform, Action<TSkinAbstract> beforeAdded = null) where TSkinAbstract : Skin where TSkin : TSkinAbstract
		{
			if (!ExtendedMonoBehaviour.AlmostEqual(m_CharacterRoot.transform.lossyScale, Vector3.one, 0.01f))
			{
				Debug.LogError("Skins NO son compatibles con character root de scala cambiante", this);
			}
			if (changeTransform)
			{
				target.parent = animator.transform;
				target.localPosition = Vector3.zero;
				target.localRotation = Quaternion.identity;
				target.localScale = Vector3.one;
			}
			TSkinAbstract componentNotNull = target.GetComponentNotNull<TSkinAbstract, TSkin>();
			if (componentNotNull.skinIsAdded)
			{
				NotSupportedException ex = new NotSupportedException("skin: " + componentNotNull.name + ", ya fue añadida");
				Debug.LogException(ex, componentNotNull);
				throw ex;
			}
			if (m_AddedSkinsNames.Contains(componentNotNull.name))
			{
				NotSupportedException ex2 = new NotSupportedException("skin: " + componentNotNull.name + ", ya existe una skin con el mismo nombre");
				Debug.LogException(ex2, componentNotNull);
				throw ex2;
			}
			componentNotNull.initConfig.isMainSkin = (componentNotNull.initConfig.isExtraMainSkin = false);
			componentNotNull.initConfig.cloneMaterials = cloneMaterials;
			((ISkinEvents)componentNotNull).Adding(this);
			if (componentNotNull.skinnedMeshRenderer != null)
			{
				m_AddedSkinsRenders.Add(componentNotNull.skinnedMeshRenderer);
			}
			m_AddedSkins.Add(componentNotNull);
			m_AddedSkinsNames.Add(componentNotNull.name);
			beforeAdded?.Invoke(componentNotNull);
			((ISkinEvents)componentNotNull).Added(this);
			this.skinAdded?.Invoke(this, componentNotNull);
			return componentNotNull;
		}

		public TSkinAbstract AddSkin<TSkinAbstract>(Type skinType, SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig = null, Action<TSkinAbstract> beforeAdded = null, object extraData = null, Transform ownArmature = null) where TSkinAbstract : Skin
		{
			if (skinType == null)
			{
				throw new ArgumentNullException("skinType", "skinType null reference.");
			}
			if (!ExtendedMonoBehaviour.AlmostEqual(m_CharacterRoot.transform.lossyScale, Vector3.one, 0.01f))
			{
				Debug.LogError("Skins NO son compatibles con character root de scala cambiante", this);
			}
			if (m_AddedSkinsRenders.Contains(render))
			{
				throw new InvalidOperationException();
			}
			Transform transform = ((!skinEsRendererParent) ? render.transform : render.transform.parent);
			if (changeTransform)
			{
				transform.parent = animator.transform;
				transform.localPosition = Vector3.zero;
				transform.localRotation = Quaternion.identity;
				transform.localScale = Vector3.one;
			}
			bool flag = render.enabled;
			render.enabled = false;
			TSkinAbstract componentNotNull = transform.GetComponentNotNull<TSkinAbstract>(skinType);
			if (componentNotNull == null)
			{
				throw new ArgumentNullException("s", "s null reference.");
			}
			if (componentNotNull.skinIsAdded)
			{
				NotSupportedException ex = new NotSupportedException("skin: " + componentNotNull.name + ", ya fue añadida");
				Debug.LogException(ex, componentNotNull);
				throw ex;
			}
			if (m_AddedSkinsNames.Contains(componentNotNull.name))
			{
				NotSupportedException ex2 = new NotSupportedException("skin: " + componentNotNull.name + ", ya existe una skin con el mismo nombre");
				Debug.LogException(ex2, componentNotNull);
				throw ex2;
			}
			componentNotNull.initConfig.isMainSkin = (componentNotNull.initConfig.isExtraMainSkin = false);
			componentNotNull.initConfig.cloneMaterials = config.clonarMateriales;
			((ISkinEvents)componentNotNull).Adding(this);
			m_AddedSkinsRenders.Add(render);
			m_AddedSkins.Add(componentNotNull);
			m_AddedSkinsNames.Add(componentNotNull.name);
			SkinConfig.AñadirComponentesExtras(render, animator, config, charConfig, extraData, ownArmature);
			render.enabled = flag;
			beforeAdded?.Invoke(componentNotNull);
			((ISkinEvents)componentNotNull).Added(this);
			this.skinAdded?.Invoke(this, componentNotNull);
			return componentNotNull;
		}

		public TSkinAbstract AddSkin<TSkinAbstract, TSkin>(SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig = null, Action<TSkinAbstract> beforeAdded = null, object extraData = null) where TSkinAbstract : Skin where TSkin : TSkinAbstract
		{
			return AddSkin(typeof(TSkin), render, config, changeTransform, skinEsRendererParent, charConfig, beforeAdded, extraData);
		}
	}
}
