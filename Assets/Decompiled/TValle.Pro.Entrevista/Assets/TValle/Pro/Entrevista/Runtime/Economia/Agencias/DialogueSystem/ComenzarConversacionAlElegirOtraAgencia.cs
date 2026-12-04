using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Paneles;
using Assets._ReusableScripts.CuchiCuchi;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.DialogueSystem
{
	[RequireComponent(typeof(PanelDeItemsYDetallesDeItems))]
	public class ComenzarConversacionAlElegirOtraAgencia : CustomMonobehaviour
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEnviarAOtraAgencia;

		private PanelDeItemsYDetallesDeItems m_panel;

		public PanelDeItemsYDetallesDeItems panel => m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<PanelDeItemsYDetallesDeItems>();
			m_panel.accion1Clicked += M_panel_accion1Clicked;
		}

		private void M_panel_accion1Clicked(string itemID, DetallesDeItemModelo detalles, PanelDeItemsYDetallesDeItems sender)
		{
			if (!string.IsNullOrWhiteSpace(m_conversationEnviarAOtraAgencia) && !string.IsNullOrWhiteSpace(detalles.ID))
			{
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_ID", detalles.ID);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_NAME", detalles.nombre);
				TargetChar.current.TrySerConversarzado(MainChar.current, m_conversationEnviarAOtraAgencia);
			}
			m_panel.Hide();
		}
	}
}
