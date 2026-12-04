using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class BufferedCoolDown : IClearable
	{
		public float bufferTime = 1f;

		public float bufferResetTime = 0.25f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_tiempoDeComienzo = -1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_tiempoDeTermiando = -1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_tiempoDeLastCheck;

		public void Reset()
		{
			m_tiempoDeComienzo = -1f;
			m_tiempoDeTermiando = -1f;
			m_tiempoDeLastCheck = 0f;
		}

		public bool IsBuffered(bool signalExiste, out float bufferWeigth)
		{
			bufferWeigth = 1f;
			float num = Time.time - m_tiempoDeLastCheck;
			float num2 = Mathf.Clamp(bufferResetTime, Time.deltaTime * 2f, float.MaxValue);
			if (num > num2)
			{
				m_tiempoDeComienzo = -1f;
			}
			m_tiempoDeLastCheck = Time.time;
			bool result;
			if (signalExiste)
			{
				if (m_tiempoDeComienzo < 0f)
				{
					m_tiempoDeComienzo = Time.time;
				}
				float num3 = Time.time - m_tiempoDeComienzo;
				result = num3 < bufferTime;
				bufferWeigth = Mathf.InverseLerp(bufferTime, 0f, num3);
				m_tiempoDeTermiando = -1f;
			}
			else
			{
				if (m_tiempoDeTermiando < 0f)
				{
					m_tiempoDeTermiando = Time.time;
				}
				if (Time.time - m_tiempoDeTermiando >= bufferResetTime)
				{
					m_tiempoDeComienzo = -1f;
				}
				result = true;
			}
			return result;
		}

		public void Clear()
		{
			bufferTime = 1f;
			bufferResetTime = 0.25f;
			Reset();
		}
	}
}
