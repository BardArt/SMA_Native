using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.AnimCollection
{
	public abstract class AnimacionEvaluableItemBase
	{
		public string name;

		[ReadOnlyUI]
		[SerializeField]
		private float m_calculedValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_minCalculedValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxCalculedValue;

		[SerializeField]
		private bool m_canLerp;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_probabilidad = 100f;

		[Obsolete("", true)]
		public abstract int ID { get; }

		public float calculedValue
		{
			get
			{
				return m_calculedValue;
			}
			set
			{
				m_calculedValue = value;
			}
		}

		public float minCalculedValue
		{
			get
			{
				return m_minCalculedValue;
			}
			set
			{
				m_minCalculedValue = value;
			}
		}

		public float maxCalculedValue
		{
			get
			{
				return m_maxCalculedValue;
			}
			set
			{
				m_maxCalculedValue = value;
			}
		}

		public float probabilidad => m_probabilidad;

		public bool canLerp => m_canLerp;

		public float GetValue()
		{
			if (!m_canLerp)
			{
				return m_calculedValue;
			}
			return UnityEngine.Random.Range(m_minCalculedValue, m_maxCalculedValue);
		}
	}
}
