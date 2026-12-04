using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing
{
	[RequireComponent(typeof(PanelBase))]
	public class DibujarPanelAtKey : CustomMonobehaviour
	{
		private PanelBase m_panel;

		public KeyCode key = KeyCode.Escape;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<PanelBase>();
		}

		private void Update()
		{
			if (Input.GetKeyUp(key) && !m_panel.dibujando)
			{
				m_panel.CrearYDibujar();
			}
		}
	}
}
