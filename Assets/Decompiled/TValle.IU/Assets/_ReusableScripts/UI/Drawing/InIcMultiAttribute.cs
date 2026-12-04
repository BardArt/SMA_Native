using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class InIcMultiAttribute : DynamicUIElementAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.inIcMulti;
	}
}
