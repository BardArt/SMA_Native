using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Pose Editing Keys", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 888)]
	public class KeysPoseEditingModel
	{
		[ClickableLabelDescriptable]
		[Label("Keep the Mouse's Middle Button Pressed + Mouse Movement:", "US")]
		[Descripcion("- Pan View Mode", "US", fontSize = 15)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Keep the Mouse's Right Button Pressed + Mouse Movement:", "US")]
		[Descripcion("- Move/Rotate View", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Keep the Mouse's Right Button Pressed + W, A, S, D :", "US")]
		[Descripcion("- Move View: Left/Right, Back/Forward", "US", fontSize = 15)]
		public void f()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Keep the Mouse's Right Button Pressed + Q, E :", "US")]
		[Descripcion("- Move View: Up/Down", "US", fontSize = 15)]
		public void g()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Mouse Wheel Scroll:", "US")]
		[Descripcion("- Zoom In/Out", "US", fontSize = 15)]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[Label("F:", "US")]
		[Descripcion("- Do Focus", "US", fontSize = 15)]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Keep the Space Bar + Mouse's Left Button Pressed:", "US")]
		[Descripcion("- Do Orbit.", "US", fontSize = 15)]
		public void e()
		{
		}
	}
}
