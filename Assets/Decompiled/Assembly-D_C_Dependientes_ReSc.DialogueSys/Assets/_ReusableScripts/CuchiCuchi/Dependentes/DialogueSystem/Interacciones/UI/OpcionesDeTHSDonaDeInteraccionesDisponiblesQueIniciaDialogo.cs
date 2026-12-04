using System;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.UI
{
	public sealed class OpcionesDeTHSDonaDeInteraccionesDisponiblesQueIniciaDialogo : OpcionesDeTHSDonaDeInteraccionesDisponibles
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDetener;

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

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			base.OnItemClicked(currentUserData, dona, sender);
			if (!DialogueManager.IsConversationActive)
			{
				SetVariables();
				if (!esDetener)
				{
					m_owner.TrySerConversarzado(MainChar.current, m_conversationEjecutar);
				}
				else
				{
					m_owner.TrySerConversarzado(MainChar.current, m_conversationDetener);
				}
			}
			dona.StopDrawing();
		}

		protected override bool LoadOnlyEjecutandose()
		{
			return false;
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
