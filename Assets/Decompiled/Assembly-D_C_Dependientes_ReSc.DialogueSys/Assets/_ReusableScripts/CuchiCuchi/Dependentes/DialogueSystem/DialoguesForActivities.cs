using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class DialoguesForActivities : AsyncSingleton<DialoguesForActivities>
	{
		[Serializable]
		public class ConversationPar
		{
			public string id;

			[ConversationPopup(false)]
			[SerializeField]
			public string conversation;
		}

		[SerializeField]
		private ConversationPar[] m_conversations;

		private Dictionary<string, ConversationPar> m_conversationPorKey;

		protected override void InitSyncData(bool esEditorTime)
		{
			base.InitSyncData(esEditorTime);
		}

		protected override IEnumerator PostInitData()
		{
			m_conversationPorKey = m_conversations.ToDictionary((ConversationPar m) => m.id);
			yield break;
		}

		public string GetConversationID(string id)
		{
			if (!m_conversationPorKey.TryGetValue(id, out var value))
			{
				Debug.LogError("No se encontro conversacion de id " + id);
				return null;
			}
			return value.conversation;
		}
	}
}
