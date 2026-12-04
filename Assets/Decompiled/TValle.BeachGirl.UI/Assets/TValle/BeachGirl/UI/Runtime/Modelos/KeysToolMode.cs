using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Tools Keys", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 666)]
	public class KeysToolMode
	{
		[ClickableLabelDescriptable]
		[Label("Press 1,2,3,4,5,6,7,8,9,0:", "US")]
		[Descripcion("- Toggle Tools: Hand/Finger/Tools/xRay", "US", fontSize = 15)]
		[Descripcion("- 1 to Toggle Hand, 2 to Toggle Finger, 3 to Toggle Phone, 4 to Toggle Camera", "US", fontSize = 15)]
		[Descripcion("- When caressing, press the left mouse button to grab.", "US", fontSize = 15)]
		[Descripcion("- 0, 9 to Toggle xRays (if unlocked)", "US", fontSize = 15)]
		[LayoutConfigUI(height = 150)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press Mouse's Middle Button:", "US")]
		[Descripcion("- Toggle Tools Mode", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Mouse Axis(cursor movement):", "US")]
		[Descripcion("- Move Hand/Tool", "US", fontSize = 15)]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Mouse Wheel Scroll:", "US")]
		[Descripcion("- Move Hand/Tool forwad/backwards", "US", fontSize = 15)]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Left Control + Mouse Axis(cursor movement):", "US")]
		[Descripcion("- Rotate Hand/Tool", "US", fontSize = 15)]
		public void e()
		{
		}
	}
}
