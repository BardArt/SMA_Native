using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class BotonDePanelAttribute : ClickableAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.botonDePanel;
	}
}
