using System;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts
{
	public abstract class StartConversacionPorEmocionBase : AplicableCustomMonobehaviour
	{
		protected Character m_character;

		protected ICharacterConversador m_CharacterPuedeConversar;

		protected bool conversando
		{
			get
			{
				if (DialogueManager.IsConversationActive)
				{
					Transform currentActor = DialogueManager.CurrentActor;
					Transform currentConversant = DialogueManager.CurrentConversant;
					if ((currentConversant != null && currentConversant.IsChildOf(m_character.transform)) || (currentActor != null && currentActor.IsChildOf(m_character.transform)))
					{
						return true;
					}
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_CharacterPuedeConversar = m_character.GetComponentInChildren<ICharacterConversador>();
		}

		protected abstract void OnStartingConversacion(out string conversacion);

		protected void StartConversacion()
		{
			OnStartingConversacion(out var conversacion);
			if (!string.IsNullOrWhiteSpace(conversacion))
			{
				m_character.TrySerConversarzado(MainChar.current, conversacion);
			}
		}
	}
}
