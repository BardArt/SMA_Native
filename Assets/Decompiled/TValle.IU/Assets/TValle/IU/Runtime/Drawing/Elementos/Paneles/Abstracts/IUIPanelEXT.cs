using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public static class IUIPanelEXT
	{
		public static bool EsPadreDe(this IUIPanel panel, IUIElemento elemento)
		{
			return esPadreDe(panel, elemento);
		}

		private static bool esPadreDe(IUIPanel panel, IUIElemento elemento)
		{
			foreach (KeyValuePair<string, IUIElemento> item in panel.elementoPorModelo)
			{
				if (elemento == item.Value)
				{
					return true;
				}
			}
			foreach (KeyValuePair<string, IUIElemento> item2 in panel.elementoPorModelo)
			{
				if (item2.Value is IUIPanel panel2 && esPadreDe(panel2, elemento))
				{
					return true;
				}
			}
			return false;
		}
	}
}
