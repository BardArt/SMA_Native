using System;
using System.Collections.Generic;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[RequireComponent(typeof(DialogueSystemEvents))]
	public class DialogueSystemCurrentLine : Singleton<DialogueSystemCurrentLine>
	{
		private DialogueSystemEvents m_DialogueSystemEvents;

		public string formatedText;

		public string formatedTextLocalizado;

		public string formatedTextAndModfied;

		public DialogueEntry currentEntry;

		private Response[] m_currentResponses;

		private StringBuilder m_resultTEMP = new StringBuilder();

		private SimplePoolDeClearables<TextoPronunciable> poolTextoPronunciable = new SimplePoolDeClearables<TextoPronunciable>();

		public DialogueSystemEvents dialogueSystemEvents => m_DialogueSystemEvents;

		public IReadOnlyList<Response> currentResponses => m_currentResponses;

		protected override void DoAwake()
		{
			Singleton<DialogueSystemCurrentLine>.TryIniciar();
			base.DoAwake();
			m_DialogueSystemEvents.conversationEvents.onConversationEnd.AddListener(OnConversationEnd);
			m_DialogueSystemEvents.conversationEvents.onConversationLine.AddListener(OnConversationLine);
			m_DialogueSystemEvents.conversationEvents.onConversationResponseMenu.AddListener(OnConversationResponseMenu);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_DialogueSystemEvents?.conversationEvents?.onConversationEnd.RemoveListener(OnConversationEnd);
			m_DialogueSystemEvents?.conversationEvents?.onConversationLine.RemoveListener(OnConversationLine);
			m_DialogueSystemEvents?.conversationEvents?.onConversationResponseMenu.RemoveListener(OnConversationResponseMenu);
		}

		private void OnConversationLine(Subtitle sub)
		{
			formatedTextLocalizado = string.Empty;
			currentEntry = sub.dialogueEntry;
			formatedText = sub.formattedText.text;
			string defaultDialogueText = currentEntry.DefaultDialogueText;
			Sexo hablando = currentEntry.ActorID switch
			{
				1 => Sexo.masculino, 
				2 => Sexo.femenino, 
				_ => throw new ArgumentOutOfRangeException(currentEntry.ActorID.ToString()), 
			};
			Singleton<DialogueSystemLocalization>.instance.GetTextLocalizedNonFormatted(defaultDialogueText, currentEntry.conversationID, currentEntry.id, dialogueOrMenu: true, hablando, out var _, out var nonFromatedLocalizedText);
			bool flag = true;
			if (!string.IsNullOrWhiteSpace(nonFromatedLocalizedText))
			{
				FormattedText formattedText = FormattedText.Parse(nonFromatedLocalizedText, DialogueManager.MasterDatabase.emphasisSettings);
				sub.formattedText.text = (formatedTextLocalizado = formattedText.text);
				flag = false;
			}
			ICharacterGestuable componentEnRoot = sub.speakerInfo.transform.GetComponentEnRoot<ICharacterGestuable>();
			if (componentEnRoot == null)
			{
				formatedTextAndModfied = formatedText;
				return;
			}
			if (!string.IsNullOrEmpty(formatedText) && componentEnRoot.estadoDeBocaPorUser != CharacterEstadoDeBoca.None)
			{
				TextoPronunciable textoPronunciable = null;
				try
				{
					textoPronunciable = DecoDeTexto.Decodificar(formatedText, poolTextoPronunciable);
					textoPronunciable.ObtenerTextoAlterado(m_resultTEMP, componentEnRoot.estadoDeBocaPorUser);
					formatedTextAndModfied = m_resultTEMP.ToString();
					if (flag)
					{
						sub.formattedText.text = formatedTextAndModfied;
					}
					return;
				}
				catch (Exception exception)
				{
					Debug.LogException(exception, this);
					formatedTextAndModfied = formatedText;
					return;
				}
				finally
				{
					if (textoPronunciable != null)
					{
						poolTextoPronunciable.ReturnItem(textoPronunciable);
					}
					m_resultTEMP.Clear();
				}
			}
			formatedTextAndModfied = formatedText;
		}

		private void OnConversationResponseMenu(Response[] responses)
		{
			m_currentResponses = responses;
			foreach (Response response in responses)
			{
				DialogueEntry destinationEntry = response.destinationEntry;
				string defaultMenuText = response.destinationEntry.DefaultMenuText;
				Sexo hablando = destinationEntry.ActorID switch
				{
					1 => Sexo.masculino, 
					2 => Sexo.femenino, 
					_ => throw new ArgumentOutOfRangeException(destinationEntry.ActorID.ToString()), 
				};
				Singleton<DialogueSystemLocalization>.instance.GetTextLocalizedNonFormatted(defaultMenuText, destinationEntry.conversationID, destinationEntry.id, dialogueOrMenu: false, hablando, out var _, out var nonFromatedLocalizedText);
				if (!string.IsNullOrWhiteSpace(nonFromatedLocalizedText))
				{
					FormattedText formattedText = FormattedText.Parse(nonFromatedLocalizedText, DialogueManager.MasterDatabase.emphasisSettings);
					response.formattedText.text = formattedText.text;
				}
			}
		}

		private void OnConversationEnd(Transform actor)
		{
			currentEntry = null;
			m_currentResponses = null;
		}

		protected override void Initiating()
		{
			base.Initiating();
			esGlobal = false;
		}

		protected override void InitData(bool esEditorTime)
		{
			m_DialogueSystemEvents = GetComponent<DialogueSystemEvents>();
			if (m_DialogueSystemEvents == null)
			{
				throw new ArgumentNullException("m_DialogueSystemEvents", "m_DialogueSystemEvents null reference.");
			}
		}

		private void GetID(Subtitle sub)
		{
			_ = sub.dialogueEntry.id;
			_ = sub.dialogueEntry.conversationID;
		}
	}
}
