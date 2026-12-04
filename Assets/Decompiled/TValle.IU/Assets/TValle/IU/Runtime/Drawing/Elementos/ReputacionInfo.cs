using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ReputacionInfo : UIElemento, IUIElementoConDescripcionSimple, IUIElemento, IUIElementoConMultiLabel, IUIElementoConValorSoloEscritura, IUIElementoConLabel
	{
		public SimpleTooltip tooltip;

		public TextMeshProUGUI label1;

		public TextMeshProUGUI separador;

		public RectTransform fillArea;

		public RectTransform fill;

		public Image fillBackground;

		public Image background;

		public Color traviesaColor;

		public Color eleganteColor;

		private TextMeshProUGUI[] m_labels;

		[SerializeField]
		[ReadOnlyUI]
		private float m_w;

		public string descripcion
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

		public OnValueChanged onValueChanged => null;

		public IReadOnlyList<TextMeshProUGUI> labels
		{
			get
			{
				if (m_labels == null)
				{
					m_labels = new TextMeshProUGUI[2] { label1, separador };
				}
				return m_labels;
			}
		}

		TextMeshProUGUI IUIElementoConLabel.label => label1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (separador == null)
			{
				throw new ArgumentNullException("separador", "separador null reference.");
			}
			if (label1 == null)
			{
				throw new ArgumentNullException("label1", "label1 null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
			if (fillArea == null)
			{
				throw new ArgumentNullException("fillArea", "fillArea null reference.");
			}
			if (fill == null)
			{
				throw new ArgumentNullException("fill", "fill null reference.");
			}
			if (background == null)
			{
				throw new ArgumentNullException("background", "background null reference.");
			}
			if (fillBackground == null)
			{
				throw new ArgumentNullException("fillBackground", "fillBackground null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			StartCoroutine(WaitAFrame());
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			if (base.isBinded)
			{
				throw new NotSupportedException();
			}
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				SetValor(initialValue, silenced: true);
			}
		}

		public void SetValor(object valor, bool silenced)
		{
			if (valor != null)
			{
				if (valor is IMultipleValorElemento<string, float, string, string>)
				{
					IMultipleValorElemento<string, float, string, string> multipleValorElemento = (IMultipleValorElemento<string, float, string, string>)valor;
					label1.text = multipleValorElemento.item1;
					SetSliderValue(multipleValorElemento.item2);
					((IUIElementoConDescripcionSimple)this).SetLocalizedText(multipleValorElemento.item3);
					separador.text = multipleValorElemento.item4;
				}
				else
				{
					SetSliderValue(Convert.ToSingle(valor));
				}
			}
		}

		private void SetSliderValue(float w)
		{
			w = Mathf.Clamp01(w);
			Color color = Color.Lerp(eleganteColor, traviesaColor, w);
			Color color2 = Color.Lerp(color, Color.white, 0.25f);
			fillBackground.color = color2;
			background.color = color;
			m_w = w;
			if (base.isStared)
			{
				StartCoroutine(WaitAFrame());
			}
		}

		private void SetSliderPos()
		{
			float width = fillArea.rect.width;
			float width2 = fill.rect.width;
			float num = (width - width2) * 0.5f;
			float x = Mathf.Lerp(0f - num, num, m_w);
			fill.anchoredPosition = new Vector2(x, 0f);
		}

		private IEnumerator WaitAFrame()
		{
			yield return null;
			yield return null;
			yield return null;
			SetSliderPos();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
