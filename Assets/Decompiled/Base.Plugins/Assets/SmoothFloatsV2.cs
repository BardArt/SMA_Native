using UnityEngine;

namespace Assets
{
	public class SmoothFloatsV2
	{
		private float m_timeToReach;

		private float m_currentVal;

		private int m_lastframe;

		public float suavizado => m_currentVal;

		public SmoothFloatsV2(float time, float initialValue = 0f)
		{
			m_timeToReach = Mathf.Clamp(time, 1E-05f, float.MaxValue);
			m_currentVal = initialValue;
		}

		public void Add(float item)
		{
			m_lastframe = Time.frameCount;
			m_currentVal = Mathf.Lerp(m_currentVal, item, Time.deltaTime / m_timeToReach);
		}

		public void Update()
		{
			if (m_lastframe != Time.frameCount)
			{
				m_currentVal = Mathf.Lerp(m_currentVal, 0f, Time.deltaTime / m_timeToReach);
			}
		}
	}
}
