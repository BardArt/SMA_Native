using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje
{
	[RequireComponent(typeof(PanelDeEditarMakeover))]
	public class PanelDeEditarMakeoverGetter : Singleton<PanelDeEditarMakeoverGetter>
	{
		private PanelDeEditarMakeover m_panel;

		public PanelDeEditarMakeover panel
		{
			get
			{
				if (m_panel == null)
				{
					m_panel = GetComponent<PanelDeEditarMakeover>();
				}
				return m_panel;
			}
		}
	}
}
