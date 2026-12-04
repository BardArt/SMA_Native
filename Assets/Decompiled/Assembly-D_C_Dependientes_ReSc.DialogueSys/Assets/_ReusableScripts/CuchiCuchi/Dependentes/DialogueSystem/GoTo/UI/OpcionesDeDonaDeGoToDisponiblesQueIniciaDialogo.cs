using System;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo.UI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI
{
	public class OpcionesDeDonaDeGoToDisponiblesQueIniciaDialogo : OpcionesDeDonaDeGoToDisponibles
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

		protected override void OnOpccionCliked(int index, string Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
			if (!DialogueManager.IsConversationActive)
			{
				m_owner.TrySerConversarzado(MainChar.current, m_conversation);
			}
			dona.StopDrawing();
		}
	}
}
