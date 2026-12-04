using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
	public sealed class ClickableFavoritableLabelAttribute : ClickableConfirmableAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.clickableFavoritableLabel;
	}
}
