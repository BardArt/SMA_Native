namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConDescripcionSimple : IUIElemento
	{
		string descripcion { get; set; }

		float widthMod { get; set; }
	}
}
