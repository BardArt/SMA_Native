using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	public sealed class IconPanelControlAttribute : Attribute
	{
		public string listiner { get; set; }

		public string toolTip { get; set; }
	}
}
