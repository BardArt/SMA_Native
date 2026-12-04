using System;

namespace Assets.Base.Plugins.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public class AutoElementoUIAttribute : Attribute
	{
		public TipoDeElementoUI tipo { get; set; }
	}
}
