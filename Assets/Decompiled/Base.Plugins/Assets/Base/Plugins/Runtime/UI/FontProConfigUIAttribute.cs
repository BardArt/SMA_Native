using System;
using TMPro;
using UnityEngine;

namespace Assets.Base.Plugins.Runtime.UI
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public class FontProConfigUIAttribute : Attribute, IFontAttribute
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

		public TextAnchor alignmentUnity
		{
			get
			{
				return ParseToAnchor(m_alignment.GetValueOrDefault());
			}
			set
			{
				m_alignment = ParseToAlignment(value);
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

		public static TextAlignmentOptions ParseToAlignment(TextAnchor an)
		{
			return an switch
			{
				TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft, 
				TextAnchor.UpperCenter => TextAlignmentOptions.Top, 
				TextAnchor.UpperRight => TextAlignmentOptions.TopRight, 
				TextAnchor.MiddleLeft => TextAlignmentOptions.MidlineLeft, 
				TextAnchor.MiddleCenter => TextAlignmentOptions.Midline, 
				TextAnchor.MiddleRight => TextAlignmentOptions.MidlineRight, 
				TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft, 
				TextAnchor.LowerCenter => TextAlignmentOptions.Bottom, 
				TextAnchor.LowerRight => TextAlignmentOptions.BottomRight, 
				_ => throw new ArgumentOutOfRangeException(an.ToString()), 
			};
		}

		public static TextAnchor ParseToAnchor(TextAlignmentOptions al)
		{
			switch (al)
			{
			case TextAlignmentOptions.TopFlush:
			case TextAlignmentOptions.TopGeoAligned:
			case TextAlignmentOptions.Flush:
			case TextAlignmentOptions.CenterGeoAligned:
			case TextAlignmentOptions.BottomFlush:
			case TextAlignmentOptions.BottomGeoAligned:
			case TextAlignmentOptions.BaselineLeft:
			case TextAlignmentOptions.Baseline:
			case TextAlignmentOptions.BaselineRight:
			case TextAlignmentOptions.BaselineJustified:
			case TextAlignmentOptions.BaselineFlush:
			case TextAlignmentOptions.BaselineGeoAligned:
			case TextAlignmentOptions.MidlineFlush:
			case TextAlignmentOptions.MidlineGeoAligned:
			case TextAlignmentOptions.CaplineLeft:
			case TextAlignmentOptions.Capline:
			case TextAlignmentOptions.CaplineRight:
			case TextAlignmentOptions.CaplineJustified:
			case TextAlignmentOptions.CaplineFlush:
			case TextAlignmentOptions.CaplineGeoAligned:
			case TextAlignmentOptions.Converted:
				throw new NotImplementedException();
			case TextAlignmentOptions.TopLeft:
				return TextAnchor.UpperLeft;
			case TextAlignmentOptions.Top:
				return TextAnchor.UpperCenter;
			case TextAlignmentOptions.TopRight:
				return TextAnchor.UpperRight;
			case TextAlignmentOptions.TopJustified:
				return TextAnchor.UpperRight;
			case TextAlignmentOptions.Left:
			case TextAlignmentOptions.MidlineLeft:
				return TextAnchor.MiddleLeft;
			case TextAlignmentOptions.Center:
			case TextAlignmentOptions.Justified:
			case TextAlignmentOptions.Midline:
			case TextAlignmentOptions.MidlineJustified:
				return TextAnchor.MiddleCenter;
			case TextAlignmentOptions.Right:
			case TextAlignmentOptions.MidlineRight:
				return TextAnchor.MiddleRight;
			case TextAlignmentOptions.BottomLeft:
				return TextAnchor.LowerLeft;
			case TextAlignmentOptions.Bottom:
			case TextAlignmentOptions.BottomJustified:
				return TextAnchor.LowerCenter;
			case TextAlignmentOptions.BottomRight:
				return TextAnchor.LowerRight;
			default:
				throw new ArgumentOutOfRangeException(al.ToString());
			}
		}
	}
}
