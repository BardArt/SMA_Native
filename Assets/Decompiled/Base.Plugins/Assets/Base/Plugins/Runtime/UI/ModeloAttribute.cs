using System;

namespace Assets.Base.Plugins.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field)]
	public sealed class ModeloAttribute : OrderAttribute
	{
		public ModeloAttribute()
			: base(0)
		{
		}
	}
}
