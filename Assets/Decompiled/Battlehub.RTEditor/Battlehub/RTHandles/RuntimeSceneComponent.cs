using System;
using System.Linq;
using Battlehub.RTCommon;
using Battlehub.Utils;
using UnityEngine;

namespace Battlehub.RTHandles
{
	public class RuntimeSceneComponent : RuntimeSelectionComponent, IRuntimeSceneComponent, IRuntimeSelectionComponent, IScenePivot
	{
		private class CalculateBoundsResult
		{
			public Bounds Bounds;

			public bool Initialized;
		}

		public Texture2D ViewTexture;

		public Texture2D MoveTexture;

		public Texture2D FreeMoveTexture;

		private Plane m_dragPlane;

		private Vector3 m_lastMousePosition;

		private bool m_lockInput;

		private IAnimationInfo m_focusAnimation;

		private Transform m_autoFocusTransform;

		[SerializeField]
		private SceneGizmo m_sceneGizmo;

		[SerializeField]
		private RectTransform m_sceneGizmoTransform;

		private bool m_isSceneGizmoEnabled = true;

		[SerializeField]
		private bool m_canPan = true;

		[SerializeField]
		private bool m_canZoom = true;

		[SerializeField]
		private bool m_changeOrthographicSizeOnly = true;

		[SerializeField]
		private bool m_canRotate = true;

		[SerializeField]
		private bool m_canFreeMove = true;

		[SerializeField]
		private float m_orbitDistance = 5f;

		[SerializeField]
		private float m_zoomSpeed = 5f;

		[SerializeField]
		private bool m_constantZoomSpeed;

		[SerializeField]
		private float m_freeMovementSmoothSpeed = 10f;

		[SerializeField]
		private float m_freeRotationSmoothSpeed = 10f;

		[SerializeField]
		private bool m_rotationInvertX;

		[SerializeField]
		private bool m_rotationInvertY;

		private Quaternion m_targetRotation;

		private Vector3 m_targetPosition;

		private Quaternion m_prevCamRotation;

		private Vector3 m_prevCamPosition;

		private bool m_isSceneGizmoOrientationChanging;

		public SceneGizmo SceneGizmo => m_sceneGizmo;

		public bool IsSceneGizmoEnabled
		{
			get
			{
				if (m_isSceneGizmoEnabled)
				{
					return m_sceneGizmo != null;
				}
				return false;
			}
			set
			{
				m_isSceneGizmoEnabled = value;
				if (m_sceneGizmo != null)
				{
					m_sceneGizmo.gameObject.SetActive(value);
				}
			}
		}

		public RectTransform SceneGizmoTransform => m_sceneGizmoTransform;

		public bool CanOrbit
		{
			get
			{
				return CanRotate;
			}
			set
			{
				CanRotate = value;
			}
		}

		public bool CanRotate
		{
			get
			{
				return m_canRotate;
			}
			set
			{
				m_canRotate = value;
			}
		}

		public bool CanZoom
		{
			get
			{
				return m_canZoom;
			}
			set
			{
				m_canZoom = value;
			}
		}

		public bool ChangeOrthographicSizeOnly
		{
			get
			{
				return m_changeOrthographicSizeOnly;
			}
			set
			{
				m_changeOrthographicSizeOnly = value;
			}
		}

		public bool CanPan
		{
			get
			{
				return m_canPan;
			}
			set
			{
				m_canPan = value;
			}
		}

		public bool CanFreeMove
		{
			get
			{
				return m_canFreeMove;
			}
			set
			{
				m_canFreeMove = value;
			}
		}

		public float FreeMovementSmoothSpeed
		{
			get
			{
				return m_freeMovementSmoothSpeed;
			}
			set
			{
				m_freeMovementSmoothSpeed = value;
			}
		}

		public float FreeRotationSmoothSpeed
		{
			get
			{
				return m_freeRotationSmoothSpeed;
			}
			set
			{
				m_freeRotationSmoothSpeed = value;
			}
		}

		public bool RotationInvertX
		{
			get
			{
				return m_rotationInvertX;
			}
			set
			{
				m_rotationInvertX = value;
			}
		}

