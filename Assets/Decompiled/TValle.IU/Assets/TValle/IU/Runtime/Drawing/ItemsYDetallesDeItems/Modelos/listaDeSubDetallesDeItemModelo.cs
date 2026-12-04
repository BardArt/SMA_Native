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
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainer, heightMod = 0.5f)]
	public class listaDeSubDetallesDeItemModelo
	{
		[Serializable]
		public class Par : IMultipleValorElemento<string, string, string, string>, IMultipleValorElemento<string, string, string>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
		{
			public string label1 = "-----";

			public string label2 = "-----";

			public string descripcion1 = string.Empty;

			string IMultipleValorElemento<string>.item1 => label1;

			string IMultipleValorElemento<string, string>.item2 => label2;

			string IMultipleValorElemento<string, string, string>.item3 => descripcion1;

			string IMultipleValorElemento<string, string, string, string>.item4 => ":";

			public Par()
			{
			}

			public Par(string Label1, string Label2, string Descripcion1)
			{
				label1 = Label1;
				label2 = Label2;
				descripcion1 = Descripcion1;
			}
		}

		[Ignore]
		public string nombre = "---";

		[LayoutConfigUI(height = 25)]
		[LayoutConfigUI(height = 25)]
		[LayoutConfigUI(height = 25)]
		[FontProConfigUI(color = ColorEnum.pink, fontStyle = FontStyles.Italic)]
		[FontProConfigUI(color = ColorEnum.white)]
		[FontProConfigUI(color = ColorEnum.gray)]
		[LabelPar]
		public List<Par> subDetalles = new List<Par>
		{
			new Par("-----", "-----", string.Empty)
		};

		public string GetTittle()
		{
			return nombre;
		}
	}
}
