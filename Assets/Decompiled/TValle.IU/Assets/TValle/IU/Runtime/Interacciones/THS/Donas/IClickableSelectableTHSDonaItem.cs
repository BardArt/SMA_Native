namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public interface IClickableSelectableTHSDonaItem
	{
		OnClickItemOpcionDeTHSDonaEvent onOpcionClicked { get; }

		OnClickItemOpcionDeTHSDonaEvent onOpcionSelectionChanged { get; }
	}
}
