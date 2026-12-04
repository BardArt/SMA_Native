using System;
using PixelCrushers.DialogueSystem.UnityGUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/selector.html")]
	[AddComponentMenu("Dialogue System/Actor/Player/Selector")]
	public class Selector : MonoBehaviour
	{
		[Serializable]
		public class Reticle
		{
			public Texture2D inRange;

			public Texture2D outOfRange;

			public float width = 64f;

			public float height = 64f;
		}

		public enum SelectAt
		{
			CenterOfScreen,
			MousePosition,
			CustomPosition
		}

		public enum DistanceFrom
		{
			Camera,
			GameObject
		}

		public enum Dimension
		{
			In2D,
			In3D
		}

		private static LayerMask DefaultLayer = 1;

		[Tooltip("Layer mask to use when targeting objects; objects on others layers are ignored.")]
		public LayerMask layerMask = DefaultLayer;

		[Tooltip("How to target.")]
		public SelectAt selectAt;

		[Tooltip("How to compute range to targeted object.")]
		public DistanceFrom distanceFrom;

		[Tooltip("Don't target objects farther than this; targets may still be unusable if beyond their usable range.")]
		public float maxSelectionDistance = 30f;

		public Dimension runRaycasts = Dimension.In3D;

		[Tooltip("Check all objects within raycast range for usables, even passing through obstacles.")]
		public bool raycastAll;

		[Tooltip("")]
		public bool useDefaultGUI = true;

		[Tooltip("GUI skin to use for the target's information (name and use message).")]
		public GUISkin guiSkin;

		[Tooltip("Name of the GUI style in the skin.")]
		public string guiStyleName = "label";

		public TextAnchor alignment = TextAnchor.UpperCenter;

		public TextStyle textStyle = TextStyle.Shadow;

		public Color textStyleColor = Color.black;

		[Tooltip("Color of the information labels when target is in range.")]
		public Color inRangeColor = Color.yellow;

		[Tooltip("Color of the information labels when target is out of range.")]
		public Color outOfRangeColor = Color.gray;

		public Reticle reticle;

		public KeyCode useKey = KeyCode.Space;

		public string useButton = "Fire2";

		[Tooltip("Default use message; can be overridden in the target's Usable component")]
		public string defaultUseMessage = "(spacebar to interact)";

		[Tooltip("Tick to also broadcast to the usable object's children")]
		public bool broadcastToChildren = true;

		[Tooltip("Actor transform to send with OnUse; defaults to this transform")]
		public Transform actorTransform;

		[Tooltip("If set, show this alert message if attempt to use something beyond its usable range")]
		public string tooFarMessage = string.Empty;

		public UsableUnityEvent onSelectedUsable = new UsableUnityEvent();

		public UsableUnityEvent onDeselectedUsable = new UsableUnityEvent();

		public UnityEvent tooFarEvent = new UnityEvent();

		[Tooltip("Tick to draw gizmos in Scene view")]
		public bool debug;

		protected GameObject selection;

		protected Usable usable;

		protected GameObject clickedDownOn;

		protected string heading = string.Empty;

		protected string useMessage = string.Empty;

		protected float distance;

		protected GUIStyle guiStyle;

		protected Ray lastRay;

		protected RaycastHit lastHit;

		protected RaycastHit[] lastHits = new RaycastHit[0];

		public Vector3 CustomPosition { get; set; }

		public Usable CurrentUsable => usable;

		public float CurrentDistance => distance;

		public GUIStyle GuiStyle
		{
			get
			{
				SetGuiStyle();
				return guiStyle;
			}
		}

		public event SelectedUsableObjectDelegate SelectedUsableObject;

		public event DeselectedUsableObjectDelegate DeselectedUsableObject;

		public virtual void Start()
		{
			if (Camera.main == null)
			{
				Debug.LogError("Dialogue System: The scene is missing a camera tagged 'MainCamera'. The Selector may not behave the way you expect.", this);
			}
		}

		protected void Update()
		{
			if (!base.enabled || Time.timeScale <= 0f || Camera.main == null || (selectAt == SelectAt.MousePosition && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
			{
				return;
			}
			switch (runRaycasts)
			{
			case Dimension.In2D:
				Run2DRaycast();
				break;
			default:
				Run3DRaycast();
				break;
			}
			if (!IsUseButtonDown() || !(usable != null))
			{
				return;
			}
			clickedDownOn = null;
			if (distance <= usable.maxUseDistance)
			{
				Transform transform = ((actorTransform != null) ? actorTransform : base.transform);
				if (broadcastToChildren)
				{
					usable.gameObject.BroadcastMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					usable.gameObject.SendMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(tooFarMessage))
				{
					DialogueManager.ShowAlert(tooFarMessage);
				}
				tooFarEvent.Invoke();
			}
		}

		protected void Run2DRaycast()
		{
			if (raycastAll)
			{
				RaycastHit2D[] array = Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(GetSelectionPoint()), Vector2.zero, maxSelectionDistance, layerMask);
				bool flag = false;
				RaycastHit2D[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					RaycastHit2D raycastHit2D = array2[i];
					float num = ((distanceFrom == DistanceFrom.Camera) ? 0f : Vector3.Distance(base.gameObject.transform.position, raycastHit2D.collider.transform.position));
					if (selection == raycastHit2D.collider.gameObject)
					{
						flag = true;
						distance = num;
						break;
					}
					Usable component = raycastHit2D.collider.gameObject.GetComponent<Usable>();
					if (component != null)
					{
						flag = true;
						distance = num;
						usable = component;
						selection = raycastHit2D.collider.gameObject;
						if (this.SelectedUsableObject != null)
						{
							this.SelectedUsableObject(usable);
						}
						onSelectedUsable.Invoke(usable);
						break;
					}
				}
				if (!flag)
				{
					DeselectTarget();
				}
				return;
			}
			RaycastHit2D raycastHit2D2 = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(GetSelectionPoint()), Vector2.zero, maxSelectionDistance, layerMask);
			if (raycastHit2D2.collider != null)
			{
				distance = ((distanceFrom == DistanceFrom.Camera) ? 0f : Vector3.Distance(base.gameObject.transform.position, raycastHit2D2.collider.transform.position));
				if (!(selection != raycastHit2D2.collider.gameObject))
				{
					return;
				}
				Usable component2 = raycastHit2D2.collider.gameObject.GetComponent<Usable>();
				if (component2 != null)
				{
					usable = component2;
					selection = raycastHit2D2.collider.gameObject;
					heading = string.Empty;
					useMessage = string.Empty;
					if (this.SelectedUsableObject != null)
					{
						this.SelectedUsableObject(usable);
					}
					onSelectedUsable.Invoke(usable);
				}
				else
				{
					DeselectTarget();
				}
			}
			else
			{
				DeselectTarget();
			}
		}

		protected void Run3DRaycast()
		{
			Ray ray = (lastRay = Camera.main.ScreenPointToRay(GetSelectionPoint()));
			if (raycastAll)
			{
				RaycastHit[] array = Physics.RaycastAll(ray, maxSelectionDistance, layerMask);
				lastRay = ray;
				lastHits = array;
				bool flag = false;
				RaycastHit[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					RaycastHit raycastHit = array2[i];
					float num = ((distanceFrom == DistanceFrom.Camera) ? raycastHit.distance : Vector3.Distance(base.gameObject.transform.position, raycastHit.collider.transform.position));
					if (selection == raycastHit.collider.gameObject)
					{
						flag = true;
						distance = num;
						break;
					}
					Usable component = raycastHit.collider.gameObject.GetComponent<Usable>();
					if (component != null)
					{
						flag = true;
						distance = num;
						usable = component;
						selection = raycastHit.collider.gameObject;
						if (this.SelectedUsableObject != null)
						{
							this.SelectedUsableObject(usable);
						}
						onSelectedUsable.Invoke(usable);
						break;
					}
				}
				if (!flag)
				{
					DeselectTarget();
				}
				return;
			}
			if (Physics.Raycast(ray, out var hitInfo, maxSelectionDistance, layerMask))
			{
				distance = ((distanceFrom == DistanceFrom.Camera) ? hitInfo.distance : Vector3.Distance(base.gameObject.transform.position, hitInfo.collider.transform.position));
				if (selection != hitInfo.collider.gameObject)
				{
					Usable component2 = hitInfo.collider.gameObject.GetComponent<Usable>();
					if (component2 != null)
					{
						usable = component2;
						selection = hitInfo.collider.gameObject;
						heading = string.Empty;
						useMessage = string.Empty;
						if (this.SelectedUsableObject != null)
						{
							this.SelectedUsableObject(usable);
						}
						onSelectedUsable.Invoke(usable);
					}
					else
					{
						DeselectTarget();
					}
				}
			}
			else
			{
				DeselectTarget();
			}
			lastHit = hitInfo;
		}

		protected virtual void DeselectTarget()
		{
			if (usable != null)
			{
				if (this.DeselectedUsableObject != null)
				{
					this.DeselectedUsableObject(usable);
				}
				onDeselectedUsable.Invoke(usable);
			}
			usable = null;
			selection = null;
			heading = string.Empty;
			useMessage = string.Empty;
		}

		protected bool IsUseButtonDown()
		{
			if (DialogueManager.IsDialogueSystemInputDisabled())
			{
				return false;
			}
			if (!string.IsNullOrEmpty(useButton) && DialogueManager.GetInputButtonDown(useButton))
			{
				clickedDownOn = selection;
			}
			if (useKey == KeyCode.None || !Input.GetKeyDown(useKey))
			{
				if (!string.IsNullOrEmpty(useButton) && Input.GetButtonUp(useButton))
				{
					return selection == clickedDownOn;
				}
				return false;
			}
			return true;
		}

		protected Vector3 GetSelectionPoint()
		{
			return selectAt switch
			{
				SelectAt.MousePosition => Input.mousePosition, 
				SelectAt.CustomPosition => CustomPosition, 
				_ => new Vector3(Screen.width / 2, Screen.height / 2), 
			};
		}

		public virtual void OnGUI()
		{
			if (!useDefaultGUI)
			{
				return;
			}
			SetGuiStyle();
			Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
			if (usable != null)
			{
				bool flag = distance <= usable.maxUseDistance;
				guiStyle.normal.textColor = (flag ? inRangeColor : outOfRangeColor);
				if (string.IsNullOrEmpty(heading))
				{
					heading = usable.GetName();
					useMessage = (string.IsNullOrEmpty(usable.overrideUseMessage) ? defaultUseMessage : usable.overrideUseMessage);
				}
				UnityGUITools.DrawText(rect, heading, guiStyle, textStyle, textStyleColor);
				UnityGUITools.DrawText(new Rect(0f, guiStyle.CalcSize(new GUIContent("Ay")).y, Screen.width, Screen.height), useMessage, guiStyle, textStyle, textStyleColor);
				Texture2D texture2D = (flag ? reticle.inRange : reticle.outOfRange);
				if (texture2D != null)
				{
					GUI.Label(new Rect(0.5f * ((float)Screen.width - reticle.width), 0.5f * ((float)Screen.height - reticle.height), reticle.width, reticle.height), texture2D);
				}
			}
		}

		protected void SetGuiStyle()
		{
			GUI.skin = UnityGUITools.GetValidGUISkin(guiSkin);
			if (guiStyle == null)
			{
				guiStyle = new GUIStyle(GUI.skin.FindStyle(guiStyleName) ?? GUI.skin.label);
				guiStyle.alignment = alignment;
			}
		}

		public virtual void OnDrawGizmos()
		{
			if (!debug)
			{
				return;
			}
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(lastRay.origin, lastRay.origin + lastRay.direction * maxSelectionDistance);
			if (raycastAll)
			{
				RaycastHit[] array = lastHits;
				for (int i = 0; i < array.Length; i++)
				{
					RaycastHit raycastHit = array[i];
					Gizmos.color = ((raycastHit.collider.GetComponent<Usable>() != null) ? Color.green : Color.red);
					Gizmos.DrawWireSphere(raycastHit.point, 0.2f);
				}
			}
			else if (lastHit.collider != null)
			{
				Gizmos.color = ((lastHit.collider.GetComponent<Usable>() != null) ? Color.green : Color.red);
				Gizmos.DrawWireSphere(lastHit.point, 0.2f);
			}
		}
	}
}
