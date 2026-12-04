using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Handlers;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class DeslizableElementToolTip : DeslizableElementBase, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConLabel, IUIElementoConDescripcionSimple
	{
		public TextMeshProUGUI label;

		public SliderValueText valueDrawer;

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
			if (slider == null)
			{
				throw new ArgumentNullException("slider", "slider null reference.");
			}
			if (valueDrawer == null)
			{
				throw new ArgumentNullException("valueDrawer", "valueDrawer null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				slider.onValueChanged.AddListener(OnSliderValueChanged);
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				slider.onValueChanged.AddListener(OnSliderValueChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (slider != null)
			{
				slider.onValueChanged.RemoveListener(OnSliderValueChanged);
			}
		}

		public override object GetValor()
		{
			if (base.modelType == typeof(int))
			{
				return Mathf.RoundToInt(slider.value);
			}
			return slider.value;
		}

		public override void SetValor(object valor, bool silenced)
		{
			if (silenced)
			{
				slider.onValueChanged.RemoveListener(OnSliderValueChanged);
			}
			try
			{
				if (valor is IMultipleValorElemento<string, float> multipleValorElemento)
				{
					slider.value = multipleValorElemento.item2;
					label.text = multipleValorElemento.item1;
					if (valor is IMultipleValorElemento<string, float, string> multipleValorElemento2)
					{
						((IUIElementoConDescripcionSimple)this).SetLocalizedText(multipleValorElemento2.item3);
					}
				}
				else
				{
					float value = Convert.ToSingle(valor);
					slider.value = value;
				}
			}
			finally
			{
				if (silenced)
				{
					slider.onValueChanged.AddListener(OnSliderValueChanged);
				}
			}
		}

		private void OnSliderValueChanged(float value)
		{
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
