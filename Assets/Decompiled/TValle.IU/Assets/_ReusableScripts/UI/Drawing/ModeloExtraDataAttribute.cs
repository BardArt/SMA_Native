using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
	public sealed class ModeloExtraDataAttribute : Attribute
	{
		public bool paraTodos { get; set; }

		public string para { get; set; }

		public string overridingModeloID { get; set; }
	}
}
