using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles
{
	[RequireComponent(typeof(MaleInfoPanel))]
	public class MaleInfoPanelGetter : Singleton<MaleInfoPanelGetter>
	{
		private MaleInfoPanel m_panel;

		public MaleInfoPanel panel => m_panel;

		protected override void Awaking()
		{
			base.Awaking();
			m_panel = GetComponent<MaleInfoPanel>();
		}
	}
}
