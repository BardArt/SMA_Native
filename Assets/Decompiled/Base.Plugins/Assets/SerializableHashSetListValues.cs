using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class SerializableHashSetListValues<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ISerializationCallbackReceiver, IReadOnlyList<T>, IReadOnlyCollection<T> where T : struct
	{
		[SerializeField]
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
				if (!m_set.Contains(value))
				{
					throw new NotSupportedException();
				}
				((IList<T>)m_list)[index] = value;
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

		public SerializableHashSetListValues()
		{
			Init();
		}

		public SerializableHashSetListValues(IEqualityComparer<T> comparer)
		{
			Init(0, comparer);
		}

		public SerializableHashSetListValues(IEnumerable<T> collection)
		{
			Init();
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		public SerializableHashSetListValues(int capacity)
		{
			Init(capacity);
		}

		private void Init(int capacity = 0, IEqualityComparer<T> comparer = null)
		{
			if (comparer == null)
			{
				m_set = new HashSet<T>();
			}
			else
			{
				m_set = new HashSet<T>(comparer);
			}
			if (m_list != null && m_list.Count > 0)
			{
				List<T> list = m_list;
				m_list = new List<T>(capacity);
				for (int i = 0; i < list.Count; i++)
				{
					Add(list[i]);
				}
			}
			else
			{
				m_list = new List<T>(capacity);
			}
		}

		public void Sort(Comparison<T> comparison)
		{
			m_list.Sort(comparison);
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

		public void OnBeforeSerialize()
		{
			m_list.Clear();
			foreach (T item in m_set)
			{
				m_list.Add(item);
			}
		}

		public void OnAfterDeserialize()
		{
			m_set.Clear();
			for (int i = 0; i < m_list.Count; i++)
			{
				m_set.Add(m_list[i]);
			}
		}
	}
}
