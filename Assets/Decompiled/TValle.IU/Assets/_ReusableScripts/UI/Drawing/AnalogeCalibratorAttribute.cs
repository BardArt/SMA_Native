using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class AnalogeCalibratorAttribute : DynamicUIElementAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.analogueCal;

		public int decimalesDibujar { get; set; } = 2;
	}
}
