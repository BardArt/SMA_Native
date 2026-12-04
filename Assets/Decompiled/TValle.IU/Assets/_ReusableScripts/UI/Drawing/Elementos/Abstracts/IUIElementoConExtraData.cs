using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConExtraData : IUIElemento
	{
		IReadOnlyList<Func<object>> extradata { get; set; }
	}
}
