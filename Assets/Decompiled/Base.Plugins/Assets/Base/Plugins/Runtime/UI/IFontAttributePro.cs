using System;
using TMPro;

namespace Assets.Base.Plugins.Runtime.UI
{
	[Obsolete("ahora todos son TMP", true)]
	public interface IFontAttributePro
	{
		int fontSize { get; }

		FontStyles fontStyle { get; }

		float fontSizeMod { get; }

		TextAlignmentOptions alignment { get; }

		bool fontSizeByUser { get; }

		bool fontStyleByUser { get; }

		bool fontSizeModByUser { get; }

		bool alignmentByUser { get; }

		ColorEnum color { get; }

		bool colorByUser { get; }
	}
}
