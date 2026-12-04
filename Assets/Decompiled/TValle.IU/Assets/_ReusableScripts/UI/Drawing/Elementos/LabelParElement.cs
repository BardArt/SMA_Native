using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class LabelParElement : UIElemento, IUIElementoConDescripcionSimple, IUIElemento, IUIElementoConMultiLabel, IUIElementoConValorSoloEscritura, IUIElementoConLabel
	{
		public SimpleTooltip tooltip;

		public TextMeshProUGUI label1;

		public TextMeshProUGUI separador;

		public TextMeshProUGUI label2;

		private TextMeshProUGUI[] m_labels;

		public string descripcion
		{
			get
			{
				return tooltip.infoLeft;
			}
			set
			{
				tooltip.infoLeft = value;
			}
		}

		float IUIElementoConDescripcionSimple.widthMod
		{
			get
			{
				return tooltip.widthMod;
			}
			set
			{
				tooltip.widthMod = value;
			}
		}

		public IReadOnlyList<TextMeshProUGUI> labels
		{
			get
			{
				if (m_labels == null)
				{
					m_labels = new TextMeshProUGUI[3] { label1, label2, separador };
				}
				return m_labels;
			}
		}

		public OnValueChanged onValueChanged => null;

		TextMeshProUGUI IUIElementoConLabel.label => label1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label2 == null)
			{
				throw new ArgumentNullException("label2", "label2 null reference.");
			}
			if (separador == null)
			{
				throw new ArgumentNullException("separador", "separador null reference.");
			}
			if (label1 == null)
			{
				throw new ArgumentNullException("label1", "label1 null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				SetValor(initialValue, silenced: true);
			}
		}

		public void SetValor(object valor, bool silenced)
		{
			if (valor != null)
			{
				if (valor is IMultipleValorElemento<string, string, string, string>)
				{
					IMultipleValorElemento<string, string, string, string> multipleValorElemento = (IMultipleValorElemento<string, string, string, string>)valor;
					label1.text = multipleValorElemento.item1;
					label2.text = multipleValorElemento.item2;
					((IUIElementoConDescripcionSimple)this).SetLocalizedText(multipleValorElemento.item3);
					separador.text = multipleValorElemento.item4;
				}
				else
				{
					label2.text = valor.ToString();
				}
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
