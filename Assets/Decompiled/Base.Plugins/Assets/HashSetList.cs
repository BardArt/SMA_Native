using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	public class HashSetList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[NonSerialized]
		private List<T> m_list;

		[NonSerialized]
		private HashSet<T> m_set;

		public int Count => m_list.Count;

		public bool IsReadOnly => ((ICollection<T>)m_list).IsReadOnly;

		T IList<T>.this[int index]
		{
			get
			{
				return ((IList<T>)m_list)[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public T this[int i]
		{
			get
			{
				try
				{
					return m_list[i];
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		public List<T> ObtenerReferenciaDeLista()
		{
			return m_list;
		}

		public HashSetList()
		{
			m_list = new List<T>();
			m_set = new HashSet<T>();
		}

		public HashSetList(IEnumerable<T> collection)
		{
			m_list = new List<T>(collection.Count());
			m_set = new HashSet<T>();
			foreach (T item in collection)
			{
				if (m_set.Add(item))
				{
					m_list.Add(item);
				}
			}
		}

		public HashSetList(int capacity)
		{
			m_list = new List<T>(capacity);
			m_set = new HashSet<T>();
		}

		public void Shuffle()
		{
			m_list.Shuffle();
		}

		public void Clear()
		{
			m_list.Clear();
			m_set.Clear();
		}

		public bool Add(T item)
		{
			bool num = m_set.Add(item);
			if (num)
			{
				m_list.Add(item);
			}
			return num;
		}

		public bool Contains(T item)
		{
			return m_set.Contains(item);
		}

		public void RemoveAt(int index)
		{
			try
			{
				T item = m_list[index];
				m_set.Remove(item);
				m_list.RemoveAt(index);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				throw ex;
			}
		}

		public bool Remove(T item)
		{
			bool num = m_set.Remove(item);
			if (num)
			{
				m_list.Remove(item);
			}
			return num;
		}

		public bool RemoveAndRepopulate(T item)
		{
			bool num = m_set.Remove(item);
			if (num)
			{
				m_list.Clear();
				m_list.AddRange(m_set);
			}
			return num;
		}

		public bool RemoveAndRepopulateMany(IList<T> items)
		{
			bool flag = false;
			for (int i = 0; i < items.Count; i++)
			{
				flag = m_set.Remove(items[i]) || flag;
			}
			if (flag)
			{
				m_list.Clear();
				m_list.AddRange(m_set);
			}
			return flag;
		}

		public bool RemoveAndRebuild(T item)
		{
			bool num = m_set.Remove(item);
			if (num)
			{
				m_list = new List<T>(m_set);
			}
			return num;
		}

		public bool Remove(IList<T> items)
		{
			bool result = true;
			for (int i = 0; i < items.Count; i++)
			{
				if (!Remove(items[i]))
				{
					result = false;
				}
			}
			return result;
		}

		public bool RemoveAndRepopulate(IList<T> items)
		{
			bool? flag = null;
			for (int i = 0; i < items.Count; i++)
			{
				if (!m_set.Remove(items[i]))
				{
					flag = false;
				}
				else if (!flag.HasValue)
				{
					flag = true;
				}
			}
			if (flag.HasValue)
			{
				m_list.Clear();
				m_list.AddRange(m_set);
			}
			return flag.Value;
		}

		public bool RemoveAndRebuild(IList<T> items)
		{
			bool? flag = null;
			for (int i = 0; i < items.Count; i++)
			{
				if (!m_set.Remove(items[i]))
				{
					flag = false;
				}
				else if (!flag.HasValue)
				{
					flag = true;
				}
			}
			if (flag.HasValue)
			{
				m_list = new List<T>(m_set);
			}
			return flag.Value;
		}

		public int IndexOf(T item)
		{
			return ((IList<T>)m_list).IndexOf(item);
		}

		public void Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		void ICollection<T>.Add(T item)
		{
			Add(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			((ICollection<T>)m_list).CopyTo(array, arrayIndex);
		}

		public IEnumerator<T> GetEnumerator()
		{
			return ((IEnumerable<T>)m_list).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)m_list).GetEnumerator();
		}
	}
}
