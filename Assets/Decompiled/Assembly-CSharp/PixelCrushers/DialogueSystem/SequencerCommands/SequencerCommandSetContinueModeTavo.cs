using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandSetContinueModeTavo : SequencerCommand
	{
		private static List<UnityUIContinueButtonFastForward> m_temp = new List<UnityUIContinueButtonFastForward>();

		private static List<UnityUIContinueButtonFastForwardTValle> m_temp2 = new List<UnityUIContinueButtonFastForwardTValle>();

		public void Start()
		{
			try
			{
				SetContinueMode(GetParameterAsBool(0, defaultValue: true));
			}
			finally
			{
				Stop();
			}
		}

		public static bool GetContinueMode()
		{
			return DialogueManager.Instance.displaySettings.subtitleSettings.continueButton == DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforeResponseMenu;
		}

		public static void SetContinueMode(bool @continue)
		{
			if (@continue)
			{
				DialogueManager.Instance.displaySettings.subtitleSettings.continueButton = DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforeResponseMenu;
				ApplyToBotones(enabled: true);
			}
			else
			{
				DialogueManager.Instance.displaySettings.subtitleSettings.continueButton = DisplaySettings.SubtitleSettings.ContinueButtonMode.Never;
				ApplyToBotones(enabled: false);
			}
		}

		public static void ApplyToBotones(bool enabled)
		{
			try
			{
				Transform obj = DialogueManager.Instance.transform;
				obj.GetComponentsInChildren(includeInactive: true, m_temp);
				obj.GetComponentsInChildren(includeInactive: true, m_temp2);
				foreach (UnityUIContinueButtonFastForward item in m_temp)
				{
					item.gameObject.SetActive(enabled);
				}
				foreach (UnityUIContinueButtonFastForwardTValle item2 in m_temp2)
				{
					item2.gameObject.SetActive(enabled);
				}
			}
			finally
			{
				m_temp.Clear();
				m_temp2.Clear();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
