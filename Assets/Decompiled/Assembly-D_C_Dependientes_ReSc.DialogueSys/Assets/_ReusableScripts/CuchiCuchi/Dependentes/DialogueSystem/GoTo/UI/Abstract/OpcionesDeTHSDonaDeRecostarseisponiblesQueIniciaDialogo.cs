using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI.Abstract
{
	public abstract class OpcionesDeTHSDonaDeRecostarseisponiblesQueIniciaDialogo : OpcionesDeTHSDonaDeRecostarseDisponibles
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			base.OnItemClicked(currentUserData, dona, sender);
			if (!DialogueManager.IsConversationActive)
			{
				m_Character.TrySerConversarzado(MainChar.current, m_conversation);
			}
			dona.StopDrawing();
		}

		protected override void OnLoadedItems(LoaderDeTHSDona caller)
		{
		}

		protected override void OnUserAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnUserGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}
	}
}
