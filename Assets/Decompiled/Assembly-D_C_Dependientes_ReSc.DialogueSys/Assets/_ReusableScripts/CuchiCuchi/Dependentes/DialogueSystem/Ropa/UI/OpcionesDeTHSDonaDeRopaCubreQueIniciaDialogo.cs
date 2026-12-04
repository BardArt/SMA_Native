using System;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI
{
	public sealed class OpcionesDeTHSDonaDeRopaCubreQueIniciaDialogo : OpcionesDeTHSDonaDeRopaCubreConTextoMutado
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

		protected override void OnDonaClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			if (!DialogueManager.IsConversationActive)
			{
				m_owner.TrySerConversarzado(MainChar.current, m_conversation);
			}
			dona.StopDrawing();
		}

		protected override void OnUserAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnUserGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnLoadedItems(LoaderDeTHSDona caller)
		{
		}

		protected override void OnLoadingItems(LoaderDeTHSDona caller)
		{
		}
	}
}
