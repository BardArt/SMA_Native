using System;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	public class TextCountDown : MonoBehaviour
	{
		public float start = 15f;

		public float current = -1f;

		private TextMeshProUGUI m_text;

		public event Action<TextCountDown> onZero;

		public event Action _onZero;

		private void Awake()
		{
			m_text = GetComponent<TextMeshProUGUI>();
			if (m_text == null)
			{
				throw new ArgumentNullException("m_text", "m_text null reference.");
			}
		}

		private void OnEnable()
		{
			current = start;
			m_text.text = Mathf.CeilToInt(current).ToString();
		}

		private void OnDisable()
		{
			current = -1f;
			m_text.text = "0";
		}

		private void Update()
		{
			if (!(current <= 0f))
			{
				current -= Time.deltaTime;
				m_text.text = Mathf.CeilToInt(current).ToString();
				if (current <= 0f)
				{
					m_text.text = "0";
					current = 0f;
					this.onZero?.Invoke(this);
					this._onZero?.Invoke();
				}
			}
		}
	}
}
