using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	public interface IElementLayoutAttribute : IBaseLayoutAttribute
	{
		float? flexibleWidth { get; }

		float? flexibleHeight { get; }

		bool unlockFlexibleIfHeightWasSet { get; }

		bool unlockFlexibleIfWidthWasSet { get; }

		bool unlockParentFlexibleIfHeightWasSet { get; }

		bool unlockParentFlexibleIfWidthWasSet { get; }
	}
}
