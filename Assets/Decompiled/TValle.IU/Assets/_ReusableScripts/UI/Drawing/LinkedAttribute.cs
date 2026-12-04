using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class LinkedAttribute : Attribute
	{
		public string to { get; set; }
	}
}
