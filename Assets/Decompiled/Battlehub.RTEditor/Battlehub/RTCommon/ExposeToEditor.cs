using System;
using System.Collections.Generic;
using Battlehub.Utils;
using UnityEngine;

namespace Battlehub.RTCommon
{
	[DisallowMultipleComponent]
	public class ExposeToEditor : MonoBehaviour
	{
		public const string HierarchyRootTag = "HierarchyRoot";

		[SerializeField]
		[HideInInspector]
		private Collider[] m_colliders;

		private SpriteRenderer m_spriteRenderer;

		private MeshFilter m_filter;

		private SkinnedMeshRenderer m_skinned;

		private static readonly Bounds m_none;

		public ExposeToEditorUnityEvent Selected;

		public ExposeToEditorUnityEvent Unselected;

		public GameObject BoundsObject;

		public BoundsType BoundsType;

		public Bounds CustomBounds;

		public bool CanTransform = true;

		public bool CanInspect = true;

		public bool CanDuplicate = true;

		public bool CanDelete = true;

		public bool CanRename = true;

		public bool CanCreatePrefab = true;

		public bool ShowSelectionGizmo = true;

		[HideInInspector]
		[Obsolete]
		public bool CanSelect = true;

		[HideInInspector]
		public bool CanSnap = true;

		public bool AddColliders = true;

		[SerializeField]
		[HideInInspector]
		private bool m_markAsDestroyed;

		private BoundsType m_effectiveBoundsType;

		private Vector3 m_localEulerAngles;

		private bool m_initialized;

		private bool m_isPaused;

		private ExposeToEditor m_oldParent;

		private bool m_transformWasChanged;

		private Vector3 m_lastLocalPosition;

		private Quaternion m_lastLocalRotation;

		private Vector3 m_lastLocalScale;

		private Vector3 m_currentLocalPosition;

		private Quaternion m_currentLocalRotation;

		private Vector3 m_currentLocalScale;

		public Collider[] Colliders
		{
			get
			{
				return m_colliders;
			}
			set
			{
				m_colliders = value;
			}
		}

		public SpriteRenderer SpriteRenderer => m_spriteRenderer;

		public MeshFilter MeshFilter => m_filter;

		public SkinnedMeshRenderer SkinnedMeshRenderer => m_skinned;

		public bool MarkAsDestroyed
		{
			get
			{
				return m_markAsDestroyed;
			}
			set
			{
				if (m_markAsDestroyed != value)
				{
					SetMarkAsDestroyed(this, value);
					if (ExposeToEditor._MarkAsDestroyedChanging != null)
					{
						ExposeToEditor._MarkAsDestroyedChanging(this);
					}
					base.gameObject.hideFlags = (m_markAsDestroyed ? HideFlags.DontSave : HideFlags.None);
					base.gameObject.SetActive(!m_markAsDestroyed);
					if (ExposeToEditor._MarkAsDestroyedChanged != null)
					{
						ExposeToEditor._MarkAsDestroyedChanged(this);
					}
				}
			}
		}

		public BoundsType EffectiveBoundsType => m_effectiveBoundsType;

		public Bounds Bounds
		{
			get
			{
				if (m_effectiveBoundsType == BoundsType.Any)
				{
					if (m_filter != null && m_filter.sharedMesh != null)
					{
						return m_filter.sharedMesh.bounds;
					}
					if (m_skinned != null && m_skinned.sharedMesh != null)
					{
						return m_skinned.sharedMesh.bounds;
					}
					if (m_spriteRenderer != null)
					{
						return m_spriteRenderer.sprite.bounds;
					}
					if (BoundsObject != null && BoundsObject.transform is RectTransform)
					{
						return BoundsObject.transform.CalculateRelativeRectTransformBounds();
					}
					return CustomBounds;
				}
				if (m_effectiveBoundsType == BoundsType.Mesh)
				{
					if (m_filter != null && m_filter.sharedMesh != null)
					{
						return m_filter.sharedMesh.bounds;
					}
					return m_none;
				}
				if (m_effectiveBoundsType == BoundsType.SkinnedMesh)
				{
					if (m_skinned != null && m_skinned.sharedMesh != null)
					{
						return m_skinned.sharedMesh.bounds;
					}
				}
				else if (m_effectiveBoundsType == BoundsType.Sprite)
				{
					if (m_spriteRenderer != null)
					{
						return m_spriteRenderer.sprite.bounds;
					}
				}
				else if (m_effectiveBoundsType == BoundsType.RectTransform)
				{
					if (BoundsObject != null && BoundsObject.transform is RectTransform)
					{
						return BoundsObject.transform.CalculateRelativeRectTransformBounds();
					}
				}
				else if (m_effectiveBoundsType == BoundsType.Custom)
				{
					return CustomBounds;
				}
				return m_none;
			}
		}

