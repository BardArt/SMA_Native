using Assets.Base.Plugins.Runtime.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	public interface IPanelLayoutAttribute : IElementLayoutAttribute, IBaseLayoutAttribute
	{
		bool? controlChildWidth { get; }

		bool? controlChildHeight { get; }

		bool? childForceExpandWidth { get; }

		bool? childForceExpandHeight { get; }

		int posX { get; }

		int posY { get; }

		bool posXByUser { get; }

		bool posYByUser { get; }
	}
}
