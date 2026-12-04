using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class STController : MonoBehaviour
{
	public enum TextAlign
	{
		Left,
		Right
	}

	private Image panel;

	private TextMeshProUGUI toolTipTextLeft;

	private TextMeshProUGUI toolTipTextRight;

	private RectTransform rect;

	private int showInFrames = -1;

	private bool showNow;

	private RectTransform m_scalerRec;

	private float m_width;

	private float m_widthMod = 1f;

	private void Awake()
	{
		TextMeshProUGUI[] componentsInChildren = GetComponentsInChildren<TextMeshProUGUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].name == "_left")
			{
				toolTipTextLeft = componentsInChildren[i];
			}
			if (componentsInChildren[i].name == "_right")
			{
				toolTipTextRight = componentsInChildren[i];
			}
		}
		panel = GetComponent<Image>();
		rect = GetComponent<RectTransform>();
		HideTooltip();
		m_scalerRec = GetComponentInParent<CanvasScaler>()?.GetComponent<RectTransform>();
		if (m_scalerRec == null)
		{
			throw new ArgumentNullException("m_scalerRec", "m_scalerRec null reference.");
		}
		m_width = rect.sizeDelta.x;
	}

	private void Update()
	{
		ResizeToMatchText();
		UpdateShow();
	}

	private void ResizeToMatchText()
	{
		float num = toolTipTextLeft.textBounds.size.y;
		float y = toolTipTextRight.textBounds.size.y;
		if (y > num)
		{
			num = y;
		}
		float num2 = toolTipTextLeft.margin.y * 2f;
		if (rect != null)
		{
			rect.sizeDelta = new Vector2(m_width * m_widthMod, num + num2);
		}
	}

	private void UpdateShow()
	{
		if (showInFrames == -1)
		{
			return;
		}
		if (showInFrames == 0)
		{
			showNow = true;
		}
		if (showNow)
		{
			Vector2 vector = ((Mouse.current != null) ? Mouse.current.position.ReadValue() : Vector2.zero);
			Vector2 vector2 = new Vector2(vector.x / (float)Screen.width, vector.y / (float)Screen.height);
			Vector2 zero = Vector2.zero;
			if (vector2.y > 0.666f)
			{
				zero.y = 1f;
				vector.x += 20f;
			}
			if (vector2.x > 0.666f)
			{
				zero.x = 1f;
				vector.x -= 20f;
			}
			vector2 = new Vector2(vector.x / (float)Screen.width, vector.y / (float)Screen.height);
			rect.pivot = zero;
			rect.anchoredPosition = new Vector2(vector2.x * m_scalerRec.sizeDelta.x, vector2.y * m_scalerRec.sizeDelta.y);
		}
		showInFrames--;
	}

	public void SetRawText(string text, TextAlign align = TextAlign.Left)
	{
		if (align == TextAlign.Left)
		{
			toolTipTextLeft.text = text;
		}
		if (align == TextAlign.Right)
		{
			toolTipTextRight.text = text;
		}
		ResizeToMatchText();
	}

	public void SetCustomStyledText(string text, SimpleTooltipStyle style, TextAlign align = TextAlign.Left, float widthMod = 1f)
	{
		m_widthMod = widthMod;
		panel.sprite = style.slicedSprite;
		panel.color = style.color;
		toolTipTextLeft.font = style.fontAsset;
		toolTipTextLeft.color = style.defaultColor;
		toolTipTextRight.font = style.fontAsset;
		toolTipTextRight.color = style.defaultColor;
		SimpleTooltipStyle.Style[] fontStyles = style.fontStyles;
		for (int i = 0; i < fontStyles.Length; i++)
		{
			string text2 = "</b></i></u></s>";
			text2 = text2 + "<color=#" + ColorToHex(fontStyles[i].color) + ">";
			if (fontStyles[i].bold)
			{
				text2 += "<b>";
			}
			if (fontStyles[i].italic)
			{
				text2 += "<i>";
			}
			if (fontStyles[i].underline)
			{
				text2 += "<u>";
			}
			if (fontStyles[i].strikethrough)
			{
				text2 += "<s>";
			}
			text = text.Replace(fontStyles[i].tag, text2);
		}
		if (align == TextAlign.Left)
		{
			toolTipTextLeft.text = text;
		}
		if (align == TextAlign.Right)
		{
			toolTipTextRight.text = text;
		}
		ResizeToMatchText();
	}

	public string ColorToHex(Color color)
	{
		int num = (int)(color.r * 255f);
		int num2 = (int)(color.g * 255f);
		int num3 = (int)(color.b * 255f);
		return num.ToString("X2") + num2.ToString("X2") + num3.ToString("X2");
	}

	public void ShowTooltip()
	{
		if (showInFrames == -1)
		{
			showInFrames = 2;
		}
	}

	public void HideTooltip()
	{
		showInFrames = -1;
		showNow = false;
		rect.anchoredPosition = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
		m_widthMod = 1f;
	}
}
