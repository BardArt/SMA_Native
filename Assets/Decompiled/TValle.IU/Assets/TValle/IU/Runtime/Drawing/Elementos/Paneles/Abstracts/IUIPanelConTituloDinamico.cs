using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanelConTituloDinamico : IUIPanel, IUIElemento
	{
		IUIElementoConLabel title { get; }

		void SetTitleElemento(IUIElementoConLabel title);
	}
}
