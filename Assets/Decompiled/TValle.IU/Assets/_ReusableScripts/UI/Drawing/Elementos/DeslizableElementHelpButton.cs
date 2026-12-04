using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Handlers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	public class DeslizableElementHelpButton : DeslizableElementBase, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConLabel, IUIBoton
	{
		public TextMeshProUGUI label;

		public Button boton;

		public SliderValueText valueDrawer;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		public OnClickedEvent onClicked = new OnClickedEvent();

		public OnClickedBotonEvent onClickedElement = new OnClickedBotonEvent();

		TextMeshProUGUI IUIElementoConLabel.label => label;

		OnClickedEvent IUIBoton.onClicked => onClicked;

		OnClickedBotonEvent IUIBoton.onClickedElement => onClickedElement;

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (boton == null)
			{
				throw new ArgumentNullException("boton", "descripcion null reference.");
			}
			if (slider == null)
			{
				throw new ArgumentNullException("slider", "slider null reference.");
			}
			if (valueDrawer == null)
			{
				throw new ArgumentNullException("valueDrawer", "valueDrawer null reference.");
			}
			boton.onClick.AddListener(CallHelpClickEvents);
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
			if (boton != null)
			{
				boton.onClick.RemoveListener(CallHelpClickEvents);
			}
		}

		protected void CallHelpClickEvents()
		{
			onClicked?.Invoke();
			onClickedElement?.Invoke(this);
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
				float value = Convert.ToSingle(valor);
				slider.value = value;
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
