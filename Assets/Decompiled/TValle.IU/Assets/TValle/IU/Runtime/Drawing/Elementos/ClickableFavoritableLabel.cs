using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ClickableFavoritableLabel : ClickableLabel, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura
	{
		[SerializeField]
		private Toggle m_toggle;

		[SerializeField]
		private TextMeshProUGUI m_resaltoText;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		private Color m_defaultColor;

		public Toggle toggle => m_toggle;

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_toggle == null)
			{
				throw new ArgumentNullException("m_toggle", "m_toggle null reference.");
			}
			m_toggle.isOn = false;
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			Bind(modeloName, modeloType, isListItem);
			m_defaultColor = m_boton.colors.normalColor;
			m_toggle.isOn = false;
			if (base.isBinded)
			{
				m_toggle.onValueChanged.AddListener(onSelectionChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		private void onSelectionChanged(bool selected)
		{
			m_onValueChanged?.Invoke(this);
		}

		public void SetValor(object valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (valor != null)
			{
				IMultipleValorElemento<string, string, bool, Color?, string> multipleValorElemento = (IMultipleValorElemento<string, string, bool, Color?, string>)valor;
				label.text = multipleValorElemento.item2;
				SetValor(multipleValorElemento.item3, silenced);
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
				if (string.IsNullOrWhiteSpace(multipleValorElemento.item5))
				{
					m_resaltoText?.gameObject.SetActive(value: false);
				}
				else if (m_resaltoText != null)
				{
					m_resaltoText.gameObject.SetActive(value: true);
					m_resaltoText.text = multipleValorElemento.item5;
				}
			}
		}

		public void SetValor(bool valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (silenced)
			{
				m_toggle.onValueChanged.RemoveListener(onSelectionChanged);
			}
			try
			{
				m_toggle.isOn = valor;
			}
			finally
			{
				if (silenced)
				{
					m_toggle.onValueChanged.AddListener(onSelectionChanged);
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
