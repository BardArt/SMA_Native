using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class GamePlayObjectiveUIElemento : UIElemento, IUIElementoConValor, IUIElementoConValorMutable, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConValorSoloLectura, IPointerClickHandler, IEventSystemHandler, IUIElementoClickable
	{
		[SerializeField]
		private GamePlayObjectiveModel m_value;

		[SerializeField]
		private LayoutElement m_self;

		[SerializeField]
		private Toggle m_toggle;

		[SerializeField]
		private TextMeshProUGUI m_label1;

		[SerializeField]
		private TextMeshProUGUI m_label2;

		[SerializeField]
		private SimpleTooltip m_tooltip;

		[SerializeField]
		private RectTransform m_elementsPanel;

		[SerializeField]
		private RectTransform m_descripcionPanelPrefab;

		[SerializeField]
		private List<RectTransform> m_descripcionesInstanciadas = new List<RectTransform>();

		[SerializeField]
		private OnElementoClicked m_onElementoClicked = new OnElementoClicked();

		[SerializeField]
		private OnValueChanged m_onValueChanged = new OnValueChanged();

		private CanvasGroup m_canvasGroup;

		public Toggle toggle => m_toggle;

		public TextMeshProUGUI label1 => m_label1;

		public TextMeshProUGUI label2 => m_label2;

		public SimpleTooltip tooltip => m_tooltip;

		public OnElementoClicked onElementoClicked => m_onElementoClicked;

		public OnValueChanged onValueChanged => m_onValueChanged;

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
		}

		public virtual void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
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
			GamePlayObjectiveModel gamePlayObjectiveModel = valor as GamePlayObjectiveModel;
			if (gamePlayObjectiveModel == null)
			{
				gamePlayObjectiveModel = GamePlayObjectiveModel.empty;
			}
			foreach (RectTransform descripcionesInstanciada in m_descripcionesInstanciadas)
			{
				if (!(descripcionesInstanciada == null))
				{
					UnityEngine.Object.Destroy(descripcionesInstanciada);
				}
			}
			m_descripcionesInstanciadas.Clear();
			foreach (var subObjetive in gamePlayObjectiveModel.subObjetives)
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate(m_descripcionPanelPrefab, m_elementsPanel);
				rectTransform.GetComponentInChildren<TextMeshProUGUI>().text = subObjetive.Item1;
				rectTransform.GetComponentInChildren<Toggle>().isOn = subObjetive.Item2;
				m_descripcionesInstanciadas.Add(rectTransform);
			}
			m_label1.text = gamePlayObjectiveModel.description;
			m_label2.text = gamePlayObjectiveModel.progress;
			m_tooltip.infoLeft = gamePlayObjectiveModel.tooltip;
			if (string.IsNullOrWhiteSpace(gamePlayObjectiveModel?.tooltip))
			{
				if (m_canvasGroup == null)
				{
					m_canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
				}
				m_canvasGroup.interactable = true;
				m_canvasGroup.ignoreParentGroups = false;
				m_canvasGroup.blocksRaycasts = false;
			}
			else if (m_canvasGroup != null)
			{
				UnityEngine.Object.Destroy(m_canvasGroup);
				m_canvasGroup = null;
			}
			LayoutElement self = m_self;
			float minHeight = (m_self.preferredHeight = 20 + gamePlayObjectiveModel.subObjetives.Count * 15);
			self.minHeight = minHeight;
			toggle.isOn = gamePlayObjectiveModel.completed;
			if (gamePlayObjectiveModel != m_value)
			{
				m_value = gamePlayObjectiveModel;
				m_onValueChanged?.Invoke(this);
			}
		}

		public object GetValor()
		{
			if (!base.isBinded)
			{
				throw new InvalidOperationException();
			}
			return m_value;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (base.isActiveAndEnabled)
			{
				m_onElementoClicked?.Invoke(this);
				m_value?.OnClicked(this, base.modelItemIndex);
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
