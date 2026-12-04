using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ClickableLabel : BotonElementBase, IUIElementoConLabel, IUIElemento
	{
		public TextMeshProUGUI label;

		TextMeshProUGUI IUIElementoConLabel.label => label;

		protected override void OnElementoClicked()
		{
			CallEvents();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