		public Vector3 LocalPosition
		{
			get
			{
				return base.transform.localPosition;
			}
			set
			{
				base.transform.localPosition = value;
			}
		}

		public Vector3 LocalScale
		{
			get
			{
				return base.transform.localScale;
			}
			set
			{
				base.transform.localScale = value;
			}
		}

		public Vector3 LocalEuler
		{
			get
			{
				if (base.transform.localRotation != Quaternion.Euler(m_localEulerAngles))
				{
					m_localEulerAngles = base.transform.localEulerAngles;
				}
				return m_localEulerAngles;
			}
			set
			{
				if (m_localEulerAngles != value)
				{
					m_localEulerAngles = value;
					base.transform.localRotation = Quaternion.Euler(m_localEulerAngles);
				}
			}
		}

		public bool IsAwaked { get; private set; }

		public bool transformWasMoved => m_transformWasChanged;

		public static event ExposeToEditorEvent _Awaked;

		public static event ExposeToEditorEvent _Destroying;

		public static event ExposeToEditorEvent _Destroyed;

		public static event ExposeToEditorEvent _MarkAsDestroyedChanging;

		public static event ExposeToEditorEvent _MarkAsDestroyedChanged;

		public static event ExposeToEditorEvent _NameChanged;

		public static event ExposeToEditorEvent _TransformChanged;

		public static event ExposeToEditorEvent _Started;

		public static event ExposeToEditorEvent _Enabled;

		public static event ExposeToEditorEvent _Disabled;

		public static event ExposeToEditorChangeEvent<ExposeToEditor> _ParentChanged;

		public static event ExposeToEditorEvent<Component> _ComponentAdded;

		public static event ExposeToEditorEvent<Component, bool> _ReloadComponentEditor;

		public event ExposeToEditorEvent transformMoved;

		private void SetMarkAsDestroyed(ExposeToEditor obj, bool value)
		{
			obj.m_markAsDestroyed = value;
			foreach (ExposeToEditor child in obj.GetChildren(includeDestroyed: true))
			{
				SetMarkAsDestroyed(child, value);
			}
		}

		public void Init()
		{
			if (!m_initialized)
			{
				if (BoundsObject == null)
				{
					BoundsObject = base.gameObject;
				}
				m_initialized = true;
			}
		}

		private void Awake()
		{
			Init();
			IsAwaked = true;
			m_effectiveBoundsType = BoundsType;
			m_filter = BoundsObject.GetComponent<MeshFilter>();
			m_skinned = BoundsObject.GetComponent<SkinnedMeshRenderer>();
			if (m_filter == null && m_skinned == null)
			{
				m_spriteRenderer = BoundsObject.GetComponent<SpriteRenderer>();
			}
			bool flag = (base.hideFlags & HideFlags.HideInHierarchy) == 0;
			if (flag && base.transform.parent != null && base.transform.parent.GetComponent<ExposeToEditor>() == null && base.transform.parent.tag != "HierarchyRoot")
			{
				flag = false;
				Debug.LogWarning(base.gameObject.name + ": parent GameObject is not exposed to editor");
			}
			if (flag && ExposeToEditor._Awaked != null)
			{
				ExposeToEditor._Awaked(this);
			}
		}

