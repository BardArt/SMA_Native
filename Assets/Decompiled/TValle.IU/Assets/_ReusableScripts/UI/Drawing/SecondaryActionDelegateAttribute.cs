using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
	public sealed class SecondaryActionDelegateAttribute : Attribute
	{
		public string method { get; set; }
	}
}
