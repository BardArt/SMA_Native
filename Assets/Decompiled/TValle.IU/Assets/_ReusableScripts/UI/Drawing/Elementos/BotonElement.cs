using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class BotonElement : BotonElementBase, IUIElementoConLabel, IUIElemento
	{
		public TextMeshProUGUI label;

		public Button boton => m_boton;

		TextMeshProUGUI IUIElementoConLabel.label => label;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
		}

		protected override void OnElementoClicked()
		{
			CallEvents();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
