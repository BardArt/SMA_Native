using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.UI
{
	public class GenericOpcionDeTHSDonaQueIniciaDialogos : GenericOpcionDeTHSDona
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationNoHired;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationHired;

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
				__ICharacterConversador_EXT.TrySerConversarzado(title: (!Singleton<SMAGameplayController>.instance.IsHired(m_owner.ID_UnicoString)) ? m_conversationNoHired : m_conversationHired, character: m_owner, actor: MainChar.current);
			}
			dona.StopDrawing();
		}
	}
}
