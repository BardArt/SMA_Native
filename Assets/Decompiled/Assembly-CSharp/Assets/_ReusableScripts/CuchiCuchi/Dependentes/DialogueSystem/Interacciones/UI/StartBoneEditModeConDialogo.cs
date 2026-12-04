using System;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.UI
{
	public class StartBoneEditModeConDialogo : CustomMonobehaviour
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		private Character m_owner;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			if (this.GetComponentEnRoot<InteraccionesBasicasDeFemale>() == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
		}

		public void StartEdit(THSDonaController.CurrentUserData data, THSDonaController dona, THSDonaController.RadialItemData radialData, object sender)
		{
			if (!DialogueManager.IsConversationActive)
			{
				m_owner.TrySerConversarzado(MainChar.current, m_conversationEjecutar);
			}
			dona.StopDrawing();
		}
	}
}
