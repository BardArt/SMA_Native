using System;

namespace Assets.Base.Plugins.Runtime.UI
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public class UIElementDisabledAttribute : Attribute
	{
	}
}
