using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	[RequireComponent(typeof(Image))]
	public class BarraDeEmocion : CharacterUI
	{
		public enum TipoDeInfo
		{
			valorTotal,
			valorNoLimitado,
			limiteMinimo,
			valorTotalInvertido
		}

		public float altura = 100f;

		public ReaccionHumana reaccion;

		public TipoDeInfo tipo;

		protected Emocion m_emo;

		protected Image m_Image;

		private Vector2 m_currentSizeDelta;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Image = GetComponent<Image>();
			if (m_Image == null)
			{
				throw new ArgumentNullException("m_Image", "m_Image null reference.");
			}
			m_currentSizeDelta = m_Image.rectTransform.sizeDelta;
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
			if (m_emo == null)
			{
				altura = 0f;
				m_Image.enabled = false;
				return;
			}
			switch (tipo)
			{
			case TipoDeInfo.valorTotal:
				altura = Mathf.Clamp(m_emo.value.total, 0f, 100f);
				break;
			case TipoDeInfo.valorNoLimitado:
				altura = Mathf.Clamp(m_emo.valorNoLimitado, 0f, 100f);
				break;
			case TipoDeInfo.limiteMinimo:
				altura = Mathf.Clamp(m_emo.limiteMinimo1 + m_emo.limiteMinimo2, 0f, 100f);
				break;
			case TipoDeInfo.valorTotalInvertido:
				altura = 100f - Mathf.Clamp(m_emo.value.total, 0f, 100f);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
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
		}

		protected override void OnChanged()
		{
			base.OnChanged();
			m_emo = base.current.GetComponentInChildren<EmocionesHumanasBase>()?.ObtenerEmocion(reaccion);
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
			m_emo = null;
		}
	}
}
