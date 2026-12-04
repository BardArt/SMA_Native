using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using TMPro;
using UnityEngine;

namespace Assets.TValle.UI.Runtime.Drawing.ItemsYDetallesDeItems.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelDeItemsYDetallesDeItems : PanelBaseSingleModel<InformacionDetalladaDeItemsModelo>
	{
		public delegate void LoadingHandler(ref InformacionDetalladaDeItemsModelo modelo, PanelDeItemsYDetallesDeItems sender);

		public delegate void LoadingItemsHandler(bool soloFavoritos, string buscando, ref InformacionDetalladaDeItemsModelo modelo, PanelDeItemsYDetallesDeItems sender);

		public delegate void LoadingDetallesHandler(ItemsListaModelo.Item item, int index, ref DetallesDeItemModelo modelo, PanelDeItemsYDetallesDeItems sender);

		public delegate void ItemsFavoriteStateChangedHandler(bool newValue, ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender);

		public delegate void ItemsClickedHandler(ItemsListaModelo.Item item, PanelDeItemsYDetallesDeItems sender);

		public delegate void DetallesAccionHandler(string itemID, DetallesDeItemModelo detalles, PanelDeItemsYDetallesDeItems sender);

		public InformacionDetalladaDeItemsModelo agenciasModel => m_model;

		public event LoadingHandler loading;

		public event LoadingItemsHandler loadingItems;

		public event LoadingDetallesHandler loadingDetalles;

		public event ItemsFavoriteStateChangedHandler itemsFavoriteStateChanged;

		public event ItemsClickedHandler itemsClicked;

		public event DetallesAccionHandler accion1Clicked;

		protected override void OnBinding()
		{
			base.OnBinding();
			this.loading?.Invoke(ref m_model, this);
			OnLoading();
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.agenciasListaModelo.soloFavoritosChanged += AgenciasListaModelo_soloFavoritosChanged;
			m_model.agenciasListaModelo.buscandoChanged += AgenciasListaModelo_buscandoChanged;
			m_model.agenciasListaModelo.favoriteStateChanged += AgenciasListaModelo_favoriteStateChanged;
			m_model.agenciasListaModelo.itemClicked += AgenciasListaModelo_itemClicked;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.agenciasListaModelo.soloFavoritosChanged -= AgenciasListaModelo_soloFavoritosChanged;
			m_model.agenciasListaModelo.buscandoChanged -= AgenciasListaModelo_buscandoChanged;
			m_model.agenciasListaModelo.favoriteStateChanged -= AgenciasListaModelo_favoriteStateChanged;
			m_model.agenciasListaModelo.itemClicked -= AgenciasListaModelo_itemClicked;
		}

		private void OnLoading()
		{
			this.loadingItems?.Invoke(m_model.agenciasListaModelo.soloFavoritos, m_model.agenciasListaModelo.buscando, ref m_model, this);
		}

		private void AgenciasListaModelo_buscandoChanged(string arg1, ItemsListaModelo arg2)
		{
			this.loadingItems?.Invoke(m_model.agenciasListaModelo.soloFavoritos, m_model.agenciasListaModelo.buscando, ref m_model, this);
			OnLoading();
			ReDrawLista();
			string key = "agenciasListaModelo";
			if (base.UIPanel.elementoPorModelo.TryGetValue(key, out var value))
			{
				TMP_InputField buscadorInput = (value as ScrollablePanelConBuscadorYFavoritos).buscadorInput;
				buscadorInput.Select();
				buscadorInput.ActivateInputField();
				buscadorInput.caretPosition = buscadorInput.text.Length;
			}
		}

		private void AgenciasListaModelo_soloFavoritosChanged(bool arg1, ItemsListaModelo arg2)
		{
			this.loadingItems?.Invoke(m_model.agenciasListaModelo.soloFavoritos, m_model.agenciasListaModelo.buscando, ref m_model, this);
			OnLoading();
			ReDrawLista();
		}

		private void AgenciasListaModelo_favoriteStateChanged(ItemsListaModelo.Item item, int arg1, ItemsListaModelo arg2)
		{
			this.itemsFavoriteStateChanged?.Invoke(item.favorito, item, this);
		}

		private void AgenciasListaModelo_itemClicked(ItemsListaModelo.Item item, int arg1, ItemsListaModelo arg2)
		{
			m_model.detalles.accion1 -= Detalles_accion1;
			this.loadingDetalles?.Invoke(item, arg1, ref m_model.detalles, this);
			m_model.detalles.ID = item.ID;
			m_model.detalles.accion1 += Detalles_accion1;
			ReDrawDetalles();
		}

		private void Detalles_accion1(DetallesDeItemModelo obj)
		{
			this.accion1Clicked?.Invoke(obj?.ID, obj, this);
		}

		private void ReDrawDetalles()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "detalles";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.detalles, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(1));
		}

		private void ReDrawLista()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "agenciasListaModelo";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.agenciasListaModelo, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(0));
		}
	}
}
