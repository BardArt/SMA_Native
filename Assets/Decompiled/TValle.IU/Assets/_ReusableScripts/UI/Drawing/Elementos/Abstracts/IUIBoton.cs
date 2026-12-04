namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIBoton : IUIElemento
	{
		OnClickedEvent onClicked { get; }

		OnClickedBotonEvent onClickedElement { get; }
	}
}
