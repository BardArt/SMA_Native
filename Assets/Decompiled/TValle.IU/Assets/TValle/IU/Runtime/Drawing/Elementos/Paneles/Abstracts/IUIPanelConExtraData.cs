using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanelConExtraData : IUIPanel, IUIElemento
	{
		IReadOnlyDictionary<string, Func<object>> extradata { get; }

		void SetExtraData(Dictionary<string, Func<object>> Extradata);
	}
}
