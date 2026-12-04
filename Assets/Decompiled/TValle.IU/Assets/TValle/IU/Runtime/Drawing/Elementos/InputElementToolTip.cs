using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class InputElementToolTip : UIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConLabel, IUIElementoConDescripcionSimple
	{
		public TextMeshProUGUI label;

		public TMP_InputField inputField;

		public SimpleTooltip tooltip;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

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

		TextMeshProUGUI IUIElementoConLabel.label => label;

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
			if (inputField == null)
			{
				throw new ArgumentNullException("inputField", "inputField null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				inputField.onEndEdit.AddListener(OnEndEdit);
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				inputField.onEndEdit.AddListener(OnEndEdit);
				SetValor(initialValue, silenced: true);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (inputField != null)
			{
				inputField.onEndEdit.RemoveListener(OnEndEdit);
			}
		}

		public object GetValor()
		{
			return inputField.text;
		}

		public void SetValor(object valor, bool silenced)
		{
			if (silenced)
			{
				inputField.onEndEdit.RemoveListener(OnEndEdit);
			}
			try
			{
				if (valor is IMultipleValorElemento<string, string> multipleValorElemento)
				{
					inputField.text = multipleValorElemento.item2;
					label.text = multipleValorElemento.item1;
					if (valor is IMultipleValorElemento<string, string, string> multipleValorElemento2)
					{
						((IUIElementoConDescripcionSimple)this).SetLocalizedText(multipleValorElemento2.item3);
					}
				}
				else
				{
					string text = Convert.ToString(valor);
					inputField.text = text;
				}
			}
			finally
			{
				if (silenced)
				{
					inputField.onEndEdit.AddListener(OnEndEdit);
				}
			}
		}

		private void OnEndEdit(string value)
		{
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
