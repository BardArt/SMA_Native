using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Mapas
{
	public abstract class MapaSingletonDeValoresUnicos<T_Map> : MapaSingleton<T_Map> where T_Map : MapaSingletonDeValoresUnicos<T_Map>
	{
		public const string valoresEditorPropertyName = "valoresEditor";

		public const string fieldsEditorPropertyName = "fieldsEditor";

		[NonSerialized]
		private List<string> m_valores;

		[NonSerialized]
		private List<string> m_fields;

		[NonSerialized]
		private Dictionary<string, string> m_fieldToValor;

		[NonSerialized]
		private Dictionary<string, int> m_indexDeValor;

		public static IReadOnlyList<string> valoresEditor => MapaSingleton<T_Map>.instance.valores;

		public static IReadOnlyList<string> fieldsEditor => MapaSingleton<T_Map>.instance.fields;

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

		public IReadOnlyList<string> valores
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

		public int ObtenerIndexDeValor(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return -1;
			}
			if (m_indexDeValor == null || m_indexDeValor.Count == 0)
			{
				Load();
			}
			try
			{
				if (!m_indexDeValor.TryGetValue(name, out var value))
				{
					return -1;
				}
				return value;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string ObtenerValorDeField(string field)
		{
			if (string.IsNullOrWhiteSpace(field))
			{
				return field;
			}
			if (m_fieldToValor == null || m_fieldToValor.Count == 0)
			{
				Load();
			}
			try
			{
				if (!m_fieldToValor.TryGetValue(field, out var value))
				{
					return field;
				}
				return value;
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
			m_valores = new List<string>();
			m_fields = new List<string>();
			m_fieldToValor = new Dictionary<string, string>();
			m_indexDeValor = new Dictionary<string, int>();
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
					string text2 = m_valores[i];
					if (string.IsNullOrEmpty(text) || text.IndexOf(' ') >= 0)
					{
						throw new InvalidOperationException("field es nulo, vacio o contiene characteres invalidos");
					}
					if (string.IsNullOrEmpty(text2) && Application.isEditor)
					{
						Debug.LogWarning("field con nombre " + text + ", es null o vacio. (si asi es planeado, ignorar esta advertencia)", this);
					}
					m_fieldToValor.Add(text, text2);
					m_indexDeValor.Add(text2, i);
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
			OnJuegoLanzadoValoresUnicos();
		}

		protected abstract void OnJuegoLanzadoValoresUnicos();

		protected void ClearData()
		{
			m_valores = null;
			m_fields = null;
			m_fieldToValor = null;
		}

		protected abstract void LoadValores(List<string> valores, List<string> fields);

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Refresh Names"
			};
		}

		protected override void OnAplicar1()
		{
			base.OnAplicar1();
			ClearData();
		}
	}
}
