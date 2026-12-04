using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
	public sealed class ClickableLabelConValorAttribute : ClickableConfirmableAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.clickableLabelConValor;
	}
}
