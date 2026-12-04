using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field)]
	public class ModelAttribute : TValleUIAttribute
	{
		public ModelAttribute()
			: base(0)
		{
		}
	}
}
