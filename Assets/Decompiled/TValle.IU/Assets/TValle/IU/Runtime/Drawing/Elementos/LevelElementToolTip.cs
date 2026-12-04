using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class LevelElementToolTip : UIElemento, IUIElementoConDescripcionSimple, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConLabel, IUIElementoRefreshable
	{
		public TextMeshProUGUI label;

		public SimpleTooltip tooltip;

		[SerializeField]
		private RectTransform iconPrefab;

		[SerializeField]
		private RectTransform iconsPanel;

		[SerializeField]
		[ReadOnlyUI]
		private int m_maxLevel = 1;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentLevel;

		[SerializeField]
		[ReadOnlyUI]
		private string[] m_descriptionPerLevel = Array.Empty<string>();

		[SerializeField]
		[ReadOnlyUI]
		private Color[] m_colorPerLevel = Array.Empty<Color>();

		[SerializeField]
		[ReadOnlyUI]
		private List<RectTransform> m_instantiatedLevelsIcons;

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

		void IUIElementoRefreshable.Refresh()
		{
			RefresItems();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (iconPrefab == null)
			{
				throw new ArgumentNullException("iconPrefab", "iconPrefab null reference.");
			}
			if (iconsPanel == null)
			{
				throw new ArgumentNullException("iconsPanel", "iconsPanel null reference.");
			}
			if (iconPrefab.gameObject.activeSelf)
			{
				iconPrefab.gameObject.SetActive(value: false);
			}
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			RefresItems();
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				SetValor(initialValue, silenced: true);
			}
			RefresItems();
		}

		public void RefresItems()
		{
			foreach (RectTransform instantiatedLevelsIcon in m_instantiatedLevelsIcons)
			{
				UnityEngine.Object.Destroy(instantiatedLevelsIcon.gameObject);
			}
			m_instantiatedLevelsIcons.Clear();
			float num = m_currentLevel;
			string infoLeft = "Current Exp".GetLocalizedText() + ": " + m_currentLevel.ToString("0.00") + "/" + m_maxLevel;
			for (int i = 0; i < m_maxLevel; i++)
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate(iconPrefab, iconsPanel, worldPositionStays: false);
				rectTransform.anchoredPosition = new Vector2(30 * i, 0f);
				m_instantiatedLevelsIcons.Add(rectTransform);
				float t;
				if (num >= 1f)
				{
					t = 1f;
					num -= 1f;
				}
				else
				{
					t = num;
					num = 0f;
				}
				((RectTransform)rectTransform.GetChild(0)).sizeDelta = new Vector2(Mathf.Lerp(0f, 30f, t), 30f);
				SimpleTooltip componentInChildren = rectTransform.GetComponentInChildren<SimpleTooltip>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("instanceToolTip", "instanceToolTip null reference.");
				}
				componentInChildren.infoLeft = infoLeft;
				string text = (m_descriptionPerLevel.ContieneIndex(i) ? m_descriptionPerLevel[i] : null);
				if (text == null && m_descriptionPerLevel.Length == 1)
				{
					text = m_descriptionPerLevel[0];
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					componentInChildren.infoLeft = componentInChildren.infoLeft + "\n" + text;
				}
				Color color = (m_colorPerLevel.ContieneIndex(i) ? m_colorPerLevel[i] : Color.clear);
				if (color == Color.clear && m_colorPerLevel.Length == 1)
				{
					color = m_colorPerLevel[0];
				}
				if (color != Color.clear)
				{
					Image image = rectTransform.transform.GetChild(0)?.GetComponent<Image>();
					if (image != null)
					{
						image.color = color;
					}
				}
				rectTransform.gameObject.SetActive(value: true);
			}
		}

		public void SetValor(object valor, bool silenced)
		{
			if (valor == null)
			{
				return;
			}
			if (valor is IMultipleValorElemento<int, float, string[], Color[]>)
			{
				IMultipleValorElemento<int, float, string[], Color[]> multipleValorElemento = (IMultipleValorElemento<int, float, string[], Color[]>)valor;
				SetText(multipleValorElemento);
				m_descriptionPerLevel = multipleValorElemento.item3;
				m_colorPerLevel = multipleValorElemento.item4;
			}
			if (valor is IMultipleValorElemento<int, float, string[]>)
			{
				IMultipleValorElemento<int, float, string[]> multipleValorElemento2 = (IMultipleValorElemento<int, float, string[]>)valor;
				SetText(multipleValorElemento2);
				m_descriptionPerLevel = multipleValorElemento2.item3;
				return;
			}
			if (valor is IMultipleValorElemento<int, float>)
			{
				SetText((IMultipleValorElemento<int, float>)valor);
				m_descriptionPerLevel = Array.Empty<string>();
				return;
			}
			throw new NotSupportedException();
		}

		private void SetText(IMultipleValorElemento<int, float> valorCasteado)
		{
			m_maxLevel = valorCasteado.item1;
			m_currentLevel = valorCasteado.item2;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
