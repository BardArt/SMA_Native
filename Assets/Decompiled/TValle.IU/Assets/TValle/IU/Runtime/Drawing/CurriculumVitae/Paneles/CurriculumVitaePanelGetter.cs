using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles
{
	[RequireComponent(typeof(CurriculumVitaePanel))]
	public class CurriculumVitaePanelGetter : Singleton<CurriculumVitaePanelGetter>
	{
		private CurriculumVitaePanel m_CurriculumVitaePanel;

		public CurriculumVitaePanel curriculumVitaePanel => m_CurriculumVitaePanel;

		protected override void Awaking()
		{
			base.Awaking();
			m_CurriculumVitaePanel = GetComponent<CurriculumVitaePanel>();
		}
	}
}