		public bool RotationInvertY
		{
			get
			{
				return m_rotationInvertY;
			}
			set
			{
				m_rotationInvertY = value;
			}
		}

		public float ZoomSpeed
		{
			get
			{
				return m_zoomSpeed;
			}
			set
			{
				m_zoomSpeed = value;
			}
		}

		public bool ConstantZoomSpeed
		{
			get
			{
				return m_constantZoomSpeed;
			}
			set
			{
				m_constantZoomSpeed = value;
			}
		}

		public GameObject GameObject => base.gameObject;

		public override Vector3 Pivot
		{
			get
			{
				return base.Pivot;
			}
			set
			{
				base.Pivot = value;
				m_orbitDistance = (Pivot - m_targetPosition).magnitude;
			}
		}

		public override Vector3 CameraPosition
		{
			get
			{
				return base.CameraPosition;
			}
			set
			{
				base.CameraPosition = value;
				Transform transform = Window.Camera.transform;
				m_targetPosition = transform.position;
				m_targetRotation = transform.rotation;
				m_orbitDistance = (Pivot - m_targetPosition).magnitude;
			}
		}

		public override bool IsOrthographic
		{
			get
			{
				return base.IsOrthographic;
			}
			set
			{
				if (m_sceneGizmo != null)
				{
					if (m_sceneGizmo.IsOrthographic != value)
					{
						m_sceneGizmo.IsOrthographic = value;
					}
				}
				else
				{
					base.IsOrthographic = value;
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Window.IOCContainer.RegisterFallback((IRuntimeSceneComponent)this);
			if (Run.Instance == null)
			{
				GameObject obj = new GameObject("Run");
				obj.transform.SetParent(base.transform, worldPositionStays: false);
				obj.name = "Run";
				obj.AddComponent<Run>();
			}
			if (ViewTexture == null)
			{
				ViewTexture = Resources.Load<Texture2D>("RTH_Eye");
			}
			if (MoveTexture == null)
			{
				MoveTexture = Resources.Load<Texture2D>("RTH_Hand");
			}
			if (FreeMoveTexture == null)
			{
				FreeMoveTexture = Resources.Load<Texture2D>("RTH_FreeMove");
			}
			if (GetComponent<RuntimeSelectionInputBase>() == null)
			{
				base.gameObject.AddComponent<RuntimeSceneInput>();
			}
			if (m_sceneGizmo == null)
			{
				m_sceneGizmo = GetComponentInChildren<SceneGizmo>(includeInactive: true);
			}
			if (m_sceneGizmo != null)
			{
				if (m_sceneGizmo.Window == null)
				{
					m_sceneGizmo.Window = Window;
				}
				m_sceneGizmo.OrientationChanging.AddListener(OnSceneGizmoOrientationChanging);
				m_sceneGizmo.OrientationChanged.AddListener(OnSceneGizmoOrientationChanged);
				m_sceneGizmo.ProjectionChanged.AddListener(OnSceneGizmoProjectionChanged);
				m_sceneGizmo.Pivot = base.PivotTransform;
				if (!IsSceneGizmoEnabled)
				{
					m_sceneGizmo.gameObject.SetActive(value: false);
				}
			}
			Transform transform = Window.Camera.transform;
			transform.LookAt(Pivot);
			m_targetRotation = transform.rotation;
			m_targetPosition = transform.position;
			m_orbitDistance = (Pivot - m_targetPosition).magnitude;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			Window.IOCContainer.UnregisterFallback((IRuntimeSceneComponent)this);
			if (m_sceneGizmo != null)
			{
				m_sceneGizmo.OrientationChanging.RemoveListener(OnSceneGizmoOrientationChanging);
				m_sceneGizmo.OrientationChanged.RemoveListener(OnSceneGizmoOrientationChanged);
				m_sceneGizmo.ProjectionChanged.RemoveListener(OnSceneGizmoProjectionChanged);
			}
		}

		protected virtual void Update()
		{
			if (base.Editor.Tools.AutoFocus && !(base.Editor.Tools.ActiveTool != null) && !(m_autoFocusTransform == null) && !(m_autoFocusTransform.position == Pivot) && (m_focusAnimation == null || !m_focusAnimation.InProgress) && !m_lockInput)
			{
				Vector3 vector = m_autoFocusTransform.position - SecondaryPivot;
				Window.Camera.transform.position += vector;
				base.PivotTransform.position += vector;
				base.SecondaryPivotTransform.position += vector;
			}
			if (!(base.Grid != null))
			{
				return;
			}
			if (IsOrthographic)
			{
				Transform transform = Window.Camera.transform;
				UpdateGridRotation();
				if (m_prevCamPosition != transform.position || m_prevCamRotation != transform.rotation)
				{
					m_prevCamPosition = transform.position;
					m_prevCamRotation = transform.rotation;
				}
				else if (!m_isSceneGizmoOrientationChanging)
				{
					base.Grid.Alpha += Time.deltaTime * 5f;
				}
			}
			else if (IsGridCloseToCamera())
			{
				base.Grid.Alpha -= Time.deltaTime * 25f;
			}
			else
			{
				base.Grid.Alpha += Time.deltaTime * 5f;
			}
		}

		private bool IsGridCloseToCamera()
		{
			return Mathf.Abs(Window.Camera.transform.position.y - base.Grid.transform.position.y) < 0.1f;
		}

		private void UpdateGridRotation()
		{
			Vector3 forward = Window.Camera.transform.forward;
			if (Mathf.Approximately(Mathf.Abs(Vector3.Dot(Vector3.right, forward)), 1f))
			{
				base.Grid.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			}
			else if (Mathf.Approximately(Mathf.Abs(Vector3.Dot(Vector3.forward, forward)), 1f))
			{
				base.Grid.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
			}
			else
			{
				base.Grid.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
		}

		public void UpdateCursorState(bool isPointerOverEditorArea, bool pan, bool rotate, bool freeMove)
		{
			if (!isPointerOverEditorArea)
			{
				Window.Editor.CursorHelper.ResetCursor(this);
			}
			else if (freeMove && CanFreeMove)
			{
				base.Editor.CursorHelper.SetCursor(this, FreeMoveTexture, Vector2.one * 0.5f, CursorMode.Auto);
			}
			else if (pan && CanPan)
			{
				if (rotate && base.Editor.Tools.Current == RuntimeTool.View)
				{
					base.Editor.CursorHelper.SetCursor(this, ViewTexture, Vector2.one * 0.5f, CursorMode.Auto);
				}
				else
				{
					base.Editor.CursorHelper.SetCursor(this, MoveTexture, Vector2.one * 0.5f, CursorMode.Auto);
				}
			}
			else if (rotate && CanRotate)
			{
				base.Editor.CursorHelper.SetCursor(this, ViewTexture, Vector2.one * 0.5f, CursorMode.Auto);
			}
			else
			{
				base.Editor.CursorHelper.ResetCursor(this);
			}
		}

		[Obsolete]
		public override void Focus()
		{
			Focus(FocusMode.Selected);
		}

		public override void Focus(FocusMode focusMode = FocusMode.Selected)
		{
			if (m_lockInput)
			{
				return;
			}
			m_autoFocusTransform = null;
			Transform[] transforms;
			if (focusMode == FocusMode.Selected || focusMode == FocusMode.Selected)
			{
				if (base.Selection.activeTransform == null || (base.Selection.activeTransform.gameObject.hideFlags & HideFlags.DontSave) != HideFlags.None || base.Selection.activeGameObject.IsPrefab())
				{
					return;
				}
				m_autoFocusTransform = base.Selection.activeTransform;
				transforms = base.Selection.gameObjects.Select((GameObject go) => go.transform).ToArray();
			}
			else
			{
				transforms = (from r in base.Editor.Object.Get(rootsOnly: true).SelectMany((ExposeToEditor e) => e.GetComponentsInChildren<Renderer>())
					where r.gameObject.activeInHierarchy
					select r.transform).ToArray();
			}
			Bounds bounds = CalculateBounds(transforms);
			if (bounds.extents == Vector3.zero)
			{
				bounds.extents = Vector3.one * 0.5f;
			}
			float objSize = Mathf.Max(bounds.extents.y, bounds.extents.x, bounds.extents.z) * 2f;
			Focus(bounds.center, objSize);
			if (focusMode == FocusMode.Selected || focusMode == FocusMode.Selected)
			{
				if (base.Selection.activeTransform != null)
				{
					base.SecondaryPivotTransform.position = base.Selection.activeTransform.position;
				}
			}
			else
			{
				base.SecondaryPivotTransform.position = bounds.center;
			}
		}

		public override void Focus(Vector3 objPosition, float objSize)
		{
			base.PivotTransform.position = objPosition;
			base.SecondaryPivotTransform.position = objPosition;
			float distance;
			if (ChangeOrthographicSizeOnly && IsOrthographic)
			{
				distance = m_orbitDistance;
			}
			else
			{
				float num = Window.Camera.fieldOfView * (MathF.PI / 180f);
				distance = Mathf.Abs(objSize / Mathf.Sin(num / 2f));
			}
			Focus(distance, objSize);
		}

		private void Focus(float distance, float objSize)
		{
			m_focusAnimation = new Vector3AnimationInfo(Window.Camera.transform.position, base.PivotTransform.position - distance * Window.Camera.transform.forward, 0.1f, AnimationInfo<object, Vector3>.EaseOutCubic, delegate(object target, Vector3 value, float t, bool completed)
			{
				if ((bool)Window.Camera)
				{
					Window.Camera.transform.position = value;
					m_targetPosition = value;
				}
			});
			Run.Instance.Animation(m_focusAnimation);
			Run.Instance.Animation(new FloatAnimationInfo(m_orbitDistance, distance, 0.1f, AnimationInfo<object, Vector3>.EaseOutCubic, delegate(object target, float value, float t, bool completed)
			{
				m_orbitDistance = value;
			}));
			Run.Instance.Animation(new FloatAnimationInfo(Window.Camera.orthographicSize, objSize, 0.1f, AnimationInfo<object, Vector3>.EaseOutCubic, delegate(object target, float value, float t, bool completed)
			{
				if ((bool)Window.Camera)
				{
					Window.Camera.orthographicSize = value;
				}
			}));
		}

		public virtual void Zoom(float deltaZ, Quaternion rotation)
		{
			Zoom(deltaZ, rotation, 0.0001f);
		}

		public virtual void Zoom(float deltaZ, Quaternion rotation, float epsilonSq)
		{
			if (m_lockInput)
			{
				return;
			}
			if (!CanZoom)
			{
				deltaZ = 0f;
			}
			Camera camera = Window.Camera;
			if (camera.orthographic)
			{
				camera.orthographicSize -= deltaZ * camera.orthographicSize;
				if (camera.orthographicSize < 0.01f)
				{
					camera.orthographicSize = 0.01f;
				}
				if (ChangeOrthographicSizeOnly)
				{
					return;
				}
			}
			Vector3 vector = rotation * Vector3.forward * deltaZ;
			if (m_constantZoomSpeed)
			{
				vector *= m_zoomSpeed;
			}
			else
			{
				vector *= Mathf.Max(m_zoomSpeed, Mathf.Abs(m_orbitDistance));
			}
			Transform transform = Window.Camera.transform;
			m_orbitDistance -= vector.z;
			vector.z = 0f;
			Vector3 vector2 = new Vector3(0f, 0f, 0f - m_orbitDistance);
			m_targetPosition = transform.TransformVector(vector) + transform.rotation * vector2 + base.PivotTransform.position;
			if (!MathHelper.Approximately(m_targetPosition, transform.position, epsilonSq))
			{
				transform.position = m_targetPosition;
			}
		}

		public virtual void Orbit(float deltaX, float deltaY, float deltaZ)
		{
			if (!m_lockInput && CanRotate && (deltaX != 0f || deltaY != 0f || deltaZ != 0f))
			{
				if (m_rotationInvertY)
				{
					deltaY = 0f - deltaY;
				}
				if (m_rotationInvertX)
				{
					deltaX = 0f - deltaX;
				}
				Transform obj = Window.Camera.transform;
				m_targetRotation = Quaternion.Inverse(Quaternion.Euler(deltaY, 0f, 0f) * Quaternion.Inverse(m_targetRotation) * Quaternion.Euler(0f, 0f - deltaX, 0f));
				obj.rotation = m_targetRotation;
				Zoom(deltaZ, Quaternion.identity, 0f);
			}
		}

		public void BeginPan(Vector3 mousePosition)
		{
			if (m_lockInput || !CanPan)
			{
				return;
			}
			m_lastMousePosition = mousePosition;
			if (Physics.Raycast(Window.Pointer, out var hitInfo))
			{
				m_dragPlane = new Plane(-Window.Camera.transform.forward, hitInfo.point);
				return;
			}
			Plane dragPlane = new Plane(Vector3.up, Vector3.zero);
			Ray ray = Window.Pointer;
			if (dragPlane.Raycast(ray, out var enter))
			{
				m_dragPlane = dragPlane;
				m_dragPlane = new Plane(-Window.Camera.transform.forward, ray.GetPoint(enter));
			}
			else
			{
				m_dragPlane = new Plane(-Window.Camera.transform.forward, Window.Camera.transform.position + Window.Camera.transform.forward * 10f);
			}
		}

		public void Pan(Vector3 mousePosition)
		{
			if (!m_lockInput && CanPan && GetPointOnDragPlane(mousePosition, out var point) && GetPointOnDragPlane(m_lastMousePosition, out var point2))
			{
				Transform transform = Window.Camera.transform;
				Vector3 vector = point - point2;
				m_lastMousePosition = mousePosition;
				transform.position -= vector;
				base.PivotTransform.position -= vector;
				base.SecondaryPivotTransform.position -= vector;
				m_targetPosition = transform.position;
			}
		}

		public void FreeMove(Vector2 rotate, Vector3 move, float forward)
		{
			if (m_lockInput || !CanFreeMove)
			{
				return;
			}
			Transform transform = Window.Camera.transform;
			if (m_rotationInvertY)
			{
				rotate.y = 0f - rotate.y;
			}
			if (m_rotationInvertX)
			{
				rotate.x = 0f - rotate.x;
			}
			m_targetRotation = Quaternion.Inverse(Quaternion.Euler(rotate.y, 0f, 0f) * Quaternion.Inverse(m_targetRotation) * Quaternion.Euler(0f, 0f - rotate.x, 0f));
			if (m_freeRotationSmoothSpeed <= 0f)
			{
				transform.rotation = m_targetRotation;
			}
			else if (!MathHelper.Approximately(transform.rotation, m_targetRotation))
			{
				transform.rotation = Quaternion.Slerp(transform.rotation, m_targetRotation, m_freeRotationSmoothSpeed * Time.deltaTime);
			}
			Vector3 vector = Vector3.zero;
			if (Window.Camera.orthographic)
			{
				if (Mathf.Approximately(move.y, 0f))
				{
					move.y = forward;
				}
				else
				{
					move.y /= 10f;
				}
				if (!Mathf.Approximately(move.y, 0f))
				{
					Vector3 position = transform.position;
					Zoom(move.y, Quaternion.identity);
					vector = transform.position - position;
					transform.position = position;
					move.y = 0f;
				}
			}
			else if (Mathf.Approximately(move.y, 0f))
			{
				move.y = forward * 20f;
			}
			m_targetPosition = m_targetPosition + vector + transform.forward * move.y + transform.right * move.x + transform.up * move.z;
			if (m_freeMovementSmoothSpeed <= 0f)
			{
				transform.position = m_targetPosition;
			}
			else if (!MathHelper.Approximately(m_targetPosition, transform.position))
			{
				Vector3 position2 = Vector3.Lerp(transform.position, m_targetPosition, m_freeMovementSmoothSpeed * Time.deltaTime);
				transform.position = position2;
			}
			Vector3 vector2 = transform.position + transform.forward * m_orbitDistance;
			base.SecondaryPivotTransform.position += vector2 - Pivot;
			base.PivotTransform.position = vector2;
		}

		private void OnSceneGizmoOrientationChanging()
		{
			m_lockInput = true;
			m_isSceneGizmoOrientationChanging = true;
			if (IsOrthographic)
			{
				base.Grid.Alpha = 0f;
			}
		}

		private void OnSceneGizmoOrientationChanged()
		{
			m_lockInput = false;
			m_isSceneGizmoOrientationChanging = false;
			Pivot = Window.Camera.transform.position + Window.Camera.transform.forward * m_orbitDistance;
			SecondaryPivot = Pivot;
			m_targetRotation = Window.Camera.transform.rotation;
			m_targetPosition = Window.Camera.transform.position;
		}

		private void OnSceneGizmoProjectionChanged()
		{
			float num = Window.Camera.fieldOfView * (MathF.PI / 180f);
			float orthographicSize = (Window.Camera.transform.position - Pivot).magnitude * Mathf.Sin(num / 2f);
			Window.Camera.orthographicSize = orthographicSize;
			if (!IsOrthographic)
			{
				base.Grid.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
				if (IsGridCloseToCamera())
				{
					base.Grid.Alpha = 0f;
				}
			}
		}

		private Bounds CalculateBounds(Transform[] transforms)
		{
			CalculateBoundsResult calculateBoundsResult = new CalculateBoundsResult();
			foreach (Transform t in transforms)
			{
				CalculateBounds(t, calculateBoundsResult);
			}
			if (calculateBoundsResult.Initialized)
			{
				return calculateBoundsResult.Bounds;
			}
			return new Bounds(CenterPoint(transforms.Select((Transform transform) => transform.position).ToArray()), Vector3.zero);
		}

		public Vector3 CenterPoint(Vector3[] vectors)
		{
			Vector3 zero = Vector3.zero;
			if (vectors == null || vectors.Length == 0)
			{
				return zero;
			}
			foreach (Vector3 vector in vectors)
			{
				zero += vector;
			}
			return zero / vectors.Length;
		}

		private static Bounds TransformBounds(Matrix4x4 matrix, Bounds bounds)
		{
			Vector3 center = matrix.MultiplyPoint(bounds.center);
			Vector3 extents = bounds.extents;
			Vector3 vector = matrix.MultiplyVector(new Vector3(extents.x, 0f, 0f));
			Vector3 vector2 = matrix.MultiplyVector(new Vector3(0f, extents.y, 0f));
			Vector3 vector3 = matrix.MultiplyVector(new Vector3(0f, 0f, extents.z));
			extents.x = Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x);
			extents.y = Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y);
			extents.z = Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z);
			return new Bounds
			{
				center = center,
				extents = extents
			};
		}

