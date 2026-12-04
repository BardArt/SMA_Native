using Assets.Productos.Juegos.Reception.Scripts.Entrevistas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelDeEntrevistaCalificacion))]
	public class PanelDeEntrevistaCalificacionGetter : Singleton<PanelDeEntrevistaCalificacionGetter>
	{
		private PanelDeEntrevistaCalificacion m_panel;

		public PanelDeEntrevistaCalificacion panel
		{
			get
			{
				if (m_panel == null)
				{
					m_panel = GetComponent<PanelDeEntrevistaCalificacion>();
				}
				return m_panel;
			}
		}
	}
}
