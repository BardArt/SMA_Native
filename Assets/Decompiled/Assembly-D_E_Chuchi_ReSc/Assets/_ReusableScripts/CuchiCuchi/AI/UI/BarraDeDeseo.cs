using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public abstract class BarraDeDeseo : CharacterUI
	{
		public float altura = 50f;

		protected Deseos m_deseos;

		protected Image m_Image;

		private Vector2 m_currentSizeDelta;

		[SerializeField]
		[Tooltip("optional")]
		private RectTransform m_100Bar;

		[SerializeField]
		[Tooltip("optional")]
		private RectTransform m_zeroBar;

		[SerializeField]
		[Tooltip("optional")]
		private RectTransform m_maxBar;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_usaMaxBar;

		protected abstract void GetDeseoValor(out float currentValue, out float currentMaxValue);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Image = GetComponent<Image>();
			if (m_Image == null)
			{
				throw new ArgumentNullException("m_Image", "m_Image null reference.");
			}
			m_currentSizeDelta = m_Image.rectTransform.sizeDelta;
			m_usaMaxBar = m_100Bar != null && m_zeroBar != null && m_maxBar != null;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_Image)
			{
				m_Image.enabled = false;
			}
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			if (m_deseos == null)
			{
				altura = 0f;
				m_Image.enabled = false;
				return;
			}
			GetDeseoValor(out var currentValue, out var currentMaxValue);
			float t = MathfExtension.InverseLerpConMedio(-1f, 0f, 1f, currentValue);
			altura = MathfExtension.LerpConMedio(0f, 25f, 50f, t);
			m_currentSizeDelta.y = altura;
			if (m_Image.rectTransform.sizeDelta != m_currentSizeDelta)
			{
				m_Image.rectTransform.sizeDelta = m_currentSizeDelta;
			}
			if (altura <= 0f)
			{
				m_Image.enabled = false;
			}
			else
			{
				m_Image.enabled = true;
			}
			if (m_usaMaxBar)
			{
				Vector2 anchoredPosition = m_maxBar.anchoredPosition;
				float y = Mathf.Lerp(m_zeroBar.anchoredPosition.y, m_100Bar.anchoredPosition.y, currentMaxValue);
				m_maxBar.anchoredPosition = new Vector2(anchoredPosition.x, y);
			}
		}

		protected override void OnChanged()
		{
			base.OnChanged();
			m_deseos = base.current.GetComponentInChildren<Deseos>();
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			altura = 0f;
			if (m_Image.enabled)
			{
				m_Image.enabled = false;
			}
			m_currentSizeDelta.y = 0f;
			if (m_Image.rectTransform.sizeDelta != m_currentSizeDelta)
			{
				m_Image.rectTransform.sizeDelta = m_currentSizeDelta;
			}
			m_deseos = null;
		}
	}
}
