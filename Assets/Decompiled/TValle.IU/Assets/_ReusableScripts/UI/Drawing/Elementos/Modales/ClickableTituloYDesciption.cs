using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Modales
{
	public class ClickableTituloYDesciption : BotonElementConfirmable, IUIElementoConLabel, IUIElemento, IUIElementoConDescripcion, IUIElementoConValor, IUIElementoConValorMutable, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura
	{
		public TextMeshProUGUI label2;

		public TextMeshProUGUI descripcion;

		private Color m_defaultColor;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		TextMeshProUGUI IUIElementoConDescripcion.descripcion => descripcion;

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label2 != null)
			{
				label2.text = string.Empty;
			}
		}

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
			if (valor != null)
			{
				IMultipleValorElemento<string, string, string, Color?, string> multipleValorElemento = (IMultipleValorElemento<string, string, string, Color?, string>)valor;
				labelV2.text = multipleValorElemento.item2;
				descripcion.text = multipleValorElemento.item3;
				if (label2 != null)
				{
					label2.text = multipleValorElemento.item5;
				}
				if (multipleValorElemento.item4.HasValue)
				{
					ColorBlock colors = m_boton.colors;
					colors.normalColor = multipleValorElemento.item4.Value;
					m_boton.colors = colors;
				}
				else
				{
					ColorBlock colors2 = m_boton.colors;
					colors2.normalColor = m_defaultColor;
					m_boton.colors = colors2;
				}
			}
		}

		public object GetValor()
		{
			throw new NotImplementedException();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
