using System;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.UI
{
	[Obsolete("usar la version para THS")]
	public class OpcionesDeDonaDeInteraccionesDisponiblesQueIniciaDialogo : OpcionesDeDonaDeInteraccionesDisponibles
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

		protected override void OnOpccionCliked(int index, int Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
			if (!DialogueManager.IsConversationActive)
			{
				if (!base.lastClicked.esDetener)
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
	}
}
