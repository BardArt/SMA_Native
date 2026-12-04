using Assets.Base.Plugins.Runtime.UI;
using TMPro;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class FontAttribute : TextoLocalizadoAttribute, IFontAttribute, IBaseLayoutAttribute
	{
		private float? m_scaleMod;

		private int? m_height;

		private int? m_width;

		private float? m_heightMod;

		private float? m_widthMod;

		private int? m_fontSize;

		private FontStyles? m_fontStyle;

		private float? m_fontSizeMod;

		private TextAlignmentOptions? m_alignment;

		private ColorEnum? m_color;

		private int? m_leftPadding;

		private int? m_rightPadding;

		private int? m_topPadding;

		private int? m_bottomPadding;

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

		public int fontSize
		{
			get
			{
				return m_fontSize.GetValueOrDefault();
			}
			set
			{
				m_fontSize = value;
			}
		}

		public FontStyles fontStyle
		{
			get
			{
				return m_fontStyle.GetValueOrDefault();
			}
			set
			{
				m_fontStyle = value;
			}
		}

		public float fontSizeMod
		{
			get
			{
				return m_fontSizeMod.GetValueOrDefault();
			}
			set
			{
				m_fontSizeMod = value;
			}
		}

		public TextAlignmentOptions alignment
		{
			get
			{
				return m_alignment.GetValueOrDefault();
			}
			set
			{
				m_alignment = value;
			}
		}

		public bool fontSizeByUser => m_fontSize.HasValue;

		public bool fontStyleByUser => m_fontStyle.HasValue;

		public bool fontSizeModByUser => m_fontSizeMod.HasValue;

		public bool alignmentByUser => m_alignment.HasValue;

		public bool colorByUser => m_color.HasValue;

		public ColorEnum color
		{
			get
			{
				return m_color.GetValueOrDefault();
			}
			set
			{
				m_color = value;
			}
		}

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

		public bool unlockFlexibleIfHeightWasSet { get; set; }

		public bool unlockFlexibleIfWidthWasSet { get; set; }

		public bool unlockParentFlexibleIfHeightWasSet { get; set; }

		public bool unlockParentFlexibleIfWidthWasSet { get; set; }

		public FontAttribute()
		{
		}

		public FontAttribute(string text)
			: base(text)
		{
		}

		public FontAttribute(string text, string localizationID)
			: base(text, localizationID)
		{
		}
	}
}
