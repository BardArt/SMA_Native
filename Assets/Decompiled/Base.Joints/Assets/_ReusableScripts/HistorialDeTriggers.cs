using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class HistorialDeTriggers
	{
		public class State
		{
			private List<Collider> m_Others = new List<Collider>();

			private HashSet<Collider> m_OtherSet = new HashSet<Collider>();

			public int count => m_OtherSet.Count;

			public Collider Get(Collider col)
			{
				if (m_OtherSet.Contains(col))
				{
					return col;
				}
				throw new IndexOutOfRangeException();
			}

			public bool Contains(Collider other)
			{
				if (other == null)
				{
					return false;
				}
				return m_OtherSet.Contains(other);
			}

			public bool Add(Collider other)
			{
				if (other == null)
				{
					return false;
				}
				if (m_OtherSet.Add(other))
				{
					m_Others.Add(other);
					return true;
				}
				return false;
			}

			public bool AddOld(Collider other, State last, IUser user)
			{
				if (other == null)
				{
					return false;
				}
				if (last.Contains(other))
				{
					Collider other2 = last.Get(other);
					return Add(other2);
				}
				return Add(other);
			}

			public void Clear()
			{
				m_Others.Clear();
				m_OtherSet.Clear();
			}

			public void Copy(State other)
			{
				Clear();
				for (int i = 0; i < other.m_Others.Count; i++)
				{
					Add(other.m_Others[i]);
				}
			}

			public void LoadNuevos(State last, List<Collider> result)
			{
				for (int i = 0; i < m_Others.Count; i++)
				{
					Collider collider = m_Others[i];
					if (!last.Contains(collider))
					{
						result.Add(collider);
					}
				}
			}

			public void LoadRecurrentes(State last, List<Collider> result)
			{
				for (int i = 0; i < m_Others.Count; i++)
				{
					Collider collider = m_Others[i];
					if (last.Contains(collider))
					{
						result.Add(collider);
					}
				}
			}

			public void LoadIdos(State last, List<Collider> result)
			{
				for (int i = 0; i < last.m_Others.Count; i++)
				{
					Collider collider = last.m_Others[i];
					if (!Contains(collider))
					{
						result.Add(collider);
					}
				}
			}
		}

		public interface IUser
		{
			event Action<Collider> onTriggerEnter;

			event Action<Collider> onTriggerStay;

			event Action afterFixedUpdate;

			bool IsColliderValid(Collider other);

			void OnEnter(Collider other);

			void OnStay(Collider other);

			void OnExit(Collider other);
		}

		private IUser m_currentUser;

		private State m_Last = new State();

		private State m_Current = new State();

		private List<Collider> m_nuevos = new List<Collider>();

		private List<Collider> m_recurrentes = new List<Collider>();

		private List<Collider> m_idos = new List<Collider>();

		public HistorialDeTriggers(IUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user", "user null reference.");
			}
			m_currentUser = user;
			Suscribe();
		}

		public void Unsuscribe()
		{
			m_currentUser.onTriggerEnter -= M_currentUser_onTriggerEnter;
			m_currentUser.onTriggerStay -= M_currentUser_onTriggerStay;
			m_currentUser.afterFixedUpdate -= M_currentUser_afterFixedUpdate;
		}

		private void Suscribe()
		{
			m_currentUser.onTriggerEnter += M_currentUser_onTriggerEnter;
			m_currentUser.onTriggerStay += M_currentUser_onTriggerStay;
			m_currentUser.afterFixedUpdate += M_currentUser_afterFixedUpdate;
		}

		private void M_currentUser_afterFixedUpdate()
		{
			if (m_Last.count == 0 && m_Current.count == 0)
			{
				return;
			}
			try
			{
				m_Current.LoadNuevos(m_Last, m_nuevos);
				m_Current.LoadRecurrentes(m_Last, m_recurrentes);
				m_Current.LoadIdos(m_Last, m_idos);
				for (int i = 0; i < m_nuevos.Count; i++)
				{
					m_currentUser.OnEnter(m_nuevos[i]);
				}
				for (int j = 0; j < m_recurrentes.Count; j++)
				{
					m_currentUser.OnStay(m_recurrentes[j]);
				}
				for (int k = 0; k < m_idos.Count; k++)
				{
					m_currentUser.OnExit(m_idos[k]);
				}
			}
			finally
			{
				m_nuevos.Clear();
				m_recurrentes.Clear();
				m_idos.Clear();
				m_Last.Copy(m_Current);
				m_Current.Clear();
			}
		}

		private void M_currentUser_onTriggerEnter(Collider obj)
		{
			if (m_currentUser.IsColliderValid(obj))
			{
				m_Current.AddOld(obj, m_Last, m_currentUser);
			}
		}

		private void M_currentUser_onTriggerStay(Collider obj)
		{
			if (m_currentUser.IsColliderValid(obj))
			{
				m_Current.AddOld(obj, m_Last, m_currentUser);
			}
		}
	}
}
