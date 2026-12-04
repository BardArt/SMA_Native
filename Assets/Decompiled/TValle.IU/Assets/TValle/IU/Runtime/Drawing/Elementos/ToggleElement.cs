using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ToggleElement : ToggleElementSinDescripcion, IUIElementoConDescripcion, IUIElemento
	{
		public TextMeshProUGUI descripcion;

		TextMeshProUGUI IUIElementoConDescripcion.descripcion => descripcion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (descripcion == null)
			{
				throw new ArgumentNullException("descripcion", "descripcion null reference.");
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
