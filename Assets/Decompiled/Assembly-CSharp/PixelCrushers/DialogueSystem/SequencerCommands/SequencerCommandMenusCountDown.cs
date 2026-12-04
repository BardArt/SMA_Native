using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandMenusCountDown : SequencerCommand
	{
		private string[] m_originalText;

		private float m_startTime;

		private float m_duration;

		public void Start()
		{
			try
			{
				m_duration = GetParameterAsFloat(0, 5f);
				m_startTime = Time.time;
				m_originalText = Singleton<DialogueSystemCurrentLine>.instance.currentResponses.Select((Response r) => r.formattedText.text).ToArray();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				Stop();
			}
		}

		public void Update()
		{
			try
			{
				IReadOnlyList<Response> currentResponses = Singleton<DialogueSystemCurrentLine>.instance.currentResponses;
				if (currentResponses == null)
				{
					Stop();
					return;
				}
				float num = Time.time - m_startTime;
				int num2 = Mathf.CeilToInt(m_duration - num);
				int num3 = Mathf.Min(m_originalText.Length, currentResponses.Count);
				for (int i = 0; i < num3; i++)
				{
					currentResponses[i].formattedText.text = m_originalText[i] + " (" + num2 + ")";
				}
				UnityUIDialogueUI unityUIDialogueUI = DialogueManager.DialogueUI as UnityUIDialogueUI;
				if (unityUIDialogueUI != null)
				{
					UnityUIResponseMenuControls responseMenu = unityUIDialogueUI.dialogue.responseMenu;
					for (int j = 0; j < currentResponses.Count; j++)
					{
						string text = m_originalText[j] + " (" + num2 + ")";
						currentResponses[j].formattedText.text = text;
						if (j >= responseMenu.instantiatedButtons.Count)
						{
							continue;
						}
						GameObject gameObject = responseMenu.instantiatedButtons[j];
						if (gameObject != null)
						{
							UnityUIResponseButton component = gameObject.GetComponent<UnityUIResponseButton>();
							if (component != null && component.label != null)
							{
								component.label.text = text;
							}
						}
					}
				}
				if (num > m_duration)
				{
					Stop();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				Stop();
			}
		}

		public void OnDestroy()
		{
		}
	}
}
