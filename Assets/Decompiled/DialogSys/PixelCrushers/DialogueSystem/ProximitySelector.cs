using System;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem.UnityGUI;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/proximity_selector.html")]
	[AddComponentMenu("Dialogue System/Actor/Player/Proximity Selector")]
	public class ProximitySelector : MonoBehaviour
	{
		[Serializable]
		public class Reticle
		{
			public Texture2D inRange;

			public Texture2D outOfRange;

			public float width = 64f;

			public float height = 64f;
		}

		[Tooltip("Use a default OnGUI to display selection message and targeting reticle.")]
		public bool useDefaultGUI = true;

		[Tooltip("GUI skin to use for the target's information (name and use message).")]
		public GUISkin guiSkin;

		[Tooltip("Name of the GUI style in the skin.")]
		public string guiStyleName = "label";

		public TextAnchor alignment = TextAnchor.UpperCenter;

		[Tooltip("Color of the information labels when the target is in range.")]
		public Color color = Color.yellow;

		public TextStyle textStyle = TextStyle.Shadow;

		[Tooltip("Color of the text style's outline or shadow.")]
		public Color textStyleColor = Color.black;

		[Tooltip("Default use message. This can be overridden in the target's Usable component.")]
		public string defaultUseMessage = "(spacebar to interact)";

		[Tooltip("Key that sends an OnUse message.")]
		public KeyCode useKey = KeyCode.Space;

		[Tooltip("Input button that sends an OnUse message.")]
		public string useButton = "Fire2";

		[Tooltip("Enable touch triggering.")]
		public bool enableTouch;

		public ScaledRect touchArea = new ScaledRect(ScaledRect.empty);

		[Tooltip("Broadcast OnUse message to Usable object's children.")]
		public bool broadcastToChildren = true;

		[Tooltip("Actor transform to send with OnUse. Defaults to this transform.")]
		public Transform actorTransform;

		public UsableUnityEvent onSelectedUsable = new UsableUnityEvent();

		public UsableUnityEvent onDeselectedUsable = new UsableUnityEvent();

		private List<Usable> usablesInRange = new List<Usable>();

		private Usable currentUsable;

		private string currentHeading = string.Empty;

		private string currentUseMessage = string.Empty;

		private GUIStyle guiStyle;

		private const float MinTimeBetweenUseButton = 0.5f;

		private float timeToEnableUseButton;

		public Usable CurrentUsable => currentUsable;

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

		public void OnConversationEnd(Transform actor)
		{
			timeToEnableUseButton = Time.time + 0.5f;
		}

		private void Update()
		{
			if (!base.enabled || Time.timeScale <= 0f)
			{
				return;
			}
			if (DialogueManager.IsConversationActive)
			{
				timeToEnableUseButton = Time.time + 0.5f;
			}
			if (IsUseButtonDown() && currentUsable != null && Time.time >= timeToEnableUseButton)
			{
				Transform transform = ((actorTransform != null) ? actorTransform : base.transform);
				if (broadcastToChildren)
				{
					currentUsable.gameObject.BroadcastMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					currentUsable.gameObject.SendMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		private bool IsUseButtonDown()
		{
			if (DialogueManager.IsDialogueSystemInputDisabled())
			{
				return false;
			}
			if (enableTouch && IsTouchDown())
			{
				return true;
			}
			if (useKey == KeyCode.None || !Input.GetKeyDown(useKey))
			{
				if (!string.IsNullOrEmpty(useButton))
				{
					return Input.GetButtonUp(useButton);
				}
				return false;
			}
			return true;
		}

		private bool IsTouchDown()
		{
			if (Input.touchCount >= 1)
			{
				Touch[] touches = Input.touches;
				for (int i = 0; i < touches.Length; i++)
				{
					Touch touch = touches[i];
					Vector2 point = new Vector2(touch.position.x, (float)Screen.height - touch.position.y);
					if (touchArea.GetPixelRect().Contains(point))
					{
						return true;
					}
				}
			}
			return false;
		}

		private void OnTriggerEnter(Collider other)
		{
			CheckTriggerEnter(other.gameObject);
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			CheckTriggerEnter(other.gameObject);
		}

		private void OnTriggerExit(Collider other)
		{
			CheckTriggerExit(other.gameObject);
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			CheckTriggerExit(other.gameObject);
		}

		private void CheckTriggerEnter(GameObject other)
		{
			Usable component = other.GetComponent<Usable>();
			if (component != null)
			{
				SetCurrentUsable(component);
				if (!usablesInRange.Contains(component))
				{
					usablesInRange.Add(component);
				}
				if (this.SelectedUsableObject != null)
				{
					this.SelectedUsableObject(component);
				}
				onSelectedUsable.Invoke(component);
			}
		}

		private void CheckTriggerExit(GameObject other)
		{
			Usable component = other.GetComponent<Usable>();
			if (!(component != null))
			{
				return;
			}
			if (usablesInRange.Contains(component))
			{
				usablesInRange.Remove(component);
			}
			if (!(currentUsable == component))
			{
				return;
			}
			if (this.DeselectedUsableObject != null)
			{
				this.DeselectedUsableObject(component);
			}
			onDeselectedUsable.Invoke(component);
			Usable usable = null;
			if (usablesInRange.Count > 0)
			{
				usable = usablesInRange[0];
				if (this.SelectedUsableObject != null)
				{
					this.SelectedUsableObject(usable);
				}
				onSelectedUsable.Invoke(component);
			}
			SetCurrentUsable(usable);
		}

		private void SetCurrentUsable(Usable usable)
		{
			currentUsable = usable;
			if (usable != null)
			{
				currentHeading = currentUsable.GetName();
				currentUseMessage = (string.IsNullOrEmpty(currentUsable.overrideUseMessage) ? defaultUseMessage : currentUsable.overrideUseMessage);
			}
			else
			{
				currentHeading = string.Empty;
				currentUseMessage = string.Empty;
			}
		}

		public virtual void OnGUI()
		{
			if (useDefaultGUI)
			{
				SetGuiStyle();
				Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
				if (currentUsable != null)
				{
					UnityGUITools.DrawText(rect, currentHeading, guiStyle, textStyle, textStyleColor);
					UnityGUITools.DrawText(new Rect(0f, guiStyle.CalcSize(new GUIContent("Ay")).y, Screen.width, Screen.height), currentUseMessage, guiStyle, textStyle, textStyleColor);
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
				guiStyle.normal.textColor = color;
			}
		}
	}
}
