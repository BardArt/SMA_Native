using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	[RequireComponent(typeof(PanelCharacterCompleteInfoLoader))]
	public class PanelCharacterCompleteInfoGetter : Singleton<PanelCharacterCompleteInfoGetter>
	{
		private PanelCharacterCompleteInfoLoader m_Panel;

		public bool isShowing => m_Panel.isShowing;

		protected override void Awaking()
		{
			base.Awaking();
			m_Panel = GetComponent<PanelCharacterCompleteInfoLoader>();
		}

		public void CrearYDibujar(FemaleChar target)
		{
			m_Panel.SetTarget(target);
			m_Panel.CrearYDibujar();
		}

		public void CrearYDibujar(MaleChar target)
		{
			m_Panel.SetTarget(target);
			m_Panel.CrearYDibujar();
		}
	}
}
