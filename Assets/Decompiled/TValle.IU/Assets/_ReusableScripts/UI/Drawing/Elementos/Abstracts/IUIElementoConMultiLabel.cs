using System.Collections.Generic;
using TMPro;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConMultiLabel : IUIElemento
	{
		IReadOnlyList<TextMeshProUGUI> labels { get; }
	}
}
