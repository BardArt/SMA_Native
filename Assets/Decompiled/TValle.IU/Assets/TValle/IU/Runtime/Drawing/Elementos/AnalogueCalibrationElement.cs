using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Handlers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class AnalogueCalibrationElement : UIElemento, IUIElementoConMultiLabel, IUIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IUIElementoConDescripcion
	{
		public TextMeshProUGUI labelPositive;

		public TextMeshProUGUI labelNegative;

		public TextMeshProUGUI labelAutoCal;

		public Slider sliderPositive;

		public Slider sliderNegative;

		public Slider sliderAutoCal;

		public SliderValueText valueDrawerPositive;

		public SliderValueText valueDrawerNegative;

		private TextMeshProUGUI[] m_labels;

		public TextMeshProUGUI descripcion;

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		TextMeshProUGUI IUIElementoConDescripcion.descripcion => descripcion;

		IReadOnlyList<TextMeshProUGUI> IUIElementoConMultiLabel.labels
		{
			get
			{
				if (m_labels == null)
				{
					m_labels = new TextMeshProUGUI[3] { labelPositive, labelNegative, labelAutoCal };
				}
				return m_labels;
			}
		}

		public OnValueChanged onValueChanged => m_onValueChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (labelPositive == null)
			{
				throw new ArgumentNullException("labelPositive", "labelPositive null reference.");
			}
			if (labelNegative == null)
			{
				throw new ArgumentNullException("labelNegative", "labelNegative null reference.");
			}
			if (labelAutoCal == null)
			{
				throw new ArgumentNullException("labelAutoCal", "labelAutoCal null reference.");
			}
			if (descripcion == null)
			{
				throw new ArgumentNullException("descripcion", "descripcion null reference.");
			}
			if (sliderPositive == null)
			{
				throw new ArgumentNullException("sliderPositive", "sliderPositive null reference.");
			}
			if (sliderNegative == null)
			{
				throw new ArgumentNullException("sliderNegative", "sliderNegative null reference.");
			}
			if (sliderAutoCal == null)
			{
				throw new ArgumentNullException("sliderAutoCal", "sliderAutoCal null reference.");
			}
			if (valueDrawerPositive == null)
			{
				throw new ArgumentNullException("valueDrawerPositive", "valueDrawerPositive null reference.");
			}
			if (valueDrawerNegative == null)
			{
				throw new ArgumentNullException("valueDrawerNegative", "valueDrawerNegative null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (sliderPositive != null)
			{
				sliderPositive.onValueChanged.RemoveListener(OnSliderPositiveValueChanged);
			}
			if (sliderNegative != null)
			{
				sliderNegative.onValueChanged.RemoveListener(OnSliderNegativeValueChanged);
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				sliderPositive.onValueChanged.AddListener(OnSliderPositiveValueChanged);
				sliderNegative.onValueChanged.AddListener(OnSliderNegativeValueChanged);
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				sliderPositive.onValueChanged.AddListener(OnSliderPositiveValueChanged);
				sliderNegative.onValueChanged.AddListener(OnSliderNegativeValueChanged);
				SetValor(initialValue, silenced: true);
			}
		}

		public object GetValor()
		{
			return new Vector2(sliderPositive.value, sliderNegative.value);
		}

		public void SetValor(object valor, bool silenced)
		{
			if (silenced)
			{
				sliderPositive.onValueChanged.RemoveListener(OnSliderPositiveValueChanged);
				sliderNegative.onValueChanged.RemoveListener(OnSliderNegativeValueChanged);
			}
			try
			{
				Vector2 vector = (Vector2)valor;
				sliderPositive.value = vector.x;
				sliderNegative.value = vector.y;
			}
			finally
			{
				if (silenced)
				{
					sliderPositive.onValueChanged.AddListener(OnSliderPositiveValueChanged);
					sliderNegative.onValueChanged.AddListener(OnSliderNegativeValueChanged);
				}
			}
		}

		private void OnSliderPositiveValueChanged(float value)
		{
			m_onValueChanged?.Invoke(this);
		}

		private void OnSliderNegativeValueChanged(float value)
		{
			m_onValueChanged?.Invoke(this);
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
