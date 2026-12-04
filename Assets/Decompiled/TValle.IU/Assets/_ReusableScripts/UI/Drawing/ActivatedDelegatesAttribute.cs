using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class ActivatedDelegatesAttribute : Attribute
	{
		public bool paraTodos { get; set; }

		public string para { get; set; }
	}
}
