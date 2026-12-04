using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class InfoLabelAttribute : LayoutedElementAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.infoLabel;

		public string separador { get; set; } = ":";
	}
}
