using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class FavoritableGenericPortraitAttribute : DynamicUIElementAttribute
	{
		public bool imageIsDiskAsset { get; set; }

		public override UIElementoDinamico tipo => UIElementoDinamico.favoritableGenericPortrait;
	}
}
