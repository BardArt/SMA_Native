namespace Assets.Base.Plugins.Runtime.UI
{
	public interface IPanelAttribute
	{
		PanelBackgroundType backgroundType { get; }

		bool backgroundTypeByUser { get; }

		PanelBackgroundColor backgroundColor { get; }

		bool backgroundColorByUser { get; }

		float backgroundAlpha { get; }

		bool backgroundAlphaByUser { get; }
	}
}
