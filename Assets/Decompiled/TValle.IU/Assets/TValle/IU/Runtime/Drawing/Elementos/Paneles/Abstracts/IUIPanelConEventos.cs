using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanelConEventos : IUIPanel, IUIElemento
	{
		UIPanelEvent onEvent { get; }
	}
}
