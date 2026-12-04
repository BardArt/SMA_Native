using System;

namespace Assets
{
	public abstract class SmoothItems<Titem>
	{
		public static readonly bool esValueTypes;

		protected Titem[] m_dirs;

		protected int m_siguienteIndex;

		private int m_Contenidos;

		protected bool m_fulled;

		public int capacity => m_dirs.Length;

		public int contenidos => m_Contenidos;

		public bool contieneAlgo => length > 0;

		public bool fulled => m_fulled;

		public int length
		{
			get
			{
				if (!m_fulled)
				{
					return m_Contenidos;
				}
				return m_dirs.Length;
			}
		}

		public abstract Titem suma { get; }

		public abstract Titem suavizado { get; }

		static SmoothItems()
		{
			esValueTypes = typeof(Titem).IsValueType;
		}

		public SmoothItems(int capacity)
		{
			if (capacity <= 0)
			{
				throw new InvalidOperationException();
			}
			m_dirs = new Titem[capacity];
		}

		public SmoothItems()
		{
		}

		public void ChangeCapacity(int capacity)
		{
			Clear();
			Array.Resize(ref m_dirs, capacity);
		}

		[Obsolete("no funciona muy bien")]
		public void CopiarDe(SmoothItems<Titem> other)
		{
		}

		protected static int GoNext(ref int siguienteIndex, int capacity)
		{
			bool flag = false;
			return GoNext(ref siguienteIndex, capacity, ref flag);
		}

		protected static int GoNext(ref int siguienteIndex, int capacity, ref bool fulled)
		{
			int result = siguienteIndex;
			siguienteIndex++;
			if (siguienteIndex >= capacity)
			{
				siguienteIndex = 0;
				fulled = true;
			}
			return result;
		}

		protected static int GoPrevius(ref int siguienteIndex, int contenidos, int length)
		{
			if (length <= 0)
			{
				throw new InvalidOperationException();
			}
			siguienteIndex--;
			if (siguienteIndex < 0)
			{
				siguienteIndex = contenidos - 1;
				if (siguienteIndex < 0)
				{
					throw new InvalidOperationException();
				}
			}
			return siguienteIndex;
		}

		protected int GoPrevius()
		{
			return GoPrevius(ref m_siguienteIndex, m_Contenidos, length);
		}

		protected int GoNext()
		{
			return GoNext(ref m_siguienteIndex, m_dirs.Length, ref m_fulled);
		}

		public void Add(Titem item)
		{
			try
			{
				if (!m_fulled)
				{
					m_Contenidos++;
					if (m_Contenidos > m_dirs.Length)
					{
						throw new InvalidOperationException();
					}
				}
				int num = GoNext();
				m_dirs[num] = item;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Clear()
		{
			m_Contenidos = 0;
			m_siguienteIndex = 0;
			m_fulled = false;
			if (!esValueTypes && m_dirs != null)
			{
				Array.Clear(m_dirs, 0, m_dirs.Length);
			}
		}

		public abstract Titem Suavizado(int maxCantidad);
	}
}
