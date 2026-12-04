using System;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI
{
	public class GenericOpcionDeTHSDonaQueIniciaDialogo : GenericOpcionDeTHSDona
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		private Character m_owner;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
		}

		protected override void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			base.OnClicked(currentUserData, dona, sender);
			if (!DialogueManager.IsConversationActive)
			{
				m_owner.TrySerConversarzado(MainChar.current, m_conversation);
			}
			dona.StopDrawing();
		}
	}
}
