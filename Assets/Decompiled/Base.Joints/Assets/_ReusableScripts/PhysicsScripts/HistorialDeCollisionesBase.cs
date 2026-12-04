using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class HistorialDeCollisionesBase<TColision, TStateColliders, TStateRigids, TUser, TData> : IHistorialColisiones<TColision>, IHistorialColisionesEventos where TColision : ColisionBasicaV2, IClearable, new() where TStateColliders : CollidersStateBase<TColision, TData>, new() where TStateRigids : RigidBodiesStateBase<TColision, TData>, new() where TUser : IBasicUser<TColision, TData>
	{
		protected UnityEngine.Object m_currentUserAsUnityObject;

		protected TUser m_currentUser;

		public bool debugReport;

		public readonly TipoDeHistorialDeCollisiones tipoDeHistorialDeCollisiones;

		protected List<TColision> m_nuevos = new List<TColision>();

		protected List<TColision> m_recurrentes = new List<TColision>();

		protected List<TColision> m_idos = new List<TColision>();

		protected SimplePoolDeClearables<TColision> m_poolDeCollisones = new SimplePoolDeClearables<TColision>();

		[SerializeField]
		private TStateColliders m_CurrentStateColliders;

		[SerializeField]
		private TStateRigids m_CurrentStateRigids;

		[SerializeField]
		private TStateColliders m_LastStateColliders;

		[SerializeField]
		private TStateRigids m_LastStateRigids;

		protected IState<TColision, TData> m_LastState;

		protected IState<TColision, TData> m_CurrentState;

		public IState<TColision, TData> lastState => m_LastState;

		public IState<TColision, TData> currentState => m_CurrentState;

		public int lastStateCount => m_LastState.count;

		public event Action<ColisionBasicaV2> collisionEnterBase;

		public event Action<ColisionBasicaV2> collisionStayBase;

		public event Action<ColisionBasicaV2> collisionExitBase;

		public event Action<TColision> collisionEnter;

		public event Action<TColision> collisionStay;

		public event Action<TColision> collisionExit;

		protected HistorialDeCollisionesBase(TUser user, TipoDeHistorialDeCollisiones tipo)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user", "user null reference.");
			}
			tipoDeHistorialDeCollisiones = tipo;
			switch (tipo)
			{
			case TipoDeHistorialDeCollisiones.colliders:
				m_LastState = (m_LastStateColliders = new TStateColliders());
				m_CurrentState = (m_CurrentStateColliders = new TStateColliders());
				break;
			case TipoDeHistorialDeCollisiones.rigidbodies:
				m_LastState = (m_LastStateRigids = new TStateRigids());
				m_CurrentState = (m_CurrentStateRigids = new TStateRigids());
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			m_currentUser = user;
			m_currentUserAsUnityObject = m_currentUser as UnityEngine.Object;
			Suscribe();
		}

		public void Unsuscribe()
		{
			ref TUser currentUser = ref m_currentUser;
			Action<object> value = M_currentUser_onDisable;
			currentUser.onDisabled -= value;
		}

		private void Suscribe()
		{
			ref TUser currentUser = ref m_currentUser;
			Action<object> value = M_currentUser_onDisable;
			currentUser.onDisabled += value;
		}

		public void OnCollisionEnter(TData obj)
		{
			if (DataIsValid(obj))
			{
				AddDataToState(obj);
			}
		}

		public void OnCollisionStay(TData obj)
		{
			if (DataIsValid(obj))
			{
				AddDataToState(obj);
			}
		}

		public void OnCollisionExit(TData obj)
		{
			if (DataIsValid(obj))
			{
				AddDataToState(obj);
			}
		}

		public void AfterCollision()
		{
			if (m_LastState == m_CurrentState)
			{
				Debug.LogError("Estados no pueden ser los mismos");
			}
			if (m_LastState.count == 0 && m_CurrentState.count == 0)
			{
				return;
			}
			try
			{
				_ = debugReport;
				m_CurrentState.LoadNuevos(m_LastState, m_nuevos);
				_ = debugReport;
				_ = debugReport;
				m_CurrentState.LoadRecurrentes(m_LastState, m_recurrentes);
				_ = debugReport;
				_ = debugReport;
				m_CurrentState.LoadIdos(m_LastState, m_idos);
				_ = debugReport;
				_ = debugReport;
				for (int i = 0; i < m_nuevos.Count; i++)
				{
					TColision val = m_nuevos[i];
					if (!val.poblado)
					{
						throw new NotSupportedException("Collision no esta poblada.");
					}
					((IColisionDataInyector)val).tipo = TipoDeColision.enter;
					this.collisionEnterBase?.Invoke(val);
					this.collisionEnter?.Invoke(val);
				}
				_ = debugReport;
				_ = debugReport;
				for (int j = 0; j < m_recurrentes.Count; j++)
				{
					TColision val2 = m_recurrentes[j];
					if (!val2.poblado)
					{
						throw new NotSupportedException("Collision no esta poblada.");
					}
					((IColisionDataInyector)val2).tipo = TipoDeColision.stay;
					this.collisionStayBase?.Invoke(val2);
					this.collisionStay?.Invoke(val2);
				}
				_ = debugReport;
				_ = debugReport;
				for (int k = 0; k < m_idos.Count; k++)
				{
					TColision val3 = m_idos[k];
					if (!val3.poblado)
					{
						throw new NotSupportedException("Collision no esta poblada.");
					}
					((IColisionDataInyector)val3).tipo = TipoDeColision.exit;
					this.collisionExitBase?.Invoke(val3);
					this.collisionExit?.Invoke(val3);
				}
				_ = debugReport;
			}
			finally
			{
				_ = debugReport;
				m_nuevos.Clear();
				m_recurrentes.Clear();
				m_idos.Clear();
				m_LastState.RetornarAPool(m_poolDeCollisones);
				m_LastState.Copy(m_CurrentState);
				m_CurrentState.Clear();
				_ = debugReport;
			}
		}

		protected virtual bool DataIsValid(TData data)
		{
			return data != null;
		}

		private void M_currentUser_onDisable(object obj)
		{
			m_CurrentState.LoadIdos(m_LastState, m_idos);
			for (int i = 0; i < m_idos.Count; i++)
			{
				TColision val = m_idos[i];
				if (val.poblado)
				{
					this.collisionExitBase?.Invoke(val);
					this.collisionExit?.Invoke(val);
				}
			}
			m_idos.Clear();
			m_CurrentState.RetornarAPool(m_poolDeCollisones);
			m_CurrentState.Clear();
			m_LastState.RetornarAPool(m_poolDeCollisones);
			m_LastState.Clear();
		}

		protected bool AddDataToState(TData data)
		{
			if (!DataIsValid(data))
			{
				return false;
			}
			TColision item = m_poolDeCollisones.GetItem();
			if (!m_currentUser.PoblarColision(item, data))
			{
				m_poolDeCollisones.ReturnItem(item);
				return false;
			}
			if (!m_CurrentState.Add(item))
			{
				m_poolDeCollisones.ReturnItem(item);
				return false;
			}
			if (!item.poblado)
			{
				throw new NotSupportedException("Collision no se poblo.");
			}
			if (m_LastState.Contains(data))
			{
				m_LastState.GetFromData(data);
			}
			return true;
		}

		public void InLastStateGetBy<T>(IList<T> result, bool buscarEnPadres, bool buscarEnRigids, IList<TColision> resultCollision)
		{
			if (m_LastState != null && m_LastState.count != 0)
			{
				m_LastState.GetByEnColliders(result, buscarEnPadres, buscarEnRigids, resultCollision);
			}
		}
	}
}
