using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class UnityUIDialogueControls : AbstractDialogueUIControls
	{
		[Serializable]
		public class AnimationTransitions
		{
			[Tooltip("To show the dialogue panel, play this state/trigger.")]
			public string showTrigger = "Show";

			[Tooltip("To hide the dialogue panel, play this state/trigger.")]
			public string hideTrigger = "Hide";

			[Tooltip("Specifies whether Show Trigger and Hide Trigger are animator states or trigger parameters.")]
			public UIShowHideController.TransitionMode transitionMode;
		}

		[Tooltip("Panel containing the entire conversation UI")]
		public Graphic panel;

		public UnityUISubtitleControls npcSubtitle;

		public UnityUISubtitleControls pcSubtitle;

		public UnityUIResponseMenuControls responseMenu;

		[Tooltip("Optional animation transitions; panel should have an Animator")]
		public AnimationTransitions animationTransitions = new AnimationTransitions();

		private bool isVisible;

		private UIShowHideController showHideController;

		public override AbstractUISubtitleControls NPCSubtitle => npcSubtitle;

		public override AbstractUISubtitleControls PCSubtitle => pcSubtitle;

		public override AbstractUIResponseMenuControls ResponseMenu => responseMenu;

		public override void SetActive(bool value)
		{
			try
			{
				if (value)
				{
					base.SetActive(value: true);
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

		public override void ShowPanel()
		{
			ShowControls();
			if (!isVisible)
			{
				isVisible = true;
				CheckShowHideController();
				showHideController.ClearTrigger(animationTransitions.hideTrigger);
				showHideController.Show(animationTransitions.showTrigger, pauseAfterAnimation: false, null);
			}
		}

		private void HidePanel()
		{
			if (isVisible)
			{
				CheckShowHideController();
				showHideController.ClearTrigger(animationTransitions.showTrigger);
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
			if (panel != null)
			{
				Tools.SetGameObjectActive(panel, value: true);
			}
		}

		private void HideControls()
		{
			if (panel != null)
			{
				Tools.SetGameObjectActive(panel, value: false);
			}
			base.SetActive(value: false);
			isVisible = false;
		}
	}
}
