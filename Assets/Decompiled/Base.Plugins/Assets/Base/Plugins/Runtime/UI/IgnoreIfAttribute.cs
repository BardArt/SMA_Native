using System;

namespace Assets.Base.Plugins.Runtime.UI
{
	public sealed class IgnoreIfAttribute : Attribute
	{
		public string method { get; set; }
	}
}
