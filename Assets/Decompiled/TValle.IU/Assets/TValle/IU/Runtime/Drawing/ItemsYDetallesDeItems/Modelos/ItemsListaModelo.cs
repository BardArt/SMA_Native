using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.scrollableFlotanteBuscable)]
	public class ItemsListaModelo
	{
		[Serializable]
		public class Item : IMultipleValorElemento<string, string, bool, Color?, string>, IMultipleValorElemento<string, string, bool, Color?>, IMultipleValorElemento<string, string, bool>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
		{
			public string ID;

			public string label;

			public bool favorito;

			public Color? color;

			public string resaltoText;

			public string item1 => ID;

			public string item2 => label;

			public bool item3 => favorito;

			public Color? item4 => color;

			public string item5 => resaltoText;

			public Item()
			{
			}

			public Item(string id, string Label, bool esFavorito, Color? Color, string ResaltoText)
			{
				ID = id;
				label = Label;
				favorito = esFavorito;
				color = Color;
				resaltoText = ResaltoText;
			}
		}

		[Ignore]
		[SerializeField]
		private bool m_soloFavoritos;

		[Ignore]
		[SerializeField]
		private string m_buscando;

		[ClickableFavoritableLabel]
		public List<Item> items = new List<Item>();

		[ModeloExtraData(para = "SOLO_FAVORITOS")]
		public bool soloFavoritos
		{
			get
			{
				return m_soloFavoritos;
			}
			set
			{
				m_soloFavoritos = value;
			}
		}

		[ModeloExtraData(para = "BUSCANDO")]
		public string buscando
		{
			get
			{
				return m_buscando;
			}
			set
			{
				m_buscando = value;
			}
		}

		public event Action<bool, ItemsListaModelo> soloFavoritosChanged;

		public event Action<string, ItemsListaModelo> buscandoChanged;

		public event Action<Item, int, ItemsListaModelo> favoriteStateChanged;

		public event Action<Item, int, ItemsListaModelo> itemClicked;

		[MemberValueChangedListener(member = "items")]
		protected void OnFavoriteStateChanged(IUIElementoConValor elemento)
		{
			Item valueOrDefault = items.GetValueOrDefault(elemento.modelItemIndex);
			valueOrDefault.favorito = !valueOrDefault.favorito;
			this.favoriteStateChanged?.Invoke(valueOrDefault, elemento.modelItemIndex, this);
		}

		[MemberBotonClickedListener(member = "items")]
		protected void OnItemClicked(IUIBoton elemento)
		{
			Item valueOrDefault = items.GetValueOrDefault(elemento.modelItemIndex);
			this.itemClicked?.Invoke(valueOrDefault, elemento.modelItemIndex, this);
		}

		[PanelEventListener]
		protected void OnPanelEvent(string eventID, object data, IUIPanelConEventos panel)
		{
			if (!(eventID == "BUSCANDO"))
			{
				if (!(eventID == "SOLO_FAVORITOS"))
				{
					throw new ArgumentOutOfRangeException(eventID.ToString());
				}
				m_soloFavoritos = Convert.ToBoolean(data);
				this.soloFavoritosChanged?.Invoke(m_soloFavoritos, this);
			}
			else
			{
				m_buscando = Convert.ToString(data);
				this.buscandoChanged?.Invoke(m_buscando, this);
			}
		}
	}
}
