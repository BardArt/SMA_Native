using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	[Serializable]
	public class ResultadoDeGrupos<TSujeto> : IGruposDeSujetos, IClearable, IResultadoDeGruposAdder<TSujeto> where TSujeto : class, ISujeto
	{
		[Serializable]
		public class Grupo : IGrupoDeSujetos
		{
			public TSujeto main;

			public List<TSujeto> gemelos;

			ISujeto IGrupoDeSujetos.main => main;

			IReadOnlyCollection<ISujeto> IGrupoDeSujetos.gemelos => gemelos;

			public bool Contains(ISujeto other)
			{
				if (main != other)
				{
					return gemelos.Contains(other);
				}
				return true;
			}
		}

		protected Dictionary<TSujeto, Grupo> m_grupos = new Dictionary<TSujeto, Grupo>();

		public IReadOnlyDictionary<TSujeto, Grupo> grupos => m_grupos;

		IGrupoDeSujetos IGruposDeSujetos.this[ISujeto sujeto] => m_grupos[sujeto as TSujeto];

		public int Count => m_grupos.Count;

		IReadOnlyCollection<IGrupoDeSujetos> IGruposDeSujetos.grupos => m_grupos.Values;

		void IResultadoDeGruposAdder<TSujeto>.Add(TSujeto cabezaDeGrupo, Grupo grupo)
		{
			try
			{
				m_grupos.Add(cabezaDeGrupo, grupo);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				throw ex;
			}
		}

		void IResultadoDeGruposAdder<TSujeto>.ClearGrupos()
		{
			m_grupos.Clear();
		}

		public void Clear()
		{
			m_grupos.Clear();
		}

		public bool Contains(ISujeto other)
		{
			foreach (KeyValuePair<TSujeto, Grupo> grupo in m_grupos)
			{
				if (grupo.Value.Contains(other))
				{
					return true;
				}
			}
			return false;
		}

		public void Load(IGruposDeSujetos other)
		{
			foreach (IGrupoDeSujetos grupo2 in other.grupos)
			{
				if (!(grupo2.main is TSujeto val))
				{
					continue;
				}
				Grupo grupo;
				if (!m_grupos.ContainsKey(val))
				{
					grupo = new Grupo();
					grupo.main = val;
					grupo.gemelos = new List<TSujeto>();
					m_grupos.Add(val, grupo);
				}
				else
				{
					grupo = m_grupos[val];
				}
				List<TSujeto> gemelos = grupo.gemelos;
				foreach (ISujeto gemelo in grupo2.gemelos)
				{
					if (gemelo is TSujeto item)
					{
						gemelos.Add(item);
					}
				}
			}
		}
	}
}
