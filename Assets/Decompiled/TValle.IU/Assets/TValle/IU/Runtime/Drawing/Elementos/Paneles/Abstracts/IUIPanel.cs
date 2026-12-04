using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	public interface IUIPanel : IUIElemento
	{
		IReadOnlyDictionary<string, IUIElemento> elementoPorModelo { get; }

		Image panel { get; }

		int getParentCount { get; }

		Scrollbar scrollbar { get; }

		ScrollRect scrollRectUI { get; }

		bool requiereFixDeScrollRect { get; }

		void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares);

		void AddElementOnAsyncMode(string model, IUIElemento element);

		void ReplaceElemento(IUIElemento elemento);

		Transform GetParentPara(int index);
	}
}
