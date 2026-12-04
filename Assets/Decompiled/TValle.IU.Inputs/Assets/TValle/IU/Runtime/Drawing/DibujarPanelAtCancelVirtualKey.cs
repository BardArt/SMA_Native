using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing
{
	[RequireComponent(typeof(PanelBase))]
	public class DibujarPanelAtCancelVirtualKey : CustomMonobehaviour
	{
		private PanelBase m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<PanelBase>();
		}

		private void Update()
		{
			if (Singleton<GeneralInputProxy>.instance.virtualesUI.canceled)
			{
				if (!m_panel.dibujando)
				{
					m_panel.CrearYDibujar();
				}
				else
				{
					m_panel.Clear();
				}
			}
		}
	}
}
