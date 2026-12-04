using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class BotonElementConValor : BotonElement, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura
	{
		private object m_dataModel;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		public OnValueChanged onValueChanged => m_onValueChanged;

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			Bind(modeloName, modeloType, isListItem);
			m_dataModel = initialValue;
		}

		public object GetValor()
		{
			return m_dataModel;
		}

		public void SetValor(object valor, bool silenced)
		{
			object dataModel = m_dataModel;
			m_dataModel = valor;
			if (!silenced && dataModel != valor)
			{
				m_onValueChanged?.Invoke(this);
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
