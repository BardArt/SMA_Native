using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.TValle.BeachGirl.Estimulos
{
	public class DictionaryDeEstimulosTactiles : IEnumerable<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>, IEnumerable, IClearable, ICollection<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>, IReadOnlyDictionary<(int, int), (EstimuloTactil, (EstimuloTactil, int))>, IReadOnlyCollection<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>
	{
		private Dictionary<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> m_dicc = new Dictionary<(int, int), (EstimuloTactil, (EstimuloTactil, int))>();

		public (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) this[(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante) key]
		{
			get
			{
				return m_dicc[((int)key.direccion, (int)key.estimulante)];
			}
			set
			{
				m_dicc[((int)key.direccion, (int)key.estimulante)] = value;
			}
		}

		public (EstimuloTactil, (EstimuloTactil, int)) this[(int, int) key]
		{
			get
			{
				return m_dicc[key];
			}
			set
			{
				m_dicc[key] = value;
			}
		}

		IEnumerable<(int, int)> IReadOnlyDictionary<(int, int), (EstimuloTactil, (EstimuloTactil, int))>.Keys => m_dicc.Keys;

		IEnumerable<(EstimuloTactil, (EstimuloTactil, int))> IReadOnlyDictionary<(int, int), (EstimuloTactil, (EstimuloTactil, int))>.Values => m_dicc.Values;

		public int Count => m_dicc.Count;

		public bool IsReadOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ICollection<(int, int)> Keys => m_dicc.Keys;

		public ICollection<(EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> Values => m_dicc.Values;

		public bool ContainsKey(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante)
		{
			return m_dicc.ContainsKey(((int)direccion, (int)estimulante));
		}

		public bool TryGetValue(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, out (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) value)
		{
			return m_dicc.TryGetValue(((int)direccion, (int)estimulante), out value);
		}

		public bool Remove(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante)
		{
			(int, int) key = ((int)direccion, (int)estimulante);
			if (m_dicc.TryGetValue(key, out (EstimuloTactil, (EstimuloTactil, int)) _))
			{
				return m_dicc.Remove(key);
			}
			return false;
		}

		public bool ContainsKey((int, int) key)
		{
			return m_dicc.ContainsKey((key.Item1, key.Item2));
		}

		public bool TryGetValue((int, int) key, out (EstimuloTactil, (EstimuloTactil, int)) value)
		{
			return m_dicc.TryGetValue((key.Item1, key.Item2), out value);
		}

		public void Add(KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item)
		{
			((ICollection<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>)m_dicc).Add(item);
		}

		public void Add(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) value)
		{
			m_dicc.Add(((int)direccion, (int)estimulante), value);
		}

		public void Add((int direccion, int estimulante) key, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) value)
		{
			m_dicc.Add(key, value);
		}

		public void Clear()
		{
			m_dicc.Clear();
		}

		public bool Contains(KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item)
		{
			return ((ICollection<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>)m_dicc).Contains(item);
		}

		public bool Contains(KeyValuePair<(DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> item)
		{
			return m_dicc.Contains(new KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>(((int)item.Key.direccion, (int)item.Key.estimulante), item.Value));
		}

		public IEnumerator<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>> GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		public bool Remove(KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item)
		{
			return ((ICollection<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>)m_dicc).Remove(item);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		IEnumerator<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>> IEnumerable<KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>>.GetEnumerator()
		{
			return m_dicc.GetEnumerator();
		}

		public void CopyTo(KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}
	}
}
