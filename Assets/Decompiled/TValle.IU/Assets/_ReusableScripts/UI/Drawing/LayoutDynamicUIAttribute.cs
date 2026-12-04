using System;
using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
	public class LayoutDynamicUIAttribute : Attribute, IElementLayoutAttribute, IBaseLayoutAttribute
	{
		private float? m_scaleMod;

		private int? m_height;

		private int? m_width;

		private float? m_heightMod;

		private float? m_widthMod;

		private int? m_leftPadding;

		private int? m_rightPadding;

		private int? m_topPadding;

		private int? m_bottomPadding;

		private float? m_flexibleWidth;

		private float? m_flexibleHeight;

		public float scaleMod
		{
			get
			{
				return m_scaleMod.GetValueOrDefault();
			}
			set
			{
				m_scaleMod = value;
			}
		}

		public bool scaleModByUser => m_scaleMod.HasValue;

		public int height
		{
			get
			{
				return m_height.GetValueOrDefault();
			}
			set
			{
				m_height = value;
			}
		}

		public int width
		{
			get
			{
				return m_width.GetValueOrDefault();
			}
			set
			{
				m_width = value;
			}
		}

		public bool heightByUser => m_height.HasValue;

		public bool widthByUser => m_width.HasValue;

		public float heightMod
		{
			get
			{
				return m_heightMod.GetValueOrDefault();
			}
			set
			{
				m_heightMod = value;
			}
		}

		public float widthMod
		{
			get
			{
				return m_widthMod.GetValueOrDefault();
			}
			set
			{
				m_widthMod = value;
			}
		}

		public bool heightModByUser => m_heightMod.HasValue;

		public bool widthModByUser => m_widthMod.HasValue;

		public int leftPadding
		{
			get
			{
				return m_leftPadding.GetValueOrDefault();
			}
			set
			{
				m_leftPadding = value;
			}
		}

		public int rightPadding
		{
			get
			{
				return m_rightPadding.GetValueOrDefault();
			}
			set
			{
				m_rightPadding = value;
			}
		}

		public int topPadding
		{
			get
			{
				return m_topPadding.GetValueOrDefault();
			}
			set
			{
				m_topPadding = value;
			}
		}

		public int bottomPadding
		{
			get
			{
				return m_bottomPadding.GetValueOrDefault();
			}
			set
			{
				m_bottomPadding = value;
			}
		}

		public bool leftPaddingByUser => m_leftPadding.HasValue;

		public bool rightPaddingByUser => m_rightPadding.HasValue;

		public bool topPaddingByUser => m_topPadding.HasValue;

		public bool bottomPaddingByUser => m_bottomPadding.HasValue;

		float? IElementLayoutAttribute.flexibleWidth => m_flexibleWidth;

		float? IElementLayoutAttribute.flexibleHeight => m_flexibleHeight;

		public float flexibleWidth
		{
			get
			{
				return m_flexibleWidth.GetValueOrDefault();
			}
			set
			{
				m_flexibleWidth = value;
			}
		}

		public float flexibleHeight
		{
			get
			{
				return m_flexibleHeight.GetValueOrDefault();
			}
			set
			{
				m_flexibleHeight = value;
			}
		}

		public bool unlockFlexibleIfHeightWasSet { get; set; }

		public bool unlockFlexibleIfWidthWasSet { get; set; }

		public bool unlockParentFlexibleIfHeightWasSet { get; set; }

		public bool unlockParentFlexibleIfWidthWasSet { get; set; }
	}
}
