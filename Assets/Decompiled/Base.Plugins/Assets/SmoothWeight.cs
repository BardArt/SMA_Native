using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class SmoothWeight
	{
		[SerializeField]
		private float m_valor = 1f;

		public float valor => m_valor;

		public void SetSmooth(float weight, float velocity, bool smoothEnds = true, float distanceToSmooth = 0.25f)
		{
			float num = 1f;
			if (smoothEnds)
			{
				num = Mathf.Clamp01(Mathf.Abs(m_valor - weight) / distanceToSmooth);
			}
			m_valor = Mathf.MoveTowards(m_valor, weight, Time.deltaTime * velocity * num);
		}

		public void ResetSmooth(float velocity)
		{
			if (m_valor != 1f)
			{
				m_valor = Mathf.MoveTowards(m_valor, 1f, Time.deltaTime * velocity);
			}
		}

		public void ZeroSmooth(float velocity)
		{
			if (m_valor != 0f)
			{
				m_valor = Mathf.MoveTowards(m_valor, 0f, Time.deltaTime * velocity);
			}
		}
	}
}
