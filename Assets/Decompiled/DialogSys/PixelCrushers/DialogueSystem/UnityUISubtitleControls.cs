using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class UnityUISubtitleControls : AbstractUISubtitleControls
	{
		[Serializable]
		public class AnimationTransitions
		{
			[Tooltip("To show the subtitle, play this state/trigger.")]
			public string showTrigger = string.Empty;

			[Tooltip("To hide the subtitle, play this state/trigger.")]
			public string hideTrigger = string.Empty;

			[Tooltip("Specifies whether Show Trigger and Hide Trigger are animator states or trigger parameters.")]
			public UIShowHideController.TransitionMode transitionMode;
		}

		[Tooltip("Optional panel for the subtitle elements")]
		public Graphic panel;

		[Tooltip("Subtitle text")]
		public Text line;

		[Tooltip("Optional image for speaker's portrait")]
		public Image portraitImage;

		[Tooltip("Optional label for speaker's name")]
		public Text portraitName;

		[Tooltip("Optional continue button; configure OnClick to invoke dialogue UI's OnContinue method")]
		public Button continueButton;

		[Tooltip("Ignore RPGMaker-style pause codes")]
		public bool ignorePauseCodes;

		[Tooltip("Optional animation transitions; panel should have an Animator")]
		public AnimationTransitions animationTransitions = new AnimationTransitions();

		[Tooltip("Never hide this subtitle panel")]
		public bool alwaysVisible;

		private bool haveSavedOriginalColor;

		private Color originalColor = Color.white;

		private UIShowHideController showHideController;

		public override bool HasText
		{
			get
			{
				if (line != null)
				{
					return !string.IsNullOrEmpty(line.text);
				}
				return false;
			}
		}

		public override void SetActive(bool value)
		{
			if (value || alwaysVisible)
			{
				ShowPanel();
			}
			else
			{
				HidePanel();
			}
		}

		private void ShowPanel()
		{
			ShowControls();
			CheckShowHideController();
			showHideController.Show(animationTransitions.showTrigger, pauseAfterAnimation: false, null);
		}

		private void HidePanel()
		{
			CheckShowHideController();
			showHideController.Hide(animationTransitions.hideTrigger, HideControls);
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
			Tools.SetGameObjectActive(line, value: true);
			Tools.SetGameObjectActive(portraitImage, value: true);
			Tools.SetGameObjectActive(portraitName, value: true);
			Tools.SetGameObjectActive(continueButton, value: true);
		}

		private void HideControls()
		{
			Tools.SetGameObjectActive(line, alwaysVisible);
			Tools.SetGameObjectActive(portraitImage, alwaysVisible);
			Tools.SetGameObjectActive(portraitName, alwaysVisible);
			Tools.SetGameObjectActive(continueButton, alwaysVisible);
		}

		public override void ShowContinueButton()
		{
			Tools.SetGameObjectActive(continueButton, value: true);
		}

		public override void HideContinueButton()
		{
			Tools.SetGameObjectActive(continueButton, value: false);
		}

		public override void ShowSubtitle(Subtitle subtitle)
		{
			if (subtitle != null && !string.IsNullOrEmpty(subtitle.formattedText.text))
			{
				currentSubtitle = subtitle;
				Show();
				SetSubtitle(subtitle);
			}
			else
			{
				currentSubtitle = null;
				Hide();
				ClearSubtitle();
			}
		}

		public override void SetSubtitle(Subtitle subtitle)
		{
			if (subtitle != null && !string.IsNullOrEmpty(subtitle.formattedText.text))
			{
				if (portraitImage != null)
				{
					portraitImage.sprite = UITools.CreateSprite(subtitle.GetSpeakerPortrait());
				}
				if (portraitName != null)
				{
					portraitName.text = subtitle.speakerInfo.Name;
					UITools.SendTextChangeMessage(portraitName);
				}
				if (line != null)
				{
					UnityUITypewriterEffect component = line.GetComponent<UnityUITypewriterEffect>();
					if (component != null && component.enabled)
					{
						component.Stop();
						component.playOnEnable = false;
					}
					SetFormattedText(line, subtitle.formattedText);
					if (component != null && component.enabled)
					{
						component.PlayText(subtitle.formattedText.text);
					}
				}
				Show();
				if (alwaysVisible && line != null)
				{
					UnityUITypewriterEffect component2 = line.GetComponent<UnityUITypewriterEffect>();
					if (component2 != null)
					{
						component2.OnEnable();
					}
				}
			}
			else
			{
				if (line != null && subtitle != null)
				{
					SetFormattedText(line, subtitle.formattedText);
				}
				Hide();
			}
		}

		public override void ClearSubtitle()
		{
			SetFormattedText(line, null);
		}

		private void SetFormattedText(Text label, FormattedText formattedText)
		{
			if (!(label != null))
			{
				return;
			}
			if (formattedText != null)
			{
				string text = UITools.GetUIFormattedText(formattedText);
				if (ignorePauseCodes)
				{
					text = UnityUITypewriterEffect.StripRPGMakerCodes(text);
				}
				label.text = text;
				UITools.SendTextChangeMessage(label);
				if (!haveSavedOriginalColor)
				{
					originalColor = label.color;
					haveSavedOriginalColor = true;
				}
				label.color = ((formattedText.emphases.Length != 0) ? formattedText.emphases[0].color : originalColor);
			}
			else
			{
				label.text = string.Empty;
			}
		}

		public override void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			if (currentSubtitle != null && string.Equals(currentSubtitle.speakerInfo.nameInDatabase, actorName) && portraitImage != null)
			{
				portraitImage.sprite = UITools.CreateSprite(AbstractDialogueUI.GetValidPortraitTexture(actorName, portraitTexture));
			}
		}

		public void AutoFocus(bool allowStealFocus = true)
		{
			UITools.Select(continueButton, allowStealFocus);
		}
	}
}
