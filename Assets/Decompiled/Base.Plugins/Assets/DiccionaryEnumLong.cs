using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets
{
	public class DiccionaryEnumLong<TEnum, TValue> : IEnumerable<KeyValuePair<long, TValue>>, IEnumerable, ICollection<KeyValuePair<long, TValue>>, IDictionary<long, TValue>, IReadOnlyDictionary<long, TValue>, IReadOnlyCollection<KeyValuePair<long, TValue>>
	{
		private Func<TEnum, long> m_convertidor;

		private Dictionary<long, TValue> m_dicc;

		public Func<TEnum, long> convertidor => m_convertidor;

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

		public ICollection<long> Keys => m_dicc.Keys;

		public ICollection<TValue> Values => m_dicc.Values;

		public bool IsReadOnly => ((ICollection<KeyValuePair<long, TValue>>)m_dicc).IsReadOnly;

		IEnumerable<long> IReadOnlyDictionary<long, TValue>.Keys => ((IReadOnlyDictionary<long, TValue>)m_dicc).Keys;

		IEnumerable<TValue> IReadOnlyDictionary<long, TValue>.Values => ((IReadOnlyDictionary<long, TValue>)m_dicc).Values;

		public TValue this[long key]
		{
			get
			{
				return ((IDictionary<long, TValue>)m_dicc)[key];
			}
			set
			{
				((IDictionary<long, TValue>)m_dicc)[key] = value;
			}
		}

		public DiccionaryEnumLong(int capacidad, Func<TEnum, long> convertidor)
		{
			if (convertidor == null)
			{
				throw new ArgumentNullException("convertidor", "convertidor null reference.");
			}
			m_convertidor = convertidor;
			m_dicc = new Dictionary<long, TValue>(capacidad);
		}

		public DiccionaryEnumLong(Func<TEnum, long> convertidor)
		{
			if (convertidor == null)
			{
				throw new ArgumentNullException("convertidor", "convertidor null reference.");
			}
			m_convertidor = convertidor;
			m_dicc = new Dictionary<long, TValue>();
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

		public IEnumerator<KeyValuePair<long, TValue>> GetEnumerator()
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

		IEnumerator<KeyValuePair<long, TValue>> IEnumerable<KeyValuePair<long, TValue>>.GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		public void Add(KeyValuePair<long, TValue> item)
		{
			((ICollection<KeyValuePair<long, TValue>>)m_dicc).Add(item);
		}

		public bool Contains(KeyValuePair<long, TValue> item)
		{
			return ((ICollection<KeyValuePair<long, TValue>>)m_dicc).Contains(item);
		}

		public void CopyTo(KeyValuePair<long, TValue>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<long, TValue>>)m_dicc).CopyTo(array, arrayIndex);
		}

		public bool Remove(KeyValuePair<long, TValue> item)
		{
			return ((ICollection<KeyValuePair<long, TValue>>)m_dicc).Remove(item);
		}

		public void Add(long key, TValue value)
		{
			((IDictionary<long, TValue>)m_dicc).Add(key, value);
		}

		public bool ContainsKey(long key)
		{
			return ((IDictionary<long, TValue>)m_dicc).ContainsKey(key);
		}

		public bool Remove(long key)
		{
			return ((IDictionary<long, TValue>)m_dicc).Remove(key);
		}

		public bool TryGetValue(long key, out TValue value)
		{
			return ((IDictionary<long, TValue>)m_dicc).TryGetValue(key, out value);
		}
	}
}
