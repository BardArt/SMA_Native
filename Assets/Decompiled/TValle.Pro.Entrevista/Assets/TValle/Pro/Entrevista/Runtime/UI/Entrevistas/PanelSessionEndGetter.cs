using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelSessionEnd))]
	public class PanelSessionEndGetter : Singleton<PanelSessionEndGetter>
	{
		private PanelSessionEnd m_Panel;

		public PanelSessionEnd panel => m_Panel;

		protected override void Awaking()
		{
			base.Awaking();
			m_Panel = GetComponent<PanelSessionEnd>();
		}
	}
}
