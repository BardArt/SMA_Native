using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = false)]
	public class LabelAttribute : TValleUILocalTextAttribute
	{
		public LabelAttribute()
		{
		}

		public LabelAttribute(string text)
			: base(text)
		{
		}

		public LabelAttribute(string text, Language localizationID)
			: base(text, localizationID)
		{
		}
	}
}
