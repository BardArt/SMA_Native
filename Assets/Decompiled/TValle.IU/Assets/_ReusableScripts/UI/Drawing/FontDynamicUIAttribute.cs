using System;
using Assets.Base.Plugins.Runtime.UI;
using TMPro;

namespace Assets._ReusableScripts.UI.Drawing
{
	[Obsolete("TODO: no funciona")]
	public class FontDynamicUIAttribute : LayoutDynamicUIAttribute, IFontAttribute, IBaseLayoutAttribute
	{
		private int? m_fontSize;

		private FontStyles? m_fontStyle;

		private float? m_fontSizeMod;

		private TextAlignmentOptions? m_alignment;

		private ColorEnum? m_color;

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
	}
}
