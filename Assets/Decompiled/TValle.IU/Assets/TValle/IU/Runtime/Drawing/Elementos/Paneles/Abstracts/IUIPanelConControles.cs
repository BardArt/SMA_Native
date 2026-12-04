using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanelConControles : IUIPanel, IUIElemento
	{
		Transform padreParaControles { get; }
	}
}
