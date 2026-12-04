using System;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	[Serializable]
	public class SonidoBlendingExtraData : IClearable
	{
		private bool m_wasSet;

		private float m_blendWeight;

		public bool wasSet => m_wasSet;

		public float? blendWeight
		{
			get
			{
				if (m_wasSet)
				{
					return m_blendWeight;
				}
				return null;
			}
		}

		public void SetValue(float value)
		{
			m_wasSet = true;
			m_blendWeight = Mathf.Clamp01(value);
		}

		void IClearable.Clear()
		{
			m_wasSet = false;
			m_blendWeight = 0f;
			OnClear();
		}

		protected virtual void OnClear()
		{
		}

		public void CopiarDe(SonidoBlendingExtraData other)
		{
			((IClearable)this).Clear();
			m_wasSet = other.m_wasSet;
			m_blendWeight = other.m_blendWeight;
			OnCopiarDe(other);
		}

		protected virtual void OnCopiarDe(SonidoBlendingExtraData other)
		{
		}
	}
}
