using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class SimpleLabelElement : UIElemento, IUIElementoConLabel, IUIElemento
	{
		public TextMeshProUGUI text;

		public TextMeshProUGUI label => text;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (text == null)
			{
				throw new ArgumentNullException("text", "text null reference.");
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
