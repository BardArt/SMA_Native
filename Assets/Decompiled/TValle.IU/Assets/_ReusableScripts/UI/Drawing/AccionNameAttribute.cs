using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	public sealed class AccionNameAttribute : Attribute
	{
		public string nombre { get; set; }

		public AccionNameAttribute(string v)
		{
			nombre = v;
		}
	}
}
