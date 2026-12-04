using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class UnityUIResponseMenuControls : AbstractUIResponseMenuControls
	{
		[Serializable]
		public class AnimationTransitions
		{
			[Tooltip("To show the response menu panel, play this state/trigger.")]
			public string showTrigger = string.Empty;

			[Tooltip("To hide the response menu panel, play this state/trigger.")]
			public string hideTrigger = string.Empty;

			[Tooltip("Specifies whether Show Trigger and Hide Trigger are animator states or trigger parameters.")]
			public UIShowHideController.TransitionMode transitionMode;
		}

		[Serializable]
		public class AutonumberSettings
		{
			[Tooltip("Enable autonumbering of responses.")]
			public bool enabled;

			[Tooltip("Format for response button text, where {0} is the number and {1} is the menu text.")]
			public string format = "{0}. {1}";
		}

		[Tooltip("The panel containing the response menu controls. A panel is optional, but you may want one so you can include a background image, panel-wide effects, etc.")]
		public Graphic panel;

		[Tooltip("The PC portrait image to show during the response menu.")]
		public Image pcImage;

		[Tooltip("The label that will show the PC name.")]
		public Text pcName;

		[Tooltip("The reminder of the last subtitle.")]
		public UnityUISubtitleControls subtitleReminder;

		[Tooltip("The (optional) timer.")]
		public Slider timer;

		[Tooltip("Select the currently-focused response on timeout.")]
		public bool selectCurrentOnTimeout;

		[Tooltip("Design-time positioned response buttons")]
		public UnityUIResponseButton[] buttons;

		[Tooltip("Template from which to instantiate response buttons; optional to use instead of positioned buttons above")]
		public UnityUIResponseButton buttonTemplate;

		[Tooltip("If using Button Template, instantiated buttons are parented under this GameObject")]
		public Graphic buttonTemplateHolder;

		[Tooltip("Optional scrollbar if the instantiated button holder is in a scroll rect")]
		public Scrollbar buttonTemplateScrollbar;

		[Tooltip("Reset the scroll bar to this value when preparing the response menu")]
		public float buttonTemplateScrollbarResetValue = 1f;

		[Tooltip("Automatically set up explicit navigation for instantiated template buttons instead of using Automatic navigation")]
		public bool explicitNavigationForTemplateButtons = true;

		public AutonumberSettings autonumber = new AutonumberSettings();

		public AnimationTransitions animationTransitions = new AnimationTransitions();

		public UnityEvent onContentChanged = new UnityEvent();

		[HideInInspector]
		public List<GameObject> instantiatedButtons = new List<GameObject>();

		public Action TimeoutHandler;

		private UnityUITimer unityUITimer;

		private Texture2D pcPortraitTexture;

		private string pcPortraitName;

		private Animator animator;

		private bool lookedForAnimator;

		private bool isVisible;

		private bool isHiding;

		public override AbstractUISubtitleControls SubtitleReminder => subtitleReminder;

		public override void SetPCPortrait(Texture2D portraitTexture, string portraitName)
		{
			pcPortraitTexture = portraitTexture;
			pcPortraitName = portraitName;
		}

		public override void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			if (string.Equals(actorName, pcPortraitName))
			{
				Texture2D texture = (pcPortraitTexture = AbstractDialogueUI.GetValidPortraitTexture(actorName, portraitTexture));
				if (pcImage != null && DialogueManager.MasterDatabase.IsPlayer(actorName))
				{
					pcImage.sprite = UITools.CreateSprite(texture);
				}
			}
		}

		public override void SetActive(bool value)
		{
			try
			{
				SubtitleReminder.SetActive(value && SubtitleReminder.HasText);
				Tools.SetGameObjectActive(buttonTemplate, value: false);
				UnityUIResponseButton[] array = buttons;
				foreach (UnityUIResponseButton unityUIResponseButton in array)
				{
					if (unityUIResponseButton != null)
					{
						Tools.SetGameObjectActive(unityUIResponseButton, value && unityUIResponseButton.visible);
					}
				}
				Tools.SetGameObjectActive(timer, value: false);
				Tools.SetGameObjectActive(pcName, value);
				Tools.SetGameObjectActive(pcImage, value);
				if (value)
				{
					if (pcImage != null && pcPortraitTexture != null)
					{
						pcImage.sprite = UITools.CreateSprite(pcPortraitTexture);
					}
					if (pcName != null && pcPortraitName != null)
					{
						pcName.text = pcPortraitName;
					}
					Tools.SetGameObjectActive(panel, value: true);
					if (!isVisible && CanTriggerAnimation(animationTransitions.showTrigger))
					{
						switch (animationTransitions.transitionMode)
						{
						case UIShowHideController.TransitionMode.State:
							animator.Play(animationTransitions.showTrigger);
							break;
						case UIShowHideController.TransitionMode.Trigger:
							animator.SetTrigger(animationTransitions.showTrigger);
							break;
						}
					}
					if (explicitNavigationForTemplateButtons)
					{
						SetupTemplateButtonNavigation();
					}
				}
				else if (isVisible && CanTriggerAnimation(animationTransitions.hideTrigger))
				{
					switch (animationTransitions.transitionMode)
					{
					case UIShowHideController.TransitionMode.State:
						animator.Play(animationTransitions.hideTrigger);
						break;
					case UIShowHideController.TransitionMode.Trigger:
						animator.SetTrigger(animationTransitions.hideTrigger);
						break;
					}
					DialogueManager.Instance.StartCoroutine(DisableAfterAnimation(panel));
				}
				else if (!isHiding && panel != null)
				{
					Tools.SetGameObjectActive(panel, value: false);
				}
			}
			finally
			{
				isVisible = value;
			}
		}

		protected override void ClearResponseButtons()
		{
			DestroyInstantiatedButtons();
			if (buttons == null)
			{
				return;
			}
			for (int i = 0; i < buttons.Length; i++)
			{
				if (!(buttons[i] == null))
				{
					buttons[i].Reset();
					buttons[i].visible = showUnusedButtons;
				}
			}
		}

		protected override void SetResponseButtons(Response[] responses, Transform target)
		{
			DestroyInstantiatedButtons();
			if (buttons != null && responses != null)
			{
				int num = 0;
				for (int i = 0; i < responses.Length; i++)
				{
					if (responses[i].formattedText.position != -1)
					{
						int position = responses[i].formattedText.position;
						if (0 <= position && position < buttons.Length && buttons[position] != null)
						{
							SetResponseButton(buttons[position], responses[i], target, num++);
						}
						else
						{
							Debug.LogWarning("Dialogue System: Buttons list doesn't contain a button for position " + position);
						}
					}
				}
				if (buttonTemplate != null && buttonTemplateHolder != null)
				{
					if (buttonTemplateScrollbar != null)
					{
						buttonTemplateScrollbar.value = buttonTemplateScrollbarResetValue;
					}
					for (int j = 0; j < responses.Length; j++)
					{
						if (responses[j].formattedText.position != -1)
						{
							continue;
						}
						GameObject gameObject = UnityEngine.Object.Instantiate(buttonTemplate.gameObject);
						if (gameObject == null)
						{
							Debug.LogError(string.Format("{0}: Couldn't instantiate response button template", "Dialogue System"));
							continue;
						}
						instantiatedButtons.Add(gameObject);
						gameObject.transform.SetParent(buttonTemplateHolder.transform, worldPositionStays: false);
						gameObject.SetActive(value: true);
						UnityUIResponseButton component = gameObject.GetComponent<UnityUIResponseButton>();
						SetResponseButton(component, responses[j], target, num++);
						if (component != null)
						{
							gameObject.name = "Response: " + component.Text;
						}
					}
				}
				else if (buttonAlignment == ResponseButtonAlignment.ToFirst)
				{
					for (int k = 0; k < Mathf.Min(buttons.Length, responses.Length); k++)
					{
						if (responses[k].formattedText.position == -1)
						{
							int num2 = Mathf.Clamp(GetNextAvailableResponseButtonPosition(0, 1), 0, buttons.Length - 1);
							SetResponseButton(buttons[num2], responses[k], target, num++);
						}
					}
				}
				else
				{
					for (int num3 = Mathf.Min(buttons.Length, responses.Length) - 1; num3 >= 0; num3--)
					{
						if (responses[num3].formattedText.position == -1)
						{
							int num4 = Mathf.Clamp(GetNextAvailableResponseButtonPosition(buttons.Length - 1, -1), 0, buttons.Length - 1);
							SetResponseButton(buttons[num4], responses[num3], target, num++);
						}
					}
				}
			}
			NotifyContentChanged();
		}

		private void SetResponseButton(UnityUIResponseButton button, Response response, Transform target, int buttonNumber)
		{
			if (!(button != null))
			{
				return;
			}
			button.visible = true;
			button.clickable = response.enabled;
			button.target = target;
			if (response != null)
			{
				button.SetFormattedText(response.formattedText);
			}
			button.response = response;
			if (autonumber.enabled)
			{
				button.Text = string.Format(autonumber.format, buttonNumber + 1, button.Text);
				UIButtonKeyTrigger uIButtonKeyTrigger = button.GetComponent<UIButtonKeyTrigger>();
				if (uIButtonKeyTrigger == null)
				{
					uIButtonKeyTrigger = button.gameObject.AddComponent<UIButtonKeyTrigger>();
				}
				uIButtonKeyTrigger.key = (KeyCode)(49 + buttonNumber);
			}
		}

		private int GetNextAvailableResponseButtonPosition(int start, int direction)
		{
			if (buttons != null)
			{
				for (int i = start; 0 <= i && i < buttons.Length; i += direction)
				{
					if (!buttons[i].visible || buttons[i].response == null)
					{
						return i;
					}
				}
			}
			return 5;
		}

		private void SetupTemplateButtonNavigation()
		{
			for (int i = 0; i < instantiatedButtons.Count; i++)
			{
				Button button = instantiatedButtons[i].GetComponent<UnityUIResponseButton>().button;
				Button button2 = ((i == 0) ? null : instantiatedButtons[i - 1].GetComponent<UnityUIResponseButton>().button);
				Button button3 = ((i == instantiatedButtons.Count - 1) ? null : instantiatedButtons[i + 1].GetComponent<UnityUIResponseButton>().button);
				button.navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = button2,
					selectOnLeft = button2,
					selectOnDown = button3,
					selectOnRight = button3
				};
			}
		}

		public void DestroyInstantiatedButtons()
		{
			foreach (GameObject instantiatedButton in instantiatedButtons)
			{
				UnityEngine.Object.Destroy(instantiatedButton);
			}
			instantiatedButtons.Clear();
			NotifyContentChanged();
		}

		public void NotifyContentChanged()
		{
			onContentChanged.Invoke();
		}

		public override void StartTimer(float timeout)
		{
			if (!(timer != null))
			{
				return;
			}
			if (unityUITimer == null)
			{
				Tools.SetGameObjectActive(timer, value: true);
				unityUITimer = timer.GetComponent<UnityUITimer>();
				if (unityUITimer == null)
				{
					unityUITimer = timer.gameObject.AddComponent<UnityUITimer>();
				}
				Tools.SetGameObjectActive(timer, value: false);
			}
			if (unityUITimer != null)
			{
				Tools.SetGameObjectActive(timer, value: true);
				unityUITimer.StartCountdown(timeout, OnTimeout);
			}
			else if (DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: No UnityUITimer component found on timer", "Dialogue System"));
			}
		}

		public virtual void OnTimeout()
		{
			if (TimeoutHandler != null)
			{
				TimeoutHandler();
			}
			else
			{
				DefaultTimeoutHandler();
			}
		}

		public void DefaultTimeoutHandler()
		{
			if (selectCurrentOnTimeout)
			{
				UnityUIResponseButton unityUIResponseButton = EventSystem.current?.currentSelectedGameObject.GetComponent<UnityUIResponseButton>();
				if (unityUIResponseButton != null)
				{
					unityUIResponseButton.OnClick();
					return;
				}
			}
			DialogueManager.Instance.SendMessage("OnConversationTimeout");
		}

		public void AutoFocus(GameObject lastSelection = null, bool allowStealFocus = true)
		{
			if (EventSystem.current == null)
			{
				return;
			}
			GameObject currentSelection = EventSystem.current.currentSelectedGameObject;
			if (currentSelection == null)
			{
				currentSelection = lastSelection;
				EventSystem.current.SetSelectedGameObject(lastSelection);
			}
			if ((currentSelection != null && !allowStealFocus) || instantiatedButtons.Find((GameObject x) => x.gameObject == currentSelection) != null)
			{
				return;
			}
			for (int num = 0; num < buttons.Length; num++)
			{
				if (buttons[num] != null && buttons[num].gameObject == currentSelection)
				{
					return;
				}
			}
			if (instantiatedButtons.Count > 0)
			{
				UITools.Select(instantiatedButtons[0].GetComponent<Button>(), allowStealFocus);
				return;
			}
			for (int num2 = 0; num2 < buttons.Length; num2++)
			{
				if (buttons[num2] != null && buttons[num2].clickable)
				{
					UITools.Select(buttons[num2].button, allowStealFocus);
					break;
				}
			}
		}

		private bool CanTriggerAnimation(string triggerName)
		{
			if (CanTriggerAnimations())
			{
				return !string.IsNullOrEmpty(triggerName);
			}
			return false;
		}

		private bool CanTriggerAnimations()
		{
			if (animator == null && !lookedForAnimator)
			{
				lookedForAnimator = true;
				if (panel != null)
				{
					animator = panel.GetComponentInParent<Animator>();
				}
			}
			if (animator != null)
			{
				return animationTransitions != null;
			}
			return false;
		}

		private IEnumerator DisableAfterAnimation(Graphic panel)
		{
			isHiding = true;
			if (animator != null)
			{
				float maxWaitDuration = UIShowHideController.maxWaitDuration;
				float timeout = Time.realtimeSinceStartup + maxWaitDuration;
				int oldHashId = UITools.GetAnimatorNameHash(animator.GetCurrentAnimatorStateInfo(0));
				while (UITools.GetAnimatorNameHash(animator.GetCurrentAnimatorStateInfo(0)) == oldHashId && Time.realtimeSinceStartup < timeout)
				{
					yield return null;
				}
				yield return DialogueManager.Instance.StartCoroutine(DialogueTime.WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length));
			}
			isHiding = false;
			if (panel != null)
			{
				Tools.SetGameObjectActive(panel, value: false);
			}
		}
	}
}
