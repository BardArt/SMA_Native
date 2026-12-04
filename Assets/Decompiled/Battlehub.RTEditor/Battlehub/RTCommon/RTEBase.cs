using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Battlehub.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Battlehub.RTCommon
{
	[DefaultExecutionOrder(-90)]
	public class RTEBase : MonoBehaviour, IRTE
	{
		private IUIRaycaster m_uiRaycaster;

		[SerializeField]
		protected EventSystem m_eventSystem;

		[SerializeField]
		private CameraLayerSettings m_cameraLayerSettings = new CameraLayerSettings(20, 21, 4, 17, 18, 19, 16);

		[SerializeField]
		private bool m_createHierarchyRoot;

		[SerializeField]
		private bool m_useBuiltinUndo = true;

		[SerializeField]
		private bool m_enableVRIfAvailable = true;

		[SerializeField]
		private bool m_isOpened = true;

		[SerializeField]
		private UnityEvent IsOpenedEvent;

		[SerializeField]
		private UnityEvent IsClosedEvent;

		private IInput m_disabledInput;

		private IInput m_input;

		private IInput m_activeInput;

		private RuntimeSelection m_selection;

		private RuntimeTools m_tools = new RuntimeTools();

		private CursorHelper m_cursorHelper = new CursorHelper();

		private IRuntimeUndo m_undo;

		private DragDrop m_dragDrop;

		private IRuntimeObjects m_object;

		protected GameObject m_currentSelectedGameObject;

		protected TMP_InputField m_currentInputFieldTMP;

		protected InputField m_currentInputFieldUI;

		protected float m_zAxis;

		protected readonly HashSet<GameObject> m_windows = new HashSet<GameObject>();

		protected RuntimeWindow[] m_windowsArray;

		private RuntimeWindow m_activeWindow;

		private RuntimeWindow m_pointerOverWindow;

		private ComponentEditorSettings m_componentEditorSettings;

		private bool m_isDirty;

		private bool m_isBusy;

		private bool m_isPlayModeStateChanging;

		private bool m_isPlaying;

		private bool m_isPaused;

		protected SMAActions m_actions;

		public IUIRaycaster Raycaster => m_uiRaycaster;

		public EventSystem EventSystem => m_eventSystem;

		public bool IsInputFieldActive
		{
			get
			{
				if (!(m_currentInputFieldTMP != null))
				{
					return m_currentInputFieldUI != null;
				}
				return true;
			}
		}

		public bool IsInputFieldFocused
		{
			get
			{
				if (m_currentInputFieldTMP != null)
				{
					return m_currentInputFieldTMP.isFocused;
				}
				if (m_currentInputFieldUI != null)
				{
					return m_currentInputFieldUI.isFocused;
				}
				return false;
			}
		}

		public virtual RuntimeWindow ActiveWindow => m_activeWindow;

		public virtual RuntimeWindow PointerOverWindow => m_pointerOverWindow;

		public virtual RuntimeWindow[] Windows => m_windowsArray;

		[Obsolete]
		public virtual ComponentEditorSettings ComponentEditorSettings => m_componentEditorSettings;

		public virtual CameraLayerSettings CameraLayerSettings => m_cameraLayerSettings;

		public virtual bool IsVR { get; private set; }

		public virtual IInput Input => m_activeInput;

		public virtual IRuntimeSelection Selection => m_selection;

		public virtual IRuntimeUndo Undo => m_undo;

		public virtual RuntimeTools Tools => m_tools;

		public virtual CursorHelper CursorHelper => m_cursorHelper;

		public virtual IRuntimeObjects Object => m_object;

		public virtual IDragDrop DragDrop => m_dragDrop;

		public virtual bool IsDirty
		{
			get
			{
				return m_isDirty;
			}
			set
			{
				if (m_isDirty != value)
				{
					m_isDirty = value;
					if (this.IsDirtyChanged != null)
					{
						this.IsDirtyChanged();
					}
				}
			}
		}

		public virtual bool IsOpened
		{
			get
			{
				return m_isOpened;
			}
			set
			{
				if (m_isOpened == value || IsBusy)
				{
					return;
				}
				m_isOpened = value;
				SetInput();
				if (!m_isOpened)
				{
					IsPlaying = false;
				}
				if (!m_isOpened)
				{
					ActivateWindow(GetWindow(RuntimeWindowType.Game));
				}
				if (Root != null)
				{
					Root.gameObject.SetActive(m_isOpened);
				}
				if (this.IsOpenedChanged != null)
				{
					this.IsOpenedChanged();
				}
				if (m_isOpened)
				{
					if (IsOpenedEvent != null)
					{
						IsOpenedEvent.Invoke();
					}
				}
				else if (IsClosedEvent != null)
				{
					IsClosedEvent.Invoke();
				}
			}
		}

		public virtual bool IsBusy
		{
			get
			{
				return m_isBusy;
			}
			set
			{
				if (m_isBusy != value)
				{
					m_isBusy = value;
					if (m_isBusy)
					{
						Application.logMessageReceived += OnApplicationLogMessageReceived;
					}
					else
					{
						Application.logMessageReceived -= OnApplicationLogMessageReceived;
					}
					SetInput();
					if (this.IsBusyChanged != null)
					{
						this.IsBusyChanged();
					}
				}
			}
		}

		public virtual bool IsPlaymodeStateChanging => m_isPlayModeStateChanging;

		public virtual bool IsPlaying
		{
			get
			{
				return m_isPlaying;
			}
			set
			{
				if (!IsBusy && !(!m_isOpened && value) && m_isPlaying != value)
				{
					if (this.BeforePlaymodeStateChange != null)
					{
						this.BeforePlaymodeStateChange();
					}
					m_isPlayModeStateChanging = true;
					m_isPlaying = value;
					if (base.gameObject.activeInHierarchy)
					{
						StartCoroutine(CoIsPlayingChanged());
					}
					else
					{
						RaisePlaymodeStateChangeEvents();
					}
				}
			}
		}

		public virtual Transform Root => base.transform;

		private static IRTE Instance
		{
			get
			{
				return IOC.Resolve<IRTE>("Instance");
			}
			set
			{
				if (value != null)
				{
					IOC.Register("Instance", value);
				}
				else
				{
					IOC.Unregister("Instance", Instance);
				}
			}
		}

		public bool IsApplicationPaused => m_isPaused;

		public SMAActions.EditPoseCamActions accionesCam => m_actions.EditPoseCam;

		public SMAActions.EditPoseActions acciones => m_actions.EditPose;

		public event RTEEvent BeforePlaymodeStateChange;

		public event RTEEvent PlaymodeStateChanging;

		public event RTEEvent PlaymodeStateChanged;

		public event RTEEvent<RuntimeWindow> ActiveWindowChanging;

		public event RTEEvent<RuntimeWindow> ActiveWindowChanged;

		public event RTEEvent<RuntimeWindow> WindowRegistered;

		public event RTEEvent<RuntimeWindow> WindowUnregistered;

		public event RTEEvent IsOpenedChanged;

		public event RTEEvent IsDirtyChanged;

		public event RTEEvent IsBusyChanged;

		public event RTEEvent<GameObject[]> ObjectsRegistered;

		public event RTEEvent<GameObject[]> ObjectsDuplicated;

		public event RTEEvent<GameObject[]> ObjectsDeleted;

		public bool Contains(RuntimeWindow window)
		{
			return m_windows.Contains(window.gameObject);
		}

		private void OnApplicationLogMessageReceived(string condition, string stackTrace, LogType type)
		{
			if (type == LogType.Exception)
			{
				IsBusy = false;
			}
		}

		private IEnumerator CoIsPlayingChanged()
		{
			yield return new WaitForEndOfFrame();
			RaisePlaymodeStateChangeEvents();
		}

		private void RaisePlaymodeStateChangeEvents()
		{
			if (this.PlaymodeStateChanging != null)
			{
				this.PlaymodeStateChanging();
			}
			if (this.PlaymodeStateChanged != null)
			{
				this.PlaymodeStateChanged();
			}
			m_isPlayModeStateChanging = false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void Init()
		{
			Debug.Log("RTE Initialized, 2_2");
			IOC.RegisterFallback(RegisterRTE);
		}

		private static IRTE RegisterRTE()
		{
			if (Instance == null)
			{
				GameObject gameObject = new GameObject("RTE");
				gameObject.AddComponent<RTEBase>().BuildUp(gameObject);
			}
			return Instance;
		}

		protected virtual void BuildUp(GameObject editor)
		{
			GameObject gameObject = new GameObject("UI");
			gameObject.transform.SetParent(editor.transform);
			RenderPipelineInfo.ForceUseRenderTextures = false;
			Canvas canvas = gameObject.AddComponent<Canvas>();
			if (IsVR)
			{
				canvas.renderMode = RenderMode.WorldSpace;
				canvas.worldCamera = Camera.main;
			}
			else
			{
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			}
			canvas.sortingOrder = -32768;
			editor.AddComponent<RTEGraphics>();
			GameObject gameObject2 = new GameObject("SceneWindow");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			RuntimeCameraWindow runtimeCameraWindow = gameObject2.AddComponent<RuntimeCameraWindow>();
			runtimeCameraWindow.IsPointerOver = true;
			runtimeCameraWindow.WindowType = RuntimeWindowType.Scene;
			if (Camera.main == null)
			{
				GameObject gameObject3 = new GameObject();
				gameObject3.name = "RTE SceneView Camera";
				runtimeCameraWindow.Camera = gameObject3.AddComponent<Camera>();
			}
			else
			{
				runtimeCameraWindow.Camera = Camera.main;
			}
			if (RenderPipelineInfo.Type == RPType.Standard)
			{
				gameObject2.AddComponent<RTEGraphicsLayer>();
			}
			EventSystem eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
			if (eventSystem == null)
			{
				eventSystem = editor.AddComponent<EventSystem>();
				if (!IsVR)
				{
					editor.AddComponent<StandaloneInputModule>();
				}
			}
			RectTransform component = runtimeCameraWindow.GetComponent<RectTransform>();
			if (component != null && component.parent as RectTransform != null)
			{
				component.anchorMin = new Vector2(0f, 0f);
				component.anchorMax = new Vector2(1f, 1f);
				component.pivot = new Vector2(0f, 0f);
				component.offsetMax = new Vector2(0f, 0f);
				component.offsetMin = new Vector2(0f, 0f);
			}
			m_uiRaycaster = gameObject.AddComponent<RTEUIRaycaster>();
			m_eventSystem = eventSystem;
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

		protected virtual void Awake()
		{
			if (Instance != null)
			{
				Debug.LogWarning("Another instance of RTE exists");
				return;
			}
			if (m_useBuiltinUndo)
			{
				m_undo = new RuntimeUndo(this);
			}
			else
			{
				m_undo = new DisabledUndo();
			}
			m_uiRaycaster = IOC.Resolve<IUIRaycaster>();
			if (m_uiRaycaster == null)
			{
				m_uiRaycaster = GetComponentInChildren<IUIRaycaster>();
			}
			IsVR = false;
			m_selection = new RuntimeSelection(this);
			m_dragDrop = new DragDrop(this);
			m_object = base.gameObject.GetComponent<RuntimeObjects>();
			m_disabledInput = new DisabledInput();
			m_activeInput = m_disabledInput;
			Instance = this;
			bool isOpened = m_isOpened;
			m_isOpened = !isOpened;
			IsOpened = isOpened;
			if (m_createHierarchyRoot)
			{
				GameObject gameObject = GameObject.FindGameObjectWithTag("HierarchyRoot");
				if (gameObject == null)
				{
					gameObject = new GameObject("HierarchyRoot");
				}
				gameObject.transform.position = Vector3.zero;
				gameObject.tag = "HierarchyRoot";
			}
		}

		protected virtual void OnDestroy()
		{
			IsOpened = false;
			if (m_object != null)
			{
				m_object = null;
			}
			if (m_dragDrop != null)
			{
				m_dragDrop.Reset();
			}
			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void SetInput()
		{
			if (!IsOpened || IsBusy || m_input == null)
			{
				m_activeInput = m_disabledInput;
			}
			else
			{
				m_activeInput = m_input;
			}
		}

		public void RegisterWindow(RuntimeWindow window)
		{
			if (!m_windows.Contains(window.gameObject))
			{
				m_windows.Add(window.gameObject);
			}
			if (this.WindowRegistered != null)
			{
				this.WindowRegistered(window);
			}
			m_windowsArray = m_windows.Select((GameObject w) => w.GetComponent<RuntimeWindow>()).ToArray();
			if (m_windows.Count == 1)
			{
				ActivateWindow(window);
			}
		}

		public void UnregisterWindow(RuntimeWindow window)
		{
			m_windows.Remove(window.gameObject);
			if (IsApplicationPaused)
			{
				return;
			}
			if (this.WindowUnregistered != null)
			{
				this.WindowUnregistered(window);
			}
			if (m_activeWindow == window)
			{
				RuntimeWindow runtimeWindow = (from w in m_windows
					select w.GetComponent<RuntimeWindow>() into w
					where w.WindowType == window.WindowType
					select w).FirstOrDefault();
				if (runtimeWindow == null)
				{
					runtimeWindow = m_windows.Select((GameObject w) => w.GetComponent<RuntimeWindow>()).FirstOrDefault();
				}
				if (IsOpened)
				{
					ActivateWindow(runtimeWindow);
				}
			}
			m_windowsArray = m_windows.Select((GameObject w) => w.GetComponent<RuntimeWindow>()).ToArray();
		}

		public void UpdateCurrentInputField()
		{
			if (m_eventSystem != null && m_eventSystem.currentSelectedGameObject != null && m_eventSystem.currentSelectedGameObject.activeInHierarchy)
			{
				if (!(m_eventSystem.currentSelectedGameObject != m_currentSelectedGameObject))
				{
					return;
				}
				m_currentSelectedGameObject = m_eventSystem.currentSelectedGameObject;
				if (m_currentSelectedGameObject != null)
				{
					m_currentInputFieldTMP = m_currentSelectedGameObject.GetComponent<TMP_InputField>();
					if (m_currentInputFieldTMP == null)
					{
						m_currentInputFieldUI = m_currentSelectedGameObject.GetComponent<InputField>();
					}
					return;
				}
				if (m_currentInputFieldTMP != null)
				{
					m_currentInputFieldTMP.DeactivateInputField();
				}
				m_currentInputFieldTMP = null;
				if (m_currentInputFieldUI != null)
				{
					m_currentInputFieldUI.DeactivateInputField();
				}
				m_currentInputFieldUI = null;
			}
			else
			{
				m_currentSelectedGameObject = null;
				if (m_currentInputFieldTMP != null)
				{
					m_currentInputFieldTMP.DeactivateInputField();
				}
				m_currentInputFieldTMP = null;
				if (m_currentInputFieldUI != null)
				{
					m_currentInputFieldUI.DeactivateInputField();
				}
				m_currentInputFieldUI = null;
			}
		}

		public int GetIndex(RuntimeWindowType windowType)
		{
			IOrderedEnumerable<RuntimeWindow> orderedEnumerable = from w in m_windows
				select w.GetComponent<RuntimeWindow>() into w
				where w.WindowType == windowType
				orderby w.Index
				select w;
			int num = 0;
			foreach (RuntimeWindow item in orderedEnumerable)
			{
				if (item.Index != num)
				{
					return num;
				}
				num++;
			}
			return num;
		}

		public RuntimeWindow GetWindow(RuntimeWindowType window)
		{
			return m_windows.Select((GameObject w) => w.GetComponent<RuntimeWindow>()).FirstOrDefault((RuntimeWindow w) => w.WindowType == window);
		}

		public virtual void ActivateWindow(RuntimeWindowType windowType)
		{
			RuntimeWindow window = GetWindow(windowType);
			if (window != null)
			{
				ActivateWindow(window);
			}
		}

		public virtual void ActivateWindow(RuntimeWindow window)
		{
			if (m_activeWindow != window && (window == null || window.CanActivate))
			{
				RuntimeWindow activeWindow = m_activeWindow;
				if (this.ActiveWindowChanging != null)
				{
					this.ActiveWindowChanging(window);
				}
				m_activeWindow = window;
				if (this.ActiveWindowChanged != null)
				{
					this.ActiveWindowChanged(activeWindow);
				}
			}
		}

		public virtual void SetPointerOverWindow(RuntimeWindow window)
		{
			m_pointerOverWindow = window;
		}

		public void RegisterCreatedObjects(GameObject[] gameObjects, bool select = true)
		{
			ExposeToEditor[] array = (from o in gameObjects
				select o.GetComponent<ExposeToEditor>() into o
				where o != null
				orderby o.transform.GetSiblingIndex() descending
				select o).ToArray();
			bool isRecording = Undo.IsRecording;
			if (!isRecording)
			{
				Undo.BeginRecord();
			}
			if (array.Length == 0)
			{
				Debug.LogWarning("To register created object GameObject add ExposeToEditor script to it");
			}
			else
			{
				Undo.RegisterCreatedObjects(array);
			}
			if (select)
			{
				Selection.objects = gameObjects;
			}
			if (!isRecording)
			{
				Undo.EndRecord();
			}
			if (this.ObjectsRegistered != null)
			{
				this.ObjectsRegistered(gameObjects);
			}
		}

		public void Duplicate(GameObject[] gameObjects)
		{
			if (gameObjects == null || gameObjects.Length == 0)
			{
				return;
			}
			if (!Undo.Enabled)
			{
				foreach (GameObject gameObject in gameObjects)
				{
					if (gameObject != null)
					{
						ExposeToEditor component = gameObject.GetComponent<ExposeToEditor>();
						if (component == null || component.CanDuplicate)
						{
							UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation);
						}
					}
				}
				if (this.ObjectsDuplicated != null)
				{
					this.ObjectsDuplicated(gameObjects);
				}
				return;
			}
			List<GameObject> list = new List<GameObject>();
			foreach (GameObject gameObject2 in gameObjects)
			{
				if (gameObject2 == null)
				{
					continue;
				}
				ExposeToEditor component2 = gameObject2.GetComponent<ExposeToEditor>();
				if (!(component2 != null) || component2.CanDuplicate)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2, gameObject2.transform.position, gameObject2.transform.rotation);
					gameObject3.SetActive(value: true);
					gameObject3.SetActive(gameObject2.activeSelf);
					if (gameObject2.transform.parent != null)
					{
						gameObject3.transform.SetParent(gameObject2.transform.parent, worldPositionStays: true);
					}
					list.Add(gameObject3);
				}
			}
			if (list.Count > 0)
			{
				ExposeToEditor[] createdObjects = (from o in list
					select o.GetComponent<ExposeToEditor>() into o
					orderby o.transform.GetSiblingIndex() descending
					select o).ToArray();
				Undo.BeginRecord();
				Undo.RegisterCreatedObjects(createdObjects);
				IRuntimeSelection selection = Selection;
				UnityEngine.Object[] objects = list.ToArray();
				selection.objects = objects;
				Undo.EndRecord();
			}
			if (this.ObjectsDuplicated != null)
			{
				this.ObjectsDuplicated(gameObjects);
			}
		}

		public void Delete(GameObject[] gameObjects)
		{
			if (gameObjects == null || gameObjects.Length == 0)
			{
				return;
			}
			if (!Undo.Enabled)
			{
				foreach (GameObject gameObject in gameObjects)
				{
					if (gameObject != null)
					{
						ExposeToEditor component = gameObject.GetComponent<ExposeToEditor>();
						if (component == null || component.CanDelete)
						{
							UnityEngine.Object.Destroy(gameObject);
						}
					}
				}
				if (this.ObjectsDeleted != null)
				{
					this.ObjectsDeleted(gameObjects);
				}
				return;
			}
			ExposeToEditor[] array = (from o in gameObjects
				select o.GetComponent<ExposeToEditor>() into o
				where o != null && o.CanDelete
				orderby o.transform.GetSiblingIndex() descending
				select o).ToArray();
			if (array.Length == 0)
			{
				return;
			}
			HashSet<GameObject> source = new HashSet<GameObject>(array.Select((ExposeToEditor exposed) => exposed.gameObject));
			bool isRecording = Undo.IsRecording;
			if (!isRecording)
			{
				Undo.BeginRecord();
			}
			if (Selection.objects != null)
			{
				List<UnityEngine.Object> list = Selection.objects.ToList();
				for (int num = list.Count - 1; num >= 0; num--)
				{
					if (source.Contains(list[num]))
					{
						list.RemoveAt(num);
					}
				}
				Selection.objects = list.ToArray();
			}
			Undo.DestroyObjects(array);
			if (!isRecording)
			{
				Undo.EndRecord();
			}
			if (this.ObjectsDeleted != null)
			{
				this.ObjectsDeleted(gameObjects);
			}
		}

		public void Close()
		{
			IsOpened = false;
			UnityEngine.Object.Destroy(base.gameObject);
		}

		public void AddGameObjectToHierarchy(GameObject go, bool scaleStays = true)
		{
			if (!m_createHierarchyRoot)
			{
				return;
			}
			GameObject gameObject = GameObject.FindGameObjectWithTag("HierarchyRoot");
			if (gameObject != null)
			{
				Vector3 localScale = go.transform.localScale;
				go.transform.SetParent(gameObject.transform, worldPositionStays: true);
				if (scaleStays)
				{
					go.transform.localScale = localScale;
				}
			}
		}

		protected virtual void Start()
		{
			m_actions = Singleton<SMAInputSytem>.instance.controls;
			m_input = IOC.Resolve<IInput>();
			if (m_input == null)
			{
				m_input = new InputLow();
			}
			SetInput();
			if (GetComponent<RTEBaseInput>() == null)
			{
				base.gameObject.AddComponent<RTEBaseInput>();
			}
			if (m_eventSystem == null)
			{
				m_eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
				if (m_eventSystem == null)
				{
					GameObject gameObject = new GameObject("EventSystem");
					gameObject.transform.SetParent(base.transform, worldPositionStays: false);
					m_eventSystem = gameObject.AddComponent<EventSystem>();
					gameObject.AddComponent<StandaloneInputModule>();
				}
			}
			if (m_object == null)
			{
				m_object = base.gameObject.AddComponent<RuntimeObjects>();
			}
		}

		protected virtual void Update()
		{
			SMAActions.EditPoseActions editPoseActions = acciones;
			SMAActions.EditPoseCamActions editPoseCamActions = accionesCam;
			float f = editPoseCamActions.Zoom.ReadValue<float>() * 0.00083333335f;
			UpdateCurrentInputField();
			bool flag = false;
			if (m_zAxis != (float)Mathf.CeilToInt(Mathf.Abs(f)))
			{
				flag = m_zAxis == 0f;
				m_zAxis = Mathf.CeilToInt(Mathf.Abs(f));
			}
			bool flag2 = editPoseActions.SelectBone.WasPressedThisFrame() || editPoseCamActions.LookAround.WasPressedThisFrame() || editPoseCamActions.Pan.WasPressedThisFrame() || editPoseActions.SelectBone.WasReleasedThisFrame();
			if (!(flag2 || flag) && (!Input.IsAnyKeyDown() || IsInputFieldFocused))
			{
				return;
			}
			List<RaycastResult> list = new List<RaycastResult>();
			m_uiRaycaster.Raycast(list);
			IEnumerable<Selectable> source = from r in list
				select r.gameObject.GetComponent<Selectable>() into s
				where s != null
				select s;
			if (source.Count() == 1)
			{
				Selectable selectable = source.First();
				if (selectable != null)
				{
					selectable.Select();
				}
			}
			foreach (RaycastResult item in list)
			{
				if (m_windows.Contains(item.gameObject))
				{
					RuntimeWindow component = item.gameObject.GetComponent<RuntimeWindow>();
					if (flag2 || component.ActivateOnAnyKey)
					{
						ActivateWindow(component);
						break;
					}
				}
			}
		}

		Coroutine IRTE.StartCoroutine(IEnumerator method)
		{
			return StartCoroutine(method);
		}
	}
}