		private bool GetPointOnDragPlane(Vector3 mouse, out Vector3 point)
		{
			Ray ray = Window.Camera.ScreenPointToRay(mouse);
			if (m_dragPlane.Raycast(ray, out var enter))
			{
				point = ray.GetPoint(enter);
				return true;
			}
			point = Vector3.zero;
			return false;
		}

		private bool CalculateBounds(Transform t, CalculateBoundsResult result)
		{
			bool flag = false;
			Renderer component = t.GetComponent<Renderer>();
			if (component != null)
			{
				CalculateBounds(component, result);
				if (!(component is ParticleSystemRenderer))
				{
					flag = true;
				}
			}
			foreach (Transform item in t)
			{
				Renderer component2 = item.GetComponent<Renderer>();
				if (component2 != null)
				{
					CalculateBounds(component2, result);
					if (!(component2 is ParticleSystemRenderer))
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				foreach (Transform item2 in t)
				{
					if (CalculateBounds(item2, result))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		private static void CalculateBounds(Renderer renderer, CalculateBoundsResult result)
		{
			if (!(renderer is ParticleSystemRenderer))
			{
				Bounds bounds = renderer.bounds;
				if (bounds.size == Vector3.zero && bounds.center != renderer.transform.position)
				{
					bounds = TransformBounds(renderer.transform.localToWorldMatrix, bounds);
				}
				else if (renderer is LineRenderer)
				{
					bounds = new Bounds(bounds.center, bounds.size * 0.25f);
				}
				if (!result.Initialized)
				{
					result.Bounds = bounds;
					result.Initialized = true;
				}
				else
				{
					result.Bounds.Encapsulate(bounds.min);
					result.Bounds.Encapsulate(bounds.max);
				}
			}
		}
	}
}
