using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class InputConToolTipAttribute : DynamicUIElementAttribute
	{
		public enum ContentType
		{
			Standard,
			Autocorrected,
			IntegerNumber,
			DecimalNumber,
			Alphanumeric,
			Name,
			EmailAddress,
			Password,
			Pin,
			Custom
		}

		public override UIElementoDinamico tipo => UIElementoDinamico.inputConToolTip;

		public ContentType contentType { get; set; }
	}
}
