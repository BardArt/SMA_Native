using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[HeightDinamico(dinamicoMethodTarget = "GetHeight")]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo)]
	public class DesignerEditApparenceAlteratorModel
	{
		[NonSerialized]
		[Ignore]
		public string title = "Alterator";

		[Ignore]
		public Alterador currentAlterador;

		public List<float> valores;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		public List<MultipleValorElemento<string, float>> sliders;

		public string GetTittle()
		{
			return title;
		}

		public int GetHeight()
		{
			return 50 + sliders.Count * 30 + 20;
		}

		[MemberValueChangedListener(member = "sliders")]
		protected void OnSlider(IUIElementoConValor elemento)
		{
			if (sliders.ContieneIndex(elemento.modelItemIndex) && valores.ContieneIndex(elemento.modelItemIndex))
			{
				MultipleValorElemento<string, float> value = sliders[elemento.modelItemIndex];
				float value2 = (value.item2 = Convert.ToSingle(elemento.GetValor()));
				sliders[elemento.modelItemIndex] = value;
				valores[elemento.modelItemIndex] = value2;
				currentAlterador.ModificarValores(valores);
			}
			else
			{
				Debug.LogError("No se pudo actualizar el valro de alterador: " + currentAlterador?.nombre);
			}
		}
	}
}
