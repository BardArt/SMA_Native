using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class UnityUIAlertControls : AbstractUIAlertControls
	{
		[Serializable]
		public class AnimationTransitions
		{
			[Tooltip("To show the alert panel, play this state/trigger.")]
			public string showTrigger = "Show";

			[Tooltip("To hide the alert panel, play this state/trigger.")]
			public string hideTrigger = "Hide";

			[Tooltip("Specifies whether Show Trigger and Hide Trigger are animator states or trigger parameters.")]
			public UIShowHideController.TransitionMode transitionMode;
		}

		[Tooltip("Optional panel containing the alert line; can contain other doodads and effects, too")]
		public Graphic panel;

		[Tooltip("Shows the alert message text")]
		public Text line;

		[Tooltip("Optional continue button; configure OnClick to invoke dialogue UI's OnContinue method")]
		public Button continueButton;

		[Tooltip("Wait for previous alerts to finish before showing new alert; if unticked, new alerts replace old")]
		public bool queueAlerts;

		[Tooltip("Wait for the previous alert's Hide animation to finish before showing the next queued alert")]
		public bool waitForHideAnimation;

		[Tooltip("Optional animation transitions; panel should have an Animator")]
		public AnimationTransitions animationTransitions = new AnimationTransitions();

		private bool isVisible;

		private bool isHiding;

		private UIShowHideController showHideController;

		public override bool IsVisible => isVisible;

		public bool IsHiding => isHiding;

		public override void SetActive(bool value)
		{
			try
			{
				if (value)
				{
					ShowPanel();
				}
				else
				{
					HidePanel();
				}
			}
			finally
			{
				isVisible = value;
			}
		}

		private void ShowPanel()
		{
			ShowControls();
			CheckShowHideController();
			showHideController.ClearTrigger(animationTransitions.hideTrigger);
			showHideController.Show(animationTransitions.showTrigger, pauseAfterAnimation: false, null);
			isVisible = true;
		}

		private void HidePanel()
		{
			CheckShowHideController();
			showHideController.ClearTrigger(animationTransitions.showTrigger);
			if (isVisible)
			{
				isHiding = true;
				showHideController.Hide(animationTransitions.hideTrigger, HideControls);
			}
			else
			{
				HideControls();
			}
		}

		private void CheckShowHideController()
		{
			if (showHideController == null)
			{
				showHideController = new UIShowHideController(null, panel, animationTransitions.transitionMode);
			}
		}

		private void ShowControls()
		{
			Tools.SetGameObjectActive(panel, value: true);
			Tools.SetGameObjectActive(line, value: true);
		}

		private void HideControls()
		{
			isHiding = false;
			Tools.SetGameObjectActive(panel, value: false);
			Tools.SetGameObjectActive(line, value: false);
		}

		public override void SetMessage(string message, float duration)
		{
			if (line != null)
			{
				line.text = FormattedText.Parse(message, DialogueManager.MasterDatabase.emphasisSettings).text;
			}
		}

		public void AutoFocus(bool allowStealFocus = true)
		{
			UITools.Select(continueButton, allowStealFocus);
		}
	}
}
