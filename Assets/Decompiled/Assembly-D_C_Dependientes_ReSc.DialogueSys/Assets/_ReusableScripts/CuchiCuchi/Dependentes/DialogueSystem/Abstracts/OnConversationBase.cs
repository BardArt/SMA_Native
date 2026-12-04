using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Abstracts
{
	public abstract class OnConversationBase : MonoBehaviour
	{
		public bool soloSiEsCurrentActor;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_currentActor;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_currentConversant;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_enconversacion;

		public bool enConversacion => m_enconversacion;

		protected void OnEnable()
		{
			if (!Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				Debug.LogWarning("No hay MainDialogueSystemEvents en scena");
				return;
			}
			DialogueSystemEvents dialogueSystemEvents = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents;
			dialogueSystemEvents.conversationEvents.onConversationStart.AddListener(onConversationStart);
			dialogueSystemEvents.conversationEvents.onConversationEnd.AddListener(onConversationEnds);
			if (DialogueManager.IsConversationActive)
			{
				onConversationStart(DialogueManager.CurrentActor);
			}
		}

		protected void OnDisable()
		{
			if (Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				DialogueSystemEvents dialogueSystemEvents = Singleton<MainDialogueSystemEvents>.instance.dialogueSystemEvents;
				dialogueSystemEvents.conversationEvents.onConversationStart.RemoveListener(onConversationStart);
				dialogueSystemEvents.conversationEvents.onConversationEnd.RemoveListener(onConversationEnds);
				if (m_enconversacion)
				{
					OnEndC();
				}
			}
		}

		private bool isCurrentActor()
		{
			if (!soloSiEsCurrentActor)
			{
				return true;
			}
			Transform currentActor = DialogueManager.CurrentActor;
			Transform currentConversant = DialogueManager.CurrentConversant;
			Transform parent = ObtenerCurrentActor();
			if (!currentActor.IsChildOf(parent))
			{
				return currentConversant.IsChildOf(parent);
			}
			return true;
		}

		private void onConversationStart(Transform actor)
		{
			if (isCurrentActor())
			{
				if (m_enconversacion)
				{
					OnEndC();
				}
				OnStartC();
			}
		}

		private void onConversationEnds(Transform actor)
		{
			if (m_enconversacion)
			{
				OnEndC();
			}
		}

		private void OnStartC()
		{
			m_currentActor = DialogueManager.CurrentActor;
			m_currentConversant = DialogueManager.CurrentConversant;
			m_enconversacion = true;
			OnConversationComienza(m_currentActor, m_currentConversant);
		}

		private void OnEndC()
		{
			Transform currentActor = m_currentActor;
			Transform currentConversant = m_currentConversant;
			m_currentActor = null;
			m_currentConversant = null;
			m_enconversacion = false;
			OnConversationTermina(currentActor, currentConversant);
		}

		protected abstract void OnConversationComienza(Transform currentActor, Transform currentConversant);

		protected abstract void OnConversationTermina(Transform currentActor, Transform currentConversant);

		protected abstract Transform ObtenerCurrentActor();
	}
}
