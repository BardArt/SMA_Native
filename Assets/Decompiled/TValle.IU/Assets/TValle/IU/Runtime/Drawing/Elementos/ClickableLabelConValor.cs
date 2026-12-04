using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ClickableLabelConValor : ClickableLabel, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura
	{
		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		[SerializeField]
		private object m_valor;

		private Color m_defaultColor;

		public OnValueChanged onValueChanged => m_onValueChanged;

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			Bind(modeloName, modeloType, isListItem);
			m_defaultColor = m_boton.colors.normalColor;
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
			if (valor is IMultipleValorElemento<string, string, Color?>)
			{
				IMultipleValorElemento<string, string, Color?> multipleValorElemento = (IMultipleValorElemento<string, string, Color?>)valor;
				label.text = multipleValorElemento.item2;
				m_valor = multipleValorElemento.item1;
				if (multipleValorElemento.item3.HasValue)
				{
					ColorBlock colors = m_boton.colors;
					colors.normalColor = multipleValorElemento.item3.Value;
					m_boton.colors = colors;
				}
				else
				{
					ColorBlock colors2 = m_boton.colors;
					colors2.normalColor = m_defaultColor;
					m_boton.colors = colors2;
				}
			}
			else if (valor is IMultipleValorElemento<string, object>)
			{
				IMultipleValorElemento<string, object> multipleValorElemento2 = (IMultipleValorElemento<string, object>)valor;
				label.text = multipleValorElemento2.item1;
				m_valor = multipleValorElemento2.item2;
			}
		}

		public object GetValor()
		{
			return m_valor;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
