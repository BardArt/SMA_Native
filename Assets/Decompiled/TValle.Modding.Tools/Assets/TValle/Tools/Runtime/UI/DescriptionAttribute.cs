using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = true)]
	public class DescriptionAttribute : TValleUILocalTextAttribute
	{
		public DescriptionAttribute()
		{
		}

		public DescriptionAttribute(string text)
			: base(text)
		{
		}

		public DescriptionAttribute(string text, Language localizationID)
			: base(text, localizationID)
		{
		}
	}
}
