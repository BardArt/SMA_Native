using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.scrollableFlotanteBuscableDePortraits, panelLayoutDynamicMethodTarget = "GetLayout", width = 250)]
	public class PortraitsListaModelo
	{
		[Serializable]
		public class Item : IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, string, bool>, IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, string>, IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
		{
			public string ID;

			public string nombreCompleto;

			public SelectablePortraitCargarThumbnailHandler loader;

			public string resaltoText;

			public bool favorito;

			public string item1 => ID;

			public string item2 => nombreCompleto;

			public SelectablePortraitCargarThumbnailHandler item3 => loader;

			public string item4 => resaltoText;

			public bool item5 => favorito;

			public Item()
			{
			}

			public Item(string id, string NombreCompleto, SelectablePortraitCargarThumbnailHandler Loader, string ResaltoText, bool esFavorito)
			{
				ID = id;
				nombreCompleto = NombreCompleto;
				loader = Loader;
				resaltoText = ResaltoText;
				favorito = esFavorito;
			}
		}

		[Ignore]
		public IPanelLayoutAttribute layout;

		[Ignore]
		[SerializeField]
		private bool m_soloFavoritos;

		[Ignore]
		[SerializeField]
		private string m_buscando;

		[FavoritableGenericPortrait]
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

		public event Action<bool, PortraitsListaModelo> soloFavoritosChanged;

		public event Action<string, PortraitsListaModelo> buscandoChanged;

		public event Action<Item, int, PortraitsListaModelo> favoriteStateChanged;

		public event Action<Item, int, PortraitsListaModelo> itemClicked;

		public IPanelLayoutAttribute GetLayout()
		{
			return layout;
		}

		[MemberValueChangedListener(member = "items")]
		protected void OnFavoriteStateChanged(IUIElementoConValor elemento)
		{
			Item valueOrDefault = items.GetValueOrDefault(elemento.modelItemIndex);
			valueOrDefault.favorito = !valueOrDefault.favorito;
			this.favoriteStateChanged?.Invoke(valueOrDefault, elemento.modelItemIndex, this);
		}

		[MemberClickedListener(member = "items")]
		protected void OnItemClicked(IUIElementoClickable elemento)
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
