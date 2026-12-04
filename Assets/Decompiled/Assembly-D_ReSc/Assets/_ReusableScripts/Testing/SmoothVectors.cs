using System;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	[Serializable]
	public class SmoothVectors
	{
		[SerializeField]
		[ReadOnlyUI]
		private Vector3[] m_dirs;

		private int m_lastIndex;

		private bool m_fulled;

		public Vector3 smoothed
		{
			get
			{
				Vector3 zero = Vector3.zero;
				for (int i = 0; i < m_dirs.Length; i++)
				{
					zero += m_dirs[i];
				}
				return zero;
			}
		}

		public Vector3 promedio
		{
			get
			{
				if (!m_fulled && m_lastIndex == 0)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				Vector3 vector = smoothed;
				if (m_fulled)
				{
					return vector / m_dirs.Length;
				}
				return vector / m_lastIndex;
			}
		}

		public SmoothVectors(int capacity)
		{
			if (capacity < 0)
			{
				throw new InvalidOperationException();
			}
			m_dirs = new Vector3[capacity];
		}

		private int Next()
		{
			if (m_lastIndex >= m_dirs.Length)
			{
				m_lastIndex = 0;
				m_fulled = true;
			}
			int lastIndex = m_lastIndex;
			m_lastIndex++;
			return lastIndex;
		}

		public void Add(Vector3 vec)
		{
			int num = Next();
			m_dirs[num] = vec;
		}
	}
}
