using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public sealed class DescripcionAttribute : FontAttribute
	{
		public DescripcionAttribute()
		{
		}

		public DescripcionAttribute(string text)
			: base(text)
		{
		}

		public DescripcionAttribute(string text, string localizationID)
			: base(text, localizationID)
		{
		}
	}
}
