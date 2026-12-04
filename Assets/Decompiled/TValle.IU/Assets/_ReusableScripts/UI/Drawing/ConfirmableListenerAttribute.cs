using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class ConfirmableListenerAttribute : Attribute
	{
		public string member { get; set; }
	}
}
