using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets
{
	public class DiccionaryEnum<TEnum, TValue> : IEnumerable<KeyValuePair<int, TValue>>, IEnumerable, ICollection<KeyValuePair<int, TValue>>, IDictionary<int, TValue>, IReadOnlyDictionary<int, TValue>, IReadOnlyCollection<KeyValuePair<int, TValue>>
	{
		private Func<TEnum, int> m_convertidor;

		private Dictionary<int, TValue> m_dicc;

		public Func<TEnum, int> convertidor => m_convertidor;

		public TValue this[TEnum key]
		{
			get
			{
				return m_dicc[m_convertidor(key)];
			}
			set
			{
				m_dicc[m_convertidor(key)] = value;
			}
		}

		public int Count => m_dicc.Count;

		public ICollection<int> Keys => m_dicc.Keys;

		public ICollection<TValue> Values => m_dicc.Values;

		public bool IsReadOnly => ((ICollection<KeyValuePair<int, TValue>>)m_dicc).IsReadOnly;

		IEnumerable<int> IReadOnlyDictionary<int, TValue>.Keys => ((IReadOnlyDictionary<int, TValue>)m_dicc).Keys;

		IEnumerable<TValue> IReadOnlyDictionary<int, TValue>.Values => ((IReadOnlyDictionary<int, TValue>)m_dicc).Values;

		public TValue this[int key]
		{
			get
			{
				return ((IDictionary<int, TValue>)m_dicc)[key];
			}
			set
			{
				((IDictionary<int, TValue>)m_dicc)[key] = value;
			}
		}

		public DiccionaryEnum(int capacidad, Func<TEnum, int> convertidor)
		{
			if (convertidor == null)
			{
				throw new ArgumentNullException("convertidor", "convertidor null reference.");
			}
			m_convertidor = convertidor;
			m_dicc = new Dictionary<int, TValue>(capacidad);
		}

		public DiccionaryEnum(Func<TEnum, int> convertidor)
		{
			if (convertidor == null)
			{
				throw new ArgumentNullException("convertidor", "convertidor null reference.");
			}
			m_convertidor = convertidor;
			m_dicc = new Dictionary<int, TValue>();
		}

		public void Add(TEnum key, TValue value)
		{
			try
			{
				m_dicc.Add(m_convertidor(key), value);
			}
			catch (ArgumentException innerException)
			{
				throw new Exception("KEY REPETIDO: " + key?.ToString() + ", CON VALOR: " + m_convertidor(key), innerException);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void Clear()
		{
			m_dicc.Clear();
		}

		public bool ContainsKey(TEnum key)
		{
			return m_dicc.ContainsKey(m_convertidor(key));
		}

		public IEnumerator<KeyValuePair<int, TValue>> GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		public bool Remove(KeyValuePair<TEnum, TValue> item)
		{
			throw new NotSupportedException();
		}

		public bool Remove(TEnum key)
		{
			return m_dicc.Remove(m_convertidor(key));
		}

		public bool TryGetValue(TEnum key, out TValue value)
		{
			return m_dicc.TryGetValue(m_convertidor(key), out value);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		IEnumerator<KeyValuePair<int, TValue>> IEnumerable<KeyValuePair<int, TValue>>.GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		public void Add(KeyValuePair<int, TValue> item)
		{
			((ICollection<KeyValuePair<int, TValue>>)m_dicc).Add(item);
		}

		public bool Contains(KeyValuePair<int, TValue> item)
		{
			return ((ICollection<KeyValuePair<int, TValue>>)m_dicc).Contains(item);
		}

		public void CopyTo(KeyValuePair<int, TValue>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<int, TValue>>)m_dicc).CopyTo(array, arrayIndex);
		}

		public bool Remove(KeyValuePair<int, TValue> item)
		{
			return ((ICollection<KeyValuePair<int, TValue>>)m_dicc).Remove(item);
		}

		public void Add(int key, TValue value)
		{
			((IDictionary<int, TValue>)m_dicc).Add(key, value);
		}

		public bool ContainsKey(int key)
		{
			return ((IDictionary<int, TValue>)m_dicc).ContainsKey(key);
		}

		public bool Remove(int key)
		{
			return ((IDictionary<int, TValue>)m_dicc).Remove(key);
		}

		public bool TryGetValue(int key, out TValue value)
		{
			return ((IDictionary<int, TValue>)m_dicc).TryGetValue(key, out value);
		}
	}
}
