using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.scrollableFlotante, panelLayoutDynamicMethodTarget = "GetLayout")]
	public class TabsListaModelo
	{
		[Ignore]
		public IPanelLayoutAttribute layout;

		[ClickableLabelConValor]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		public List<LabelData> items = new List<LabelData>();

		public event Action<LabelData, int, TabsListaModelo> itemClicked;

		public IPanelLayoutAttribute GetLayout()
		{
			return layout;
		}

		[MemberBotonClickedListener(member = "items")]
		protected void OnItemClicked(IUIBoton elemento)
		{
			LabelData valueOrDefault = items.GetValueOrDefault(elemento.modelItemIndex);
			this.itemClicked?.Invoke(valueOrDefault, elemento.modelItemIndex, this);
		}
	}
}
