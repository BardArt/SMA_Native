using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;

namespace Assets._ReusableScripts.UI.Drawing
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field)]
	public sealed class PanelAttribute : Attribute, IPanelLayoutAttribute, IElementLayoutAttribute, IBaseLayoutAttribute, IPanelAttribute
	{
		private float? m_scaleMod;

		private int? m_panelHeight;

		private int? m_panelWidth;

		private float? m_heightMod;

		private float? m_widthMod;

		private int? m_leftPadding;

		private int? m_rightPadding;

		private int? m_topPadding;

		private int? m_bottomPadding;

		private bool? m_controlChildWidth;

		private bool? m_controlChildHeight;

		private bool? m_childForceExpandWidth;

		private bool? m_childForceExpandHeight;

		private PanelBackgroundType? m_backgroundType;

		private PanelBackgroundColor? m_backgroundColor;

		private float? m_backgroundAlpha;

		private int? m_panelPosX;

		private int? m_panelPosY;

		private float? m_flexibleWidth;

		private float? m_flexibleHeight;

		public string panelLayoutDynamicMethodTarget { get; set; }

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

		public TipoDePanel tipo { get; set; }

		public int height
		{
			get
			{
				return m_panelHeight.GetValueOrDefault();
			}
			set
			{
				m_panelHeight = value;
			}
		}

		public int width
		{
			get
			{
				return m_panelWidth.GetValueOrDefault();
			}
			set
			{
				m_panelWidth = value;
			}
		}

		public bool heightByUser => m_panelHeight.HasValue;

		public bool widthByUser => m_panelWidth.HasValue;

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

		public bool controlChildWidth
		{
			get
			{
				return m_controlChildWidth == true;
			}
			set
			{
				m_controlChildWidth = value;
			}
		}

		public bool controlChildHeight
		{
			get
			{
				return m_controlChildHeight == true;
			}
			set
			{
				m_controlChildHeight = value;
			}
		}

		public bool childForceExpandWidth
		{
			get
			{
				return m_childForceExpandWidth == true;
			}
			set
			{
				m_childForceExpandWidth = value;
			}
		}

		public bool childForceExpandHeight
		{
			get
			{
				return m_childForceExpandHeight == true;
			}
			set
			{
				m_childForceExpandHeight = value;
			}
		}

		bool? IPanelLayoutAttribute.controlChildWidth => m_controlChildWidth;

		bool? IPanelLayoutAttribute.controlChildHeight => m_controlChildHeight;

		bool? IPanelLayoutAttribute.childForceExpandWidth => m_childForceExpandWidth;

		bool? IPanelLayoutAttribute.childForceExpandHeight => m_childForceExpandHeight;

		public PanelBackgroundType backgroundType
		{
			get
			{
				return m_backgroundType.GetValueOrDefault();
			}
			set
			{
				m_backgroundType = value;
			}
		}

		public bool backgroundTypeByUser => m_backgroundType.HasValue;

		public PanelBackgroundColor backgroundColor
		{
			get
			{
				return m_backgroundColor.GetValueOrDefault();
			}
			set
			{
				m_backgroundColor = value;
			}
		}

		public bool backgroundColorByUser => m_backgroundColor.HasValue;

		public float backgroundAlpha
		{
			get
			{
				return m_backgroundAlpha.GetValueOrDefault();
			}
			set
			{
				m_backgroundAlpha = value;
			}
		}

		public bool backgroundAlphaByUser => m_backgroundAlpha.HasValue;

		public int posX
		{
			get
			{
				return m_panelPosX.GetValueOrDefault();
			}
			set
			{
				m_panelPosX = value;
			}
		}

		public int posY
		{
			get
			{
				return m_panelPosY.GetValueOrDefault();
			}
			set
			{
				m_panelPosY = value;
			}
		}

		public bool posXByUser => m_panelPosX.HasValue;

		public bool posYByUser => m_panelPosY.HasValue;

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
