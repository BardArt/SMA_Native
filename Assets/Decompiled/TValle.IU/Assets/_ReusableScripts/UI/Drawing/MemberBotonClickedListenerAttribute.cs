using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class MemberBotonClickedListenerAttribute : Attribute
	{
		public string member { get; set; }
	}
}
