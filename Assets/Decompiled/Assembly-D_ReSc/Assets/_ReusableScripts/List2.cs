using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[Serializable]
	public class List2<T> : IEnumerable, ICollection, IList, ICollection<T>, IEnumerable<T>, IList<T>, IListNoModificar<T>
	{
		[CoolArrayItem]
		[SerializeField]
		private List<T> m_items = new List<T>();

		public T this[int index]
		{
			get
			{
				return m_items[index];
			}
			set
			{
				m_items[index] = value;
			}
		}

		object IList.this[int index]
		{
			get
			{
				return ((IList)m_items)[index];
			}
			set
			{
				((IList)m_items)[index] = value;
			}
		}

		public int Count => m_items.Count;

		public bool IsFixedSize => ((IList)m_items).IsFixedSize;

		public bool IsReadOnly => ((ICollection<T>)m_items).IsReadOnly;

		public bool IsSynchronized => ((ICollection)m_items).IsSynchronized;

		public object SyncRoot => ((ICollection)m_items).SyncRoot;

		public int Add(object value)
		{
			return ((IList)m_items).Add(value);
		}

		public void Add(T item)
		{
			m_items.Add(item);
		}

		public void Clear()
		{
			m_items.Clear();
		}

		public bool Contains(object value)
		{
			return ((IList)m_items).Contains(value);
		}

		public bool Contains(T item)
		{
			return m_items.Contains(item);
		}

		public void CopyTo(Array array, int index)
		{
			((ICollection)m_items).CopyTo(array, index);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			m_items.CopyTo(array, arrayIndex);
		}

		public IEnumerator<T> GetEnumerator()
		{
			return m_items.GetEnumerator();
		}

		public int IndexOf(object value)
		{
			return ((IList)m_items).IndexOf(value);
		}

		public int IndexOf(T item)
		{
			return m_items.IndexOf(item);
		}

		public void Insert(int index, object value)
		{
			((IList)m_items).Insert(index, value);
		}

		public void Insert(int index, T item)
		{
			m_items.Insert(index, item);
		}

		public void Remove(object value)
		{
			((IList)m_items).Remove(value);
		}

		public bool Remove(T item)
		{
			return m_items.Remove(item);
		}

		public void RemoveAt(int index)
		{
			m_items.RemoveAt(index);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return m_items.GetEnumerator();
		}
	}
}
