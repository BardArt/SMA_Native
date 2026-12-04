using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class TituloElement : UIElemento, IUIElementoConDescripcionSimple, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConLabel
	{
		public SimpleTooltip tooltip;

		public TextMeshProUGUI text;

		private Color m_defaultColor;

		string IUIElementoConDescripcionSimple.descripcion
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

		public TextMeshProUGUI label => text;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (text == null)
			{
				throw new ArgumentNullException("text", "text null reference.");
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			base.Bind(modeloName, modeloType, isListItem);
			m_defaultColor = text.color;
			if (base.isBinded)
			{
				SetValor(initialValue, silenced: true);
			}
		}

		public void SetValor(object valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (valor == null)
			{
				return;
			}
			if (valor is IMultipleValorElemento<string, string, string, Color?>)
			{
				IMultipleValorElemento<string, string, string, Color?> multipleValorElemento = (IMultipleValorElemento<string, string, string, Color?>)valor;
				text.text = multipleValorElemento.item2;
				tooltip.infoLeft = multipleValorElemento.item3;
				if (multipleValorElemento.item4.HasValue)
				{
					text.color = multipleValorElemento.item4.Value;
				}
				else
				{
					text.color = m_defaultColor;
				}
			}
			else if (valor is IMultipleValorElemento<string, string, Color?>)
			{
				IMultipleValorElemento<string, string, Color?> multipleValorElemento2 = (IMultipleValorElemento<string, string, Color?>)valor;
				text.text = multipleValorElemento2.item1;
				tooltip.infoLeft = multipleValorElemento2.item2;
				if (multipleValorElemento2.item3.HasValue)
				{
					text.color = multipleValorElemento2.item3.Value;
				}
				else
				{
					text.color = m_defaultColor;
				}
			}
			else if (valor is IMultipleValorElemento<string, string>)
			{
				IMultipleValorElemento<string, string> multipleValorElemento3 = (IMultipleValorElemento<string, string>)valor;
				text.text = multipleValorElemento3.item1;
				tooltip.infoLeft = multipleValorElemento3.item2;
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
