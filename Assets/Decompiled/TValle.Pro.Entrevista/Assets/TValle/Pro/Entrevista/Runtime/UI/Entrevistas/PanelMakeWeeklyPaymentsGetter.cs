using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelMakeWeeklyPayments))]
	public class PanelMakeWeeklyPaymentsGetter : Singleton<PanelMakeWeeklyPaymentsGetter>
	{
		private PanelMakeWeeklyPayments m_Panel;

		public PanelMakeWeeklyPayments panel => m_Panel;

		protected override void Awaking()
		{
			base.Awaking();
			m_Panel = GetComponent<PanelMakeWeeklyPayments>();
		}
	}
}
