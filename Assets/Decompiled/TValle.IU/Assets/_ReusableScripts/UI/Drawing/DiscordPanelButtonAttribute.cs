using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class DiscordPanelButtonAttribute : ClickableAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.discordPanelButton;
	}
}
