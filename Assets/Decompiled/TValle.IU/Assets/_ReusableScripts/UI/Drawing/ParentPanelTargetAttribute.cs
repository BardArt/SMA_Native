using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Field)]
	public sealed class ParentPanelTargetAttribute : Attribute
	{
		public int index { get; set; }
	}
}
