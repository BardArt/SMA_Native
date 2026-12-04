using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public abstract class SerializableEnumHashSetList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ISerializationCallbackReceiver, IReadOnlyList<T>, IReadOnlyCollection<T> where T : struct
	{
		[SerializeField]
		private List<T> m_list;

		[NonSerialized]
		private HashSet<int> m_set;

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

		protected abstract int ToInt(T e);

		protected abstract T ToEnum(int value);

		public SerializableEnumHashSetList()
		{
			m_set = new HashSet<int>();
			if (m_list != null && m_list.Count > 0)
			{
				List<T> list = m_list;
				m_list = new List<T>();
				for (int i = 0; i < list.Count; i++)
				{
					Add(list[i]);
				}
			}
			else
			{
				m_list = new List<T>();
			}
		}

		public SerializableEnumHashSetList(IEnumerable<T> collection)
		{
			m_set = new HashSet<int>();
			if (m_list != null && m_list.Count > 0)
			{
				List<T> list = m_list;
				m_list = new List<T>();
				for (int i = 0; i < list.Count; i++)
				{
					Add(list[i]);
				}
			}
			else
			{
				m_list = new List<T>();
			}
			foreach (T item in collection)
			{
				if (m_set.Add(ToInt(item)))
				{
					m_list.Add(item);
				}
			}
		}

		public SerializableEnumHashSetList(int capacity)
		{
			m_set = new HashSet<int>();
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

		public void Clear()
		{
			m_list.Clear();
			m_set.Clear();
		}

		public bool Add(T item)
		{
			bool num = m_set.Add(ToInt(item));
			if (num)
			{
				m_list.Add(item);
			}
			return num;
		}

		public bool Contains(T item)
		{
			return m_set.Contains(ToInt(item));
		}

		public void RemoveAt(int index)
		{
			try
			{
				T e = m_list[index];
				m_set.Remove(ToInt(e));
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
			bool num = m_set.Remove(ToInt(item));
			if (num)
			{
				m_list.Remove(item);
			}
			return num;
		}

		public bool RemoveAndRepopulate(T item)
		{
			bool num = m_set.Remove(ToInt(item));
			if (num)
			{
				m_list.Clear();
				m_list.AddRange(m_set.Cast<T>());
			}
			return num;
		}

		public bool RemoveAndRepopulateMany(IList<T> items)
		{
			bool flag = false;
			for (int i = 0; i < items.Count; i++)
			{
				flag = m_set.Remove(ToInt(items[i])) || flag;
			}
			if (flag)
			{
				m_list.Clear();
				m_list.AddRange(m_set.Cast<T>());
			}
			return flag;
		}

		public bool RemoveAndRebuild(T item)
		{
			bool num = m_set.Remove(ToInt(item));
			if (num)
			{
				m_list = new List<T>(m_set.Cast<T>());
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
				if (!m_set.Remove(ToInt(items[i])))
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
				m_list.AddRange(m_set.Cast<T>());
			}
			return flag.Value;
		}

		public bool RemoveAndRebuild(IList<T> items)
		{
			bool? flag = null;
			for (int i = 0; i < items.Count; i++)
			{
				if (!m_set.Remove(ToInt(items[i])))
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
				m_list = new List<T>(m_set.Cast<T>());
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
			foreach (int item in m_set)
			{
				m_list.Add(ToEnum(item));
			}
		}

		public void OnAfterDeserialize()
		{
			m_set.Clear();
			for (int i = 0; i < m_list.Count; i++)
			{
				int item = ToInt(m_list[i]);
				if (!m_set.Add(item))
				{
					Debug.LogError("Set contiene valores repetidos: " + m_list[i]);
				}
			}
		}
	}
}
