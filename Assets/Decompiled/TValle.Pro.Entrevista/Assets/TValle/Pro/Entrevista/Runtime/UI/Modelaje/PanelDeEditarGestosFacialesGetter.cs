using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje
{
	[RequireComponent(typeof(PanelDeEditarGestosFaciales))]
	public class PanelDeEditarGestosFacialesGetter : Singleton<PanelDeEditarGestosFacialesGetter>
	{
		private PanelDeEditarGestosFaciales m_panel;

		public PanelDeEditarGestosFaciales panel
		{
			get
			{
				if (m_panel == null)
				{
					m_panel = GetComponent<PanelDeEditarGestosFaciales>();
				}
				return m_panel;
			}
		}
	}
}
