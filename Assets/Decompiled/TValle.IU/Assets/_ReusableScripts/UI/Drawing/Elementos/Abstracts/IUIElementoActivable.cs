using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoActivable : IUIElemento, IUIElementoRefreshable
	{
		bool isActivated { get; }

		bool activatedInitialState { set; }

		IReadOnlyList<Func<bool>> canBeActivatedDelegates { get; set; }
	}
}
