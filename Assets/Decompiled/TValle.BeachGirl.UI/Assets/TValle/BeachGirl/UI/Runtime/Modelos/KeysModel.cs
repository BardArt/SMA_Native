using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Keys", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 1610)]
	public class KeysModel
	{
		[ClickableLabelDescriptable]
		[Label("Hold Right Mouse Button + Mouse Axis(cursor movement):", "US")]
		[Descripcion("- Look around", "US", fontSize = 15)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press A,S,D,W:", "US")]
		[Descripcion("- Walk/Run", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Left Shift:", "US")]
		[Descripcion("- Move faster", "US", fontSize = 15)]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Left Alt:", "US")]
		[Descripcion("- Move slower", "US", fontSize = 15)]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Mouse Wheel Scroll:", "US")]
		[Descripcion("- Move Hips forwad/backwards", "US", fontSize = 15)]
		public void e()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Left Control + Mouse Wheel:", "US")]
		[Descripcion("- Crouch Down or Rise Up", "US", fontSize = 15)]
		public void f()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold C:", "US")]
		[Descripcion("- Crouch Down", "US", fontSize = 15)]
		public void m()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold V:", "US")]
		[Descripcion("- Rise Up", "US", fontSize = 15)]
		public void n()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press TAB:", "US")]
		[Descripcion("- Interact with your personal computer.", "US", fontSize = 15)]
		public void l()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Left Control:", "US")]
		[Descripcion("- Skip dialogues.", "US", fontSize = 15)]
		public void o()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Hold Space:", "US")]
		[Descripcion("- Sync view with Main Character's body", "US", fontSize = 15)]
		public void i()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press P:", "US")]
		[Descripcion("- Remove player lower clothing", "US", fontSize = 15)]
		public void j()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press Shift + P:", "US")]
		[Descripcion("- Remove player upper clothing", "US", fontSize = 15)]
		public void k()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press T:", "US")]
		[Descripcion("- Toggle hero transparency", "US", fontSize = 15)]
		public void p()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Press O:", "US")]
		[Descripcion("- Toggle Objectives Panel", "US", fontSize = 15)]
		public void q()
		{
		}
	}
}
