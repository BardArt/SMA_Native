using PixelCrushers.DialogueSystem;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_bark_u_i.html")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Bark/Unity UI Bark UI Tavo")]
	public class UnityUIBarkUITValle : UnityUIBarkUI_TValle, ICharacterBarkUI
	{
		public TextMeshProUGUI barkTextSegundario;

		TextMeshProUGUI ICharacterBarkUI.barkText => barkText;

		TextMeshProUGUI ICharacterBarkUI.nameText => nameText;

		public bool ShouldShowText()
		{
			bool num = textDisplaySetting == BarkSubtitleSetting.Show || (textDisplaySetting == BarkSubtitleSetting.SameAsDialogueManager && DialogueManager.DisplaySettings.subtitleSettings.showNPCSubtitlesDuringLine);
			bool flag = true;
			return num && flag;
		}

		public bool ShouldShowText(string subtitle)
		{
			bool num = textDisplaySetting == BarkSubtitleSetting.Show || (textDisplaySetting == BarkSubtitleSetting.SameAsDialogueManager && DialogueManager.DisplaySettings.subtitleSettings.showNPCSubtitlesDuringLine);
			bool flag = !string.IsNullOrEmpty(subtitle);
			return num && flag;
		}

		public bool Bark(string subtitle, string speakerName = "NONE")
		{
			if (ShouldShowText(subtitle))
			{
				SetUIElementsActive(value: false);
				string text = subtitle;
				if (includeName)
				{
					if (nameText != null)
					{
						nameText.text = speakerName;
					}
					else
					{
						text = $"{text}: {subtitle}";
					}
				}
				if (barkText != null)
				{
					barkText.text = text;
				}
				SetUIElementsActive(value: true);
				if (CanTriggerAnimations() && !string.IsNullOrEmpty(animationTransitions.showTrigger))
				{
					animator.SetTrigger(animationTransitions.showTrigger);
				}
				CancelInvoke("Hide");
				float num = (Mathf.Approximately(0f, duration) ? DialogueManager.GetBarkDuration(text) : duration);
				if (!waitUntilSequenceEnds && !waitForContinueButton)
				{
					Invoke("Hide", num);
				}
				doneTime = DialogueTime.time + num;
				return true;
			}
			return false;
		}

		public bool BarkPermanente(string subtitlePrimario, string subtitleSegundario, string speakerName = "NONE")
		{
			if (ShouldShowText(subtitlePrimario))
			{
				SetUIElementsActive(value: false);
				string text = subtitlePrimario;
				if (includeName)
				{
					if (nameText != null)
					{
						nameText.text = speakerName;
					}
					else
					{
						text = $"{text}: {subtitlePrimario}";
					}
				}
				if (barkText != null)
				{
					barkText.text = text;
				}
				if (barkTextSegundario != null)
				{
					barkTextSegundario.text = subtitleSegundario;
				}
				SetUIElementsActive(value: true);
				if (CanTriggerAnimations() && !string.IsNullOrEmpty(animationTransitions.showTrigger))
				{
					animator.SetTrigger(animationTransitions.showTrigger);
				}
				CancelInvoke("Hide");
				doneTime = float.MaxValue;
				return true;
			}
			return false;
		}

		protected override void SetUIElementsActive(bool value)
		{
			base.SetUIElementsActive(value);
			if (barkTextSegundario != null && barkTextSegundario.gameObject != base.gameObject)
			{
				barkTextSegundario.gameObject.SetActive(value);
			}
		}
	}
}
