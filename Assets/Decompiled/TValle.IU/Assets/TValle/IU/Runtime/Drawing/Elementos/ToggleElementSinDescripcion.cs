using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ToggleElementSinDescripcion : UIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConLabel
	{
		public TextMeshProUGUI label;

		public Toggle toggle;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		TextMeshProUGUI IUIElementoConLabel.label => label;

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (toggle == null)
			{
				throw new ArgumentNullException("toggle", "toggle null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				toggle.onValueChanged.AddListener(_OnValueChanged);
			}
		}

		public virtual void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				toggle.onValueChanged.AddListener(_OnValueChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (toggle != null)
			{
				toggle.onValueChanged.RemoveListener(_OnValueChanged);
			}
		}

		public object GetValor()
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			return toggle.isOn;
		}

		public void SetValor(object valor, bool silenced)
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			if (silenced)
			{
				toggle.onValueChanged.RemoveListener(_OnValueChanged);
			}
			try
			{
				toggle.isOn = Convert.ToBoolean(valor);
			}
			finally
			{
				if (silenced)
				{
					toggle.onValueChanged.AddListener(_OnValueChanged);
				}
			}
		}

		private void _OnValueChanged(bool value)
		{
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
