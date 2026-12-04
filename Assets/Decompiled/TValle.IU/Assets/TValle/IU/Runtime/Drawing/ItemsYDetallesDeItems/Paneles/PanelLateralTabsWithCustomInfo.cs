using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Paneles
{
	public class PanelLateralTabsWithCustomInfo : PanelBaseSingleModel<TabsWithCustomInfoModelo>
	{
		public delegate void LoadingHandler(ref TabsWithCustomInfoModelo modelo, PanelLateralTabsWithCustomInfo sender);

		public delegate void LoadingPortraitsHandler(ref TabsWithCustomInfoModelo modelo, PanelLateralTabsWithCustomInfo sender);

		public delegate void LoadingInformacionGeneraDePortraitHandler(LabelData itemData, int index, ref object subModeloInformacionGeneral, PanelLateralTabsWithCustomInfo sender);

		public TabsWithCustomInfoModelo currentModel => m_model;

		public event LoadingHandler loading;

		public event LoadingPortraitsHandler loadingItems;

		public event LoadingInformacionGeneraDePortraitHandler loadingInformacionGenera;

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
			m_model.tabsList.itemClicked += ItemClicked;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.tabsList.itemClicked -= ItemClicked;
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			this.onCleared?.Invoke();
		}

		private void OnLoading()
		{
			this.loadingItems?.Invoke(ref m_model, this);
		}

		private void ItemClicked(LabelData item, int arg1, TabsListaModelo arg2)
		{
			this.loadingInformacionGenera?.Invoke(item, arg1, ref m_model.informacionGeneral, this);
			ReDrawDetalles();
		}

		public void ReDrawLista()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "tabsList";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.tabsList, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(0));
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
