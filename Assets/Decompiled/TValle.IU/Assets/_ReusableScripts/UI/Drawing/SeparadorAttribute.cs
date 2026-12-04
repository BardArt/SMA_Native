using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class SeparadorAttribute : Attribute
	{
		private int? m_Height;

		public int height
		{
			get
			{
				return m_Height.GetValueOrDefault();
			}
			set
			{
				m_Height = value;
			}
		}

		public bool heightByUser => m_Height.HasValue;
	}
}
