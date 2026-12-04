namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConfirmable : IUIElemento
	{
		bool confirmar { get; set; }

		ConfirmacionHandler confirmarDelegate { get; set; }

		string confirmarText { get; set; }
	}
}
