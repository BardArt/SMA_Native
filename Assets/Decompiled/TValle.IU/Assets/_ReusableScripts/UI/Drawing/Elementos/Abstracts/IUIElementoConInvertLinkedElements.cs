using System.Collections.Generic;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConInvertLinkedElements : IUIElemento
	{
		IReadOnlyList<IUIElemento> InvertLinked { get; set; }
	}
}
