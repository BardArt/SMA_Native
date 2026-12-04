using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public class LabelAttribute : FontAttribute
	{
		public LabelAttribute()
		{
		}

		public LabelAttribute(string text)
			: base(text)
		{
		}

		public LabelAttribute(string text, string localizationID)
			: base(text, localizationID)
		{
		}
	}
}
