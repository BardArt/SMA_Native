using System;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Paneles;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Modales
{
	public class ItemsYDetallesDeItemsDialog : UIElemento
	{
		[SerializeField]
		private GenericUserPanel m_genericUserPanel;

		[SerializeField]
		private PanelDeItemsYDetallesDeItems m_PanelDeModelo;

		public GenericUserPanel genericUserPanel => m_genericUserPanel;

		public PanelDeItemsYDetallesDeItems panelDeModelo => m_PanelDeModelo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_genericUserPanel == null)
			{
				throw new ArgumentNullException("m_genericUserPanel", "m_genericUserPanel null reference.");
			}
			if (m_PanelDeModelo == null)
			{
				throw new ArgumentNullException("m_PanelDePortraits", "m_PanelDePortraits null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PanelDeModelo.CrearYDibujar();
		}
	}
}
