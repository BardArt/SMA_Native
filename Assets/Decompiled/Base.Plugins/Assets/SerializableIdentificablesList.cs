using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public abstract class SerializableIdentificablesList<ID, T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ISerializationCallbackReceiver, IReadOnlyList<T>, IReadOnlyCollection<T> where T : class
	{
		[SerializeReference]
		private List<T> m_list;

		[NonSerialized]
		private Dictionary<ID, T> m_dicc;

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
				if (!m_dicc.ContainsKey(GetKeyDeItem(value)))
				{
					throw new NotSupportedException();
				}
				((IList<T>)m_list)[index] = value;
			}
		}

		public T this[ID key] => m_dicc[key];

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

		public SerializableIdentificablesList()
		{
			Init();
		}

		public SerializableIdentificablesList(IEqualityComparer<ID> comparer)
		{
			Init(0, comparer);
		}

		public SerializableIdentificablesList(IEnumerable<T> collection)
		{
			Init();
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		public SerializableIdentificablesList(int capacity)
		{
			Init(capacity);
		}

		private void Init(int capacity = 0, IEqualityComparer<ID> comparer = null)
		{
			if (comparer == null)
			{
				m_dicc = new Dictionary<ID, T>();
			}
			else
			{
				m_dicc = new Dictionary<ID, T>(comparer);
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

		public void Clear()
		{
			m_list.Clear();
			m_dicc.Clear();
		}

		public bool Add(T item)
		{
			bool num = m_dicc.TryAdd(GetKeyDeItem(item), item);
			if (num)
			{
				m_list.Add(item);
			}
			return num;
		}

		public bool Contains(T item)
		{
			return m_dicc.ContainsKey(GetKeyDeItem(item));
		}

		public bool Contains(ID key)
		{
			return m_dicc.ContainsKey(key);
		}

		public void Sort(Comparison<T> comparison)
		{
			m_list.Sort(comparison);
		}

		public void RemoveAt(int index)
		{
			try
			{
				T item = m_list[index];
				m_dicc.Remove(GetKeyDeItem(item));
				m_list.RemoveAt(index);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				throw ex;
			}
		}

		protected abstract ID GetKeyDeItem(T item);

		public bool Remove(T item)
		{
			bool num = m_dicc.Remove(GetKeyDeItem(item));
			if (num)
			{
				m_list.Remove(item);
			}
			return num;
		}

		public bool RemoveAndRepopulate(T item)
		{
			bool num = m_dicc.Remove(GetKeyDeItem(item));
			if (num)
			{
				m_list.Clear();
				m_list.AddRange(m_dicc.Values);
			}
			return num;
		}

		public bool RemoveAndRepopulateMany(IList<T> items)
		{
			bool flag = false;
			for (int i = 0; i < items.Count; i++)
			{
				flag = m_dicc.Remove(GetKeyDeItem(items[i])) || flag;
			}
			if (flag)
			{
				m_list.Clear();
				m_list.AddRange(m_dicc.Values);
			}
			return flag;
		}

		public bool RemoveAndRebuild(T item)
		{
			bool num = m_dicc.Remove(GetKeyDeItem(item));
			if (num)
			{
				m_list = new List<T>(m_dicc.Values);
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
				if (!m_dicc.Remove(GetKeyDeItem(items[i])))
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
				m_list.AddRange(m_dicc.Values);
			}
			return flag.Value;
		}

		public bool RemoveAndRebuild(IList<T> items)
		{
			bool? flag = null;
			for (int i = 0; i < items.Count; i++)
			{
				if (!m_dicc.Remove(GetKeyDeItem(items[i])))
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
				m_list = new List<T>(m_dicc.Values);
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
			m_list.AddRange(m_dicc.Values);
		}

		public void OnAfterDeserialize()
		{
			m_dicc.Clear();
			for (int i = 0; i < m_list.Count; i++)
			{
				T val = m_list[i];
				m_dicc.Add(GetKeyDeItem(val), val);
			}
		}
	}
}
