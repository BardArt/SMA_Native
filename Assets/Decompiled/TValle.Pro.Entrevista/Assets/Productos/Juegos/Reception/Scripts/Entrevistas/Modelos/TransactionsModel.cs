using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[Label("Transactions")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo)]
	public class TransactionsModel
	{
		[Serializable]
		public class Item : IMultipleValorElemento<string, string, string, Color?, string>, IMultipleValorElemento<string, string, string, Color?>, IMultipleValorElemento<string, string, string>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
		{
			public string ID;

			public string label;

			public string descripcion;

			public Color? color;

			public string date;

			public string item1 => ID;

			public string item2 => label;

			public string item3 => descripcion;

			public Color? item4 => color;

			public string item5 => date;

			public Item()
			{
			}

			public Item(string id, string Label, string Descripcion, Color? Color, string Date)
			{
				ID = id;
				label = Label;
				descripcion = Descripcion;
				color = Color;
				date = Date;
			}
		}

		[ClickableLabelDescriptableCompacto(confirmar = false)]
		public List<Item> items = new List<Item>();

		public event Action<Item, int, TransactionsModel> itemClicked;

		[MemberBotonClickedListener(member = "items")]
		protected void OnItemClicked(IUIBoton elemento)
		{
			Item valueOrDefault = items.GetValueOrDefault(elemento.modelItemIndex);
			this.itemClicked?.Invoke(valueOrDefault, elemento.modelItemIndex, this);
		}
	}
}
