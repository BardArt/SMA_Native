using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
	public class GenericUIElementAttribute : DynamicUIElementAttribute
	{
		public override UIElementoDinamico tipo => tipoDeElemento;

		public UIElementoDinamico tipoDeElemento { get; set; }
	}
}
