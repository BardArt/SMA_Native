using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Mapas
{
	public abstract class MapaSingletonDeValores<T, TValor> : MapaSingleton<T> where T : MapaSingletonDeValores<T, TValor>
	{
		[NonSerialized]
		private List<TValor> m_valores;

		[NonSerialized]
		private List<string> m_fields;

		private Dictionary<string, TValor> m_valorDeField;

		public IReadOnlyList<string> fields
		{
			get
			{
				if (m_fields == null || m_fields.Count == 0)
				{
					Load();
				}
				return m_fields;
			}
		}

		public IReadOnlyList<TValor> valores
		{
			get
			{
				if (m_valores == null || m_valores.Count == 0)
				{
					Load();
				}
				return m_valores;
			}
		}

		public IReadOnlyDictionary<string, TValor> valoresDeFields
		{
			get
			{
				if (m_valorDeField == null || m_valorDeField.Count == 0)
				{
					Load();
				}
				return m_valorDeField;
			}
		}

		public bool ContieneField(string field)
		{
			if (m_valorDeField == null || m_valorDeField.Count == 0)
			{
				Load();
			}
			try
			{
				return m_valorDeField.ContainsKey(field);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void UpdateValores()
		{
			Load();
		}

		private void Load()
		{
			m_valores = new List<TValor>();
			m_fields = new List<string>();
			m_valorDeField = new Dictionary<string, TValor>();
			LoadValores(m_valores, m_fields);
			if (m_valores.Count != m_fields.Count)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < m_valores.Count; i++)
			{
				try
				{
					string text = m_fields[i];
					TValor val = m_valores[i];
					if (string.IsNullOrEmpty(text) || text.IndexOf(' ') >= 0)
					{
						throw new InvalidOperationException("field es nulo, vacio o contiene characteres invalidos");
					}
					if (val == null)
					{
						Debug.LogWarning("field con nombre " + text + ", es null o vacio. (si asi es planeado, ignorar esta advertencia)", this);
					}
					m_valorDeField.Add(text, val);
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		protected sealed override void OnJuegoLanzado()
		{
			ClearData();
			OnJuegoHaSidoLanzado();
		}

		protected abstract void OnJuegoHaSidoLanzado();

		protected void ClearData()
		{
			m_valores = null;
			m_fields = null;
			m_valorDeField = null;
		}

		protected abstract void LoadValores(List<TValor> valores, List<string> fields);
	}
}
