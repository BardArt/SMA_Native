using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanelConBotones : IUIPanel, IUIElemento
	{
		Transform padreParaBotones { get; }

		void AddBotones(IEnumerable<KeyValuePair<string, IUIElemento>> pares);
	}
}
