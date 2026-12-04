using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Color Bars Meaning", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 1221)]
	public class UI_Guide
	{
		[ClickableLabelDescriptable]
		[Label("Gray vertical bar", "US")]
		[Descripcion("-  How Bored she is.", "US", fontSize = 15)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Red vertical bar", "US")]
		[Descripcion("-  How Angry she is.", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Purple vertical bar", "US")]
		[Descripcion("-  How much Pain she has.", "US", fontSize = 15)]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Brown vertical bar", "US")]
		[Descripcion("-  How Scared she is.", "US", fontSize = 15)]
		public void cc()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Small Purple vertical bar", "US")]
		[Descripcion("-  How much distress she has. When distress is full, the Pain Bar will start to fill up.", "US", fontSize = 15)]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Green vertical bar", "US")]
		[Descripcion("-  Her Favorability towards the hero.", "US", fontSize = 15)]
		public void e()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Small Green vertical bar", "US")]
		[Descripcion("-  The model's minimum favorability towards the hero, as determined by the hero's appearance or her modeling preferences.", "US", fontSize = 15)]
		public void f()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Small Red vertical bar", "US")]
		[Descripcion("-  How Horny she is.", "US", fontSize = 15)]
		public void g()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Pink vertical bar", "US")]
		[Descripcion("-  How much Pleasure she has.", "US", fontSize = 15)]
		public void h()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Pink horizontal bar", "US")]
		[Descripcion("-  How much Pleasure the hero has.", "US", fontSize = 15)]
		public void i()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Purple horizontal bar", "US")]
		[Descripcion("-  How much Endurance Damage the hero has.", "US", fontSize = 15)]
		public void j()
		{
		}
	}
}
