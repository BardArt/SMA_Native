using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("To-Do (Overall)(No Particular Order).", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 999)]
	public class TODO_ModelOverall
	{
		[ClickableLabelDescriptable]
		[Label("Implement unity’s HDRP: (IMPLEMENTED)", "US")]
		[Descripcion("- Improve graphics.", "US", fontSize = 15)]
		[Descripcion("- Fix rendering problems.", "US", fontSize = 15)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Mouth skinning:", "US")]
		[Descripcion("- Kissing.", "US", fontSize = 15)]
		[Descripcion("- Oral sex.(Partially IMPLEMENTED)", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 50)]
		[Label("Sticky semen", "US")]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 50)]
		[Label("Thighs physics", "US")]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 50)]
		[Label("Skinned decals", "US")]
		public void e()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 50)]
		[Label("Skinning normal recalculate (Partially IMPLEMENTED)", "US")]
		public void f()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 50)]
		[Label("Partial undressing", "US")]
		public void g()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 125)]
		[Label("Clothing 1.5v", "US")]
		[Descripcion("- GPU driven displacement.", "US", fontSize = 15)]
		[Descripcion("- Less clipping.", "US", fontSize = 15)]
		[Descripcion("- Easier to make.", "US", fontSize = 15)]
		public void h()
		{
		}

		[ClickableLabelDescriptable]
		[Label("New topology", "US")]
		[Descripcion("- Clothing 2.0v", "US", fontSize = 15)]
		public void i()
		{
		}
	}
}
