using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[RequireComponent(typeof(DialogueSystemEvents))]
	public class MainDialogueSystemEvents : Singleton<MainDialogueSystemEvents>
	{
		private DialogueSystemEvents m_DialogueSystemEvents;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_enConversacion;

		public DialogueSystemEvents dialogueSystemEvents => m_DialogueSystemEvents;

		public bool enConversacion => m_enConversacion;

		public event Action conversacionStart;

		public event Action conversacionEnd;

		protected override void Initiating()
		{
			base.Initiating();
			esGlobal = false;
		}

		protected override void InitData(bool esEditorTime)
		{
			m_DialogueSystemEvents = GetComponent<DialogueSystemEvents>();
			if (!esEditorTime)
			{
				m_DialogueSystemEvents.conversationEvents.onConversationStart.AddListener(OnStart);
				m_DialogueSystemEvents.conversationEvents.onConversationEnd.AddListener(OnEnd);
			}
		}

		private void OnStart(Transform arg)
		{
			m_enConversacion = true;
			this.conversacionStart?.Invoke();
		}

		private void OnEnd(Transform arg)
		{
			m_enConversacion = false;
			this.conversacionEnd?.Invoke();
		}
	}
}
