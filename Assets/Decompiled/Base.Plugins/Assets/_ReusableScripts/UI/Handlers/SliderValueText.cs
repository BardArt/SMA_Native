using System;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Handlers
{
	public class SliderValueText : MonoBehaviour
	{
		private TextMeshProUGUI m_Text;

		[Range(0f, 10f)]
		public int decimales;

		private int? m_Lastdecimales;

		private string m_format;

		private void Awake()
		{
			m_Text = GetComponent<TextMeshProUGUI>();
			if ((UnityEngine.Object)(object)m_Text == null)
			{
				throw new ArgumentNullException("m_Text", "m_Text null reference.");
			}
		}

		private void Start()
		{
			UpdateSize(m_Text.text.Length);
		}

		public void OnSliderValueChange(float value)
		{
			if (!m_Lastdecimales.HasValue || m_Lastdecimales.Value != decimales)
			{
				m_Lastdecimales = decimales;
				m_format = "N" + decimales;
			}
			m_Text.text = value.ToString(m_format);
			UpdateSize(m_Text.text.Length);
		}

		private void UpdateSize(int largo)
		{
			switch (largo)
			{
			case 1:
				m_Text.fontSize = 16f;
				break;
			case 2:
				m_Text.fontSize = 14f;
				break;
			case 3:
				m_Text.fontSize = 10f;
				break;
			default:
				m_Text.fontSize = 9f;
				break;
			}
		}
	}
}