		private void OnEnable()
		{
			if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._Enabled != null)
			{
				ExposeToEditor._Enabled(this);
			}
		}

		private void OnDisable()
		{
			if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._Disabled != null)
			{
				ExposeToEditor._Disabled(this);
			}
		}

		private void OnDestroy()
		{
			if (!m_isPaused)
			{
				if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._Destroying != null)
				{
					ExposeToEditor._Destroying(this);
				}
				if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._Destroyed != null)
				{
					ExposeToEditor._Destroyed(this);
				}
			}
		}

		private void OnApplicationQuit()
		{
			m_isPaused = true;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!Application.isEditor)
			{
				m_isPaused = !hasFocus;
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			m_isPaused = pauseStatus;
		}

		private void OnBeforeTransformParentChanged()
		{
			m_oldParent = GetParent();
		}

		private void OnTransformParentChanged()
		{
			ExposeToEditor parent = GetParent();
			if (m_oldParent != parent && ExposeToEditor._ParentChanged != null)
			{
				ExposeToEditor._ParentChanged(this, m_oldParent, parent);
			}
			m_oldParent = null;
		}

		public void SetName(string name, bool ignoreHideFlags = false)
		{
			if (base.gameObject.name != name)
			{
				base.gameObject.name = name;
				if (((base.hideFlags & HideFlags.HideInHierarchy) == 0 || ignoreHideFlags) && ExposeToEditor._NameChanged != null)
				{
					ExposeToEditor._NameChanged(this);
				}
			}
		}

		public Component AddComponent(Type type)
		{
			Component component = base.gameObject.AddComponent(type);
			if (ExposeToEditor._ComponentAdded != null)
			{
				ExposeToEditor._ComponentAdded(this, component);
			}
			return component;
		}

		public void ReloadComponentEditor(Component component, bool force)
		{
			if (ExposeToEditor._ReloadComponentEditor != null)
			{
				ExposeToEditor._ReloadComponentEditor(this, component, force);
			}
		}

		public ExposeToEditor NextSibling(List<GameObject> rootGameObjects)
		{
			int siblingIndex = base.transform.GetSiblingIndex();
			Transform parent = base.transform.parent;
			if (parent == null)
			{
				for (int i = siblingIndex + 1; i < rootGameObjects.Count; i++)
				{
					if (rootGameObjects[i] != null)
					{
						ExposeToEditor component = rootGameObjects[i].transform.GetComponent<ExposeToEditor>();
						if (component != null && !component.MarkAsDestroyed)
						{
							return component;
						}
					}
				}
			}
			else
			{
				int childCount = parent.childCount;
				for (int j = siblingIndex + 1; j < childCount; j++)
				{
					ExposeToEditor component2 = parent.GetChild(j).GetComponent<ExposeToEditor>();
					if (component2 != null && !component2.MarkAsDestroyed)
					{
						return component2;
					}
				}
			}
			return null;
		}

		public ExposeToEditor GetParent()
		{
			if (base.transform.parent != null)
			{
				ExposeToEditor component = base.transform.parent.GetComponent<ExposeToEditor>();
				if (component != null && !component.MarkAsDestroyed)
				{
					return component;
				}
			}
			return null;
		}

		public List<ExposeToEditor> GetChildren(bool includeDestroyed = false)
		{
			List<ExposeToEditor> list = new List<ExposeToEditor>();
			foreach (Transform item in base.transform)
			{
				ExposeToEditor component = item.GetComponent<ExposeToEditor>();
				if (component != null && (includeDestroyed || !component.MarkAsDestroyed))
				{
					list.Add(component);
				}
			}
			return list;
		}

		public bool HasChildren(bool includeDestroyed = false)
		{
			foreach (Transform item in base.transform)
			{
				ExposeToEditor component = item.GetComponent<ExposeToEditor>();
				if (component != null && (includeDestroyed || !component.MarkAsDestroyed))
				{
					return true;
				}
			}
			return false;
		}

		public Bounds CalculateBounds(float minBoundsSize = 0.1f)
		{
			Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
			Vector3 localScale = base.gameObject.transform.localScale;
			base.gameObject.transform.localScale = Vector3.one;
			if (componentsInChildren.Length == 0)
			{
				return new Bounds(base.transform.position, Vector2.one * minBoundsSize);
			}
			Bounds bounds = componentsInChildren[0].bounds;
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				bounds.Encapsulate(renderer.bounds);
			}
			base.gameObject.transform.localScale = localScale;
			return bounds;
		}

		private void Start()
		{
			if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._Started != null)
			{
				ExposeToEditor._Started(this);
			}
			m_lastLocalPosition = base.transform.localPosition;
			m_lastLocalRotation = base.transform.localRotation;
			m_lastLocalScale = base.transform.localScale;
		}

		private void Update()
		{
			if (ExposeToEditor._TransformChanged != null && base.transform.hasChanged)
			{
				base.transform.hasChanged = false;
				if ((base.hideFlags & HideFlags.HideInHierarchy) == 0 && ExposeToEditor._TransformChanged != null)
				{
					ExposeToEditor._TransformChanged(this);
				}
			}
			m_currentLocalPosition = base.transform.localPosition;
			m_currentLocalRotation = base.transform.localRotation;
			m_currentLocalScale = base.transform.localScale;
			try
			{
				if (!AlmostEqual(m_currentLocalRotation, m_lastLocalRotation) || !AlmostEqual(m_currentLocalPosition, m_lastLocalPosition) || !AlmostEqual(m_currentLocalScale, m_lastLocalScale))
				{
					m_transformWasChanged = true;
				}
				else
				{
					m_transformWasChanged = false;
				}
				if (m_transformWasChanged)
				{
					this.transformMoved?.Invoke(this);
				}
			}
			finally
			{
				m_lastLocalPosition = m_currentLocalPosition;
				m_lastLocalRotation = m_currentLocalRotation;
				m_lastLocalScale = m_currentLocalScale;
			}
		}

		public void CalcularWeigthDeMovimiento(out float traslacionWeigth, out float rotacionWeigth)
		{
			if (!m_transformWasChanged)
			{
				throw new InvalidOperationException("No se puede llamar este metodo si no ha cambiado el transform");
			}
			float value = Vector3.Angle(m_lastLocalPosition, m_currentLocalPosition);
			float value2 = Quaternion.Angle(m_lastLocalRotation, m_currentLocalRotation);
			traslacionWeigth = Mathf.InverseLerp(0f, 180f, value);
			rotacionWeigth = Mathf.InverseLerp(0f, 180f, value2);
		}

		public static bool AlmostEqual(Vector3 v1, Vector3 v2, float precision = 0.0001f)
		{
			float num = v1.x - v2.x;
			if (((num < 0f) ? (num * -1f) : num) > precision)
			{
				return false;
			}
			float num2 = v1.y - v2.y;
			if (((num2 < 0f) ? (num2 * -1f) : num2) > precision)
			{
				return false;
			}
			float num3 = v1.z - v2.z;
			if (((num3 < 0f) ? (num3 * -1f) : num3) > precision)
			{
				return false;
			}
			return true;
		}

		public static bool AlmostEqual(Quaternion v1, Quaternion v2, float precision = 0.0001f)
		{
			float num = v1.x - v2.x;
			float num2 = v1.y - v2.y;
			float num3 = v1.z - v2.z;
			float num4 = v1.w - v2.w;
			if (((num < 0f) ? (num * -1f) : num) > precision)
			{
				return false;
			}
			if (((num2 < 0f) ? (num2 * -1f) : num2) > precision)
			{
				return false;
			}
			if (((num3 < 0f) ? (num3 * -1f) : num3) > precision)
			{
				return false;
			}
			if (((num4 < 0f) ? (num4 * -1f) : num4) > precision)
			{
				return false;
			}
			return true;
		}
	}
}
