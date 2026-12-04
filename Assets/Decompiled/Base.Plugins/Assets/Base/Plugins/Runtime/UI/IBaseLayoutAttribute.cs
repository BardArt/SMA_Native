namespace Assets.Base.Plugins.Runtime.UI
{
	public interface IBaseLayoutAttribute
	{
		float scaleMod { get; }

		bool scaleModByUser { get; }

		float heightMod { get; }

		float widthMod { get; }

		bool heightModByUser { get; }

		bool widthModByUser { get; }

		int height { get; }

		int width { get; }

		bool heightByUser { get; }

		bool widthByUser { get; }

		int leftPadding { get; }

		int rightPadding { get; }

		int topPadding { get; }

		int bottomPadding { get; }

		bool leftPaddingByUser { get; }

		bool rightPaddingByUser { get; }

		bool topPaddingByUser { get; }

		bool bottomPaddingByUser { get; }
	}
}
