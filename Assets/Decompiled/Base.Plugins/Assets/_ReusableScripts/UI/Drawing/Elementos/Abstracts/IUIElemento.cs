using System;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElemento
	{
		string name { get; }

		Transform transform { get; }

		Transform panelTransform { get; }

		bool isBinded { get; }

		int modelItemIndex { get; }

		string modelName { get; }

		Type modelType { get; }

		void Bind(string modeloName, Type modeloType, bool isListItem);

		void AddedTo(Transform PanelTransform);
	}
}
