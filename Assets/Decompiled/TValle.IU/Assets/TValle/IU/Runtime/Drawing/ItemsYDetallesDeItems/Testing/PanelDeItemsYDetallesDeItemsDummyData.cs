using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Paneles;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Testing
{
	[RequireComponent(typeof(PanelDeItemsYDetallesDeItems))]
	public class PanelDeItemsYDetallesDeItemsDummyData : CustomMonobehaviour
	{
		[Serializable]
		public class Item
		{
			public ItemsListaModelo.Item itemEnLista;

			public DetallesDeItemModelo detalles;
		}

		public List<Item> dummyData = new List<Item>();

		private PanelDeItemsYDetallesDeItems m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<PanelDeItemsYDetallesDeItems>();
			m_panel.loadingItems += M_panel_loadingItems;
			m_panel.loadingDetalles += M_panel_loadingDetalles;
			m_panel.itemsFavoriteStateChanged += M_panel_itemsFavoriteStateChanged;
			m_panel.itemsClicked += M_panel_itemsClicked;
		}

		private void M_panel_loadingItems(bool soloFavoritos, string buscando, ref InformacionDetalladaDeItemsModelo modelo, PanelDeItemsYDetallesDeItems sender)
		{
			IEnumerable<ItemsListaModelo.Item> sourceCompleto = dummyData.Select((Item it) => it.itemEnLista);
			if (soloFavoritos)
			{
				sourceCompleto.Filtrar((ItemsListaModelo.Item item) => item.label, buscando, modelo.agenciasListaModelo.items, (ItemsListaModelo.Item item) => item.favorito);
			}
			else
			{
				sourceCompleto.Filtrar((ItemsListaModelo.Item item) => item.label, buscando, modelo.agenciasListaModelo.items);
			}
		}

		private void M_panel_loadingDetalles(ItemsListaModelo.Item item, int index, ref DetallesDeItemModelo modelo, PanelDeItemsYDetallesDeItems sender)
		{
			modelo = dummyData[index].detalles;
		}

		private void M_panel_itemsFavoriteStateChanged(bool newValue, ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender)
		{
		}

		private void M_panel_itemsClicked(ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender)
		{
		}
	}
}
