using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class TituloYDesciptionElement : UIElemento, IUIElementoConLabel, IUIElemento, IUIElementoConDescripcion
	{
		public TextMeshProUGUI label;

		public TextMeshProUGUI descripcion;

		TextMeshProUGUI IUIElementoConLabel.label => label;

		TextMeshProUGUI IUIElementoConDescripcion.descripcion => descripcion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (descripcion == null)
			{
				throw new ArgumentNullException("descripcion", "descripcion null reference.");
			}
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
