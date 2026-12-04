using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class DeslizableLabelCortoAttribute : DynamicUIElementAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.deslizableLabelCorto;

		public int decimalesDibujar { get; set; } = 2;

		public bool wholeNumbers { get; set; }
	}
}
