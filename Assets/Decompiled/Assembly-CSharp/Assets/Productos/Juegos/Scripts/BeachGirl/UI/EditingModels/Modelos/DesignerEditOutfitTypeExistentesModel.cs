using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[Label("Select an item to add")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 350)]
	public class DesignerEditOutfitTypeExistentesModel
	{
		[ClickableLabelConValor]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		public List<MultipleValorElemento<string, object>> piezas;

		public event Action<string> itemClicked;

		public void LoadElements(MapaDeRopa.TipoDePrenda tipo)
		{
			RopaParaAvatarUnificado singleton = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			piezas = (from d in singleton.prendasPorTipo[tipo]
				where singleton.PiezaEsMainPrenda(d.stringId) && d.paraSexo == Sexo.femenino
				select new MultipleValorElemento<string, object>(d.nombreCompleto.GetLocalizedText(), d.stringId)).ToList();
		}

		[MemberBotonClickedListener(member = "piezas")]
		protected void OnPiezaClicked(IUIBoton elemento)
		{
			MultipleValorElemento<string, object> valueOrDefault = piezas.GetValueOrDefault(elemento.modelItemIndex);
			IUIElementoConValor iUIElementoConValor = elemento as IUIElementoConValor;
			string text = null;
			if (iUIElementoConValor != null)
			{
				text = iUIElementoConValor.GetValor() as string;
			}
			if (text == null)
			{
				text = valueOrDefault.item2 as string;
			}
			if (text == null)
			{
				Debug.LogError("No se pudo obtener el id de prenda seleccionada " + valueOrDefault.item1);
			}
			else
			{
				this.itemClicked?.Invoke(text);
			}
		}
	}
}
