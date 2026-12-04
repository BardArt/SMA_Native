using System;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelDePortraitsEInformacionGeneral : PanelBaseSingleModel<InformacionGeneralDePortraitModelo>
	{
		public delegate void LoadingHandler(ref InformacionGeneralDePortraitModelo modelo, PanelDePortraitsEInformacionGeneral sender);

		public delegate void LoadingPortraitsHandler(bool soloFavoritos, string buscando, ref InformacionGeneralDePortraitModelo modelo, PanelDePortraitsEInformacionGeneral sender);

		public delegate void LoadingInformacionGeneraDePortraitHandler(PortraitsListaModelo.Item portraitsData, int index, ref object subModeloInformacionGeneralDePortrait, PanelDePortraitsEInformacionGeneral sender);

		public delegate void ItemsFavoriteStateChangedHandler(bool newValue, PortraitsListaModelo.Item portraitsData, PanelDePortraitsEInformacionGeneral sender);

		public InformacionGeneralDePortraitModelo currentModel => m_model;

		public event LoadingHandler loading;

		public event LoadingPortraitsHandler loadingItems;

		public event LoadingInformacionGeneraDePortraitHandler loadingInformacionGeneraDePortrait;

		public event ItemsFavoriteStateChangedHandler itemsFavoriteStateChanged;

		public event Action onCleared;

		protected override void OnBinding()
		{
			base.OnBinding();
			this.loading?.Invoke(ref m_model, this);
			OnLoading();
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.portraitsLista.soloFavoritosChanged += SoloFavoritosChanged;
			m_model.portraitsLista.buscandoChanged += BuscandoChanged;
			m_model.portraitsLista.favoriteStateChanged += FavoriteStateChanged;
			m_model.portraitsLista.itemClicked += ItemClicked;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.portraitsLista.soloFavoritosChanged -= SoloFavoritosChanged;
			m_model.portraitsLista.buscandoChanged -= BuscandoChanged;
			m_model.portraitsLista.favoriteStateChanged -= FavoriteStateChanged;
			m_model.portraitsLista.itemClicked -= ItemClicked;
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			this.onCleared?.Invoke();
		}

		private void OnLoading()
		{
			this.loadingItems?.Invoke(m_model.portraitsLista.soloFavoritos, m_model.portraitsLista.buscando, ref m_model, this);
		}

		private void SoloFavoritosChanged(bool arg1, PortraitsListaModelo arg2)
		{
			this.loadingItems?.Invoke(m_model.portraitsLista.soloFavoritos, m_model.portraitsLista.buscando, ref m_model, this);
			OnLoading();
			ReDrawLista();
		}

		private void BuscandoChanged(string arg1, PortraitsListaModelo arg2)
		{
			this.loadingItems?.Invoke(m_model.portraitsLista.soloFavoritos, m_model.portraitsLista.buscando, ref m_model, this);
			OnLoading();
			ReDrawLista();
			string key = "portraitsLista";
			if (base.UIPanel.elementoPorModelo.TryGetValue(key, out var value))
			{
				TMP_InputField buscadorInput = (value as ScrollablePanelConBuscadorYFavoritos).buscadorInput;
				buscadorInput.Select();
				buscadorInput.ActivateInputField();
				buscadorInput.caretPosition = buscadorInput.text.Length;
			}
		}

		private void FavoriteStateChanged(PortraitsListaModelo.Item item, int arg1, PortraitsListaModelo arg2)
		{
			this.itemsFavoriteStateChanged?.Invoke(item.favorito, item, this);
		}

		private void ItemClicked(PortraitsListaModelo.Item item, int arg1, PortraitsListaModelo arg2)
		{
			this.loadingInformacionGeneraDePortrait?.Invoke(item, arg1, ref m_model.informacionGeneral, this);
			ReDrawDetalles();
		}

		private void ReDrawLista()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "portraitsLista";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.portraitsLista, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(0));
		}

		public void ReDrawDetalles()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "informacionGeneral";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.informacionGeneral, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(1));
		}
	}
}
