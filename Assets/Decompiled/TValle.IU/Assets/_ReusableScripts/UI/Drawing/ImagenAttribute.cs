using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class ImagenAttribute : LayoutedElementAttribute
	{
		public override UIElementoDinamico tipo => UIElementoDinamico.imagen;

		public int ImageWidth { get; set; } = 90;

		public int ImageHeight { get; set; } = 160;
	}
}
