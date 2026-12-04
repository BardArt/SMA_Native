namespace Assets._ReusableScripts.Historiales
{
	public class EstadoDeHistorial<T> where T : class
	{
		private HashSetList<T> m_items = new HashSetList<T>();

		public bool estaLimpio => m_items.Count == 0;

		public void Add(T item)
		{
			m_items.Add(item);
		}

		public bool Contiene(T item)
		{
			return m_items.Contains(item);
		}

		public void Clear()
		{
			m_items.Clear();
		}

		public void CopiarOther(EstadoDeHistorial<T> other)
		{
			Clear();
			for (int i = 0; i < other.m_items.Count; i++)
			{
				if (other.m_items[i] != null)
				{
					m_items.Add(other.m_items[i]);
				}
			}
		}
	}
}
