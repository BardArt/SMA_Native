using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public abstract class SystemaLocalConUsuarios<TSystema, TIUserDeSystema> : MonoBehaviour, ISystemaSchedulable, ISystemaConUsers where TSystema : SystemaLocalConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystemaLocal<TSystema>
	{
		[SerializeField]
		private int m_userCount;

		private static ProfilerMarker PROF_USERS_COMPLETED = new ProfilerMarker("SystemaLocal.UsersCompleted");

		private static ProfilerMarker PROF_USERS_SCHEDULING = new ProfilerMarker("SystemaLocal.UsersScheduling");

		private static ProfilerMarker PROF_COMPLETED = new ProfilerMarker("SystemaLocal.Completed");

		private static ProfilerMarker PROF_SCHEDULING = new ProfilerMarker("SystemaLocal.Scheduling");

		private UsuariosDeSystema<TSystema, TIUserDeSystema> m_usuarios;

		private HashSet<TIUserDeSystema> m_scheduledUsers = new HashSet<TIUserDeSystema>();

		private JobHandle? m_lastSchedule;

		public UsoDeProcesadores usoDeProcesadores;

		[NonSerialized]
		private bool m_initiated;

		[NonSerialized]
		private bool m_wasDisabled;

		public bool initiated => m_initiated;

		bool ISystemaConUsers.existe => this != null;

		public event Action<TSystema> completedCalled;

		public void AddUser(TIUserDeSystema user)
		{
			m_usuarios.AddUser(user);
		}

		public void RemoveUser(TIUserDeSystema user)
		{
			if (m_usuarios.RemoveUser(user))
			{
				m_scheduledUsers.Remove(user);
			}
		}

		void ISystemaConUsers.AddUser(IUserDeSystema user)
		{
			AddUser((TIUserDeSystema)user);
		}

		void ISystemaConUsers.RemoveUser(IUserDeSystema user)
		{
			RemoveUser((TIUserDeSystema)user);
		}

		private IEnumerator Start()
		{
			yield return Initiate();
		}

		public IEnumerator Initiate()
		{
			if (!m_initiated)
			{
				yield return Initiating();
				m_usuarios = new UsuariosDeSystema<TSystema, TIUserDeSystema>((TSystema)this);
				m_usuarios.onUsersChanged += OnUsersChanged;
				m_initiated = true;
				Initiated();
			}
		}

		public void FastInitiate()
		{
			if (!m_initiated)
			{
				FastInitiating();
				m_usuarios = new UsuariosDeSystema<TSystema, TIUserDeSystema>((TSystema)this);
				m_usuarios.onUsersChanged += OnUsersChanged;
				m_initiated = true;
				Initiated();
			}
		}

		private void OnEnable()
		{
			if (m_initiated && m_wasDisabled)
			{
				m_wasDisabled = false;
				IReadOnlyList<TIUserDeSystema> readOnlyList = m_usuarios.ObtenerCopiaDeInstanciasDeUsuarios();
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					readOnlyList[i].OnSystemaReEnabled();
				}
			}
		}

		private void OnDisable()
		{
			if (m_initiated)
			{
				m_wasDisabled = true;
				IReadOnlyList<TIUserDeSystema> readOnlyList = m_usuarios.ObtenerCopiaDeInstanciasDeUsuarios();
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					readOnlyList[i].OnSystemaDisabled();
				}
			}
		}

		private void OnDestroy()
		{
			if (m_usuarios != null)
			{
				m_usuarios.onUsersChanged -= OnUsersChanged;
			}
			if (m_initiated)
			{
				IReadOnlyList<TIUserDeSystema> readOnlyList = m_usuarios.ObtenerCopiaDeInstanciasDeUsuarios();
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					readOnlyList[i].OnSystemaDestroyed();
				}
				m_usuarios.Dispose();
				m_scheduledUsers = null;
			}
			OnDestroyed(m_initiated, m_usuarios?.usersHadChanged == true);
		}

		protected abstract IEnumerator Initiating();

		protected abstract void FastInitiating();

		protected abstract void Initiated();

		protected abstract void OnDestroyed(bool wasInitiated, bool usersHadChanged);

		protected int ObtenerIndexDeUsuario(TIUserDeSystema user)
		{
			return m_usuarios.ObtenerIndexDeUsuario(user);
		}

		protected TIUserDeSystema ObtenerUsuario(EntityId instanceID)
		{
			return m_usuarios.ObtenerUsuario(instanceID);
		}

		protected NativeArray<EntityId>.ReadOnly ObtenerUsers()
		{
			return m_usuarios.ObtenerUsers();
		}

		protected int ObtenerUsersCount()
		{
			m_userCount = m_usuarios.ObtenerUsersCount();
			return m_userCount;
		}

		private JobHandle Schedule(JobHandle dependsOn)
		{
			m_usuarios.CheckUsersChanged();
			dependsOn = OnScheduling(dependsOn);
			m_lastSchedule?.Complete();
			m_lastSchedule = null;
			int num = ObtenerUsersCount();
			try
			{
				NativeArray<EntityId>.ReadOnly readOnly = ObtenerUsers();
				NativeList<int> nativeList = new NativeList<int>(Allocator.TempJob);
				for (int i = 0; i < num; i++)
				{
					EntityId id = readOnly[i];
					if (m_usuarios.TryGetUsuario(id, out var user))
					{
						bool flag = m_scheduledUsers.Add(user);
						if (flag)
						{
							nativeList.Add(in i);
						}
						TSystema system = (TSystema)this;
						user.Scheduling(system, flag);
					}
				}
				if (m_scheduledUsers.Count != num)
				{
					Debug.LogError("Schedule: Cantidad de usuarios esta desfasada: en systema " + base.name + " de tipo" + GetType().Name + "user count: " + num + " scheduled users: " + m_scheduledUsers.Count + " Usuarios: " + string.Join(" ", m_scheduledUsers.Select((TIUserDeSystema p) => (p as UnityEngine.Object)?.name)), this);
				}
				if (nativeList.Length > 0)
				{
					dependsOn = OnSchedulingFirstTimeUsers(nativeList.AsArray().AsReadOnly(), dependsOn);
				}
				nativeList.Dispose(dependsOn);
			}
			finally
			{
			}
			if (num > 0)
			{
				m_lastSchedule = OnSchedule(num, UsuariosDeSystemaHandles.ObtenerInnerloopBatchCount(usoDeProcesadores, num), dependsOn);
				OnScheduled(m_lastSchedule.Value);
				return m_lastSchedule.Value;
			}
			return dependsOn;
		}

		private void Complete()
		{
			OnCompleting();
			m_lastSchedule?.Complete();
			m_lastSchedule = null;
			try
			{
				int num = ObtenerUsersCount();
				NativeArray<EntityId>.ReadOnly readOnly = ObtenerUsers();
				for (int i = 0; i < num; i++)
				{
					EntityId id = readOnly[i];
					if (m_usuarios.TryGetUsuario(id, out var user))
					{
						TSystema system = (TSystema)this;
						user.Completed(system);
					}
				}
			}
			finally
			{
			}
			OnCompleted();
		}

		protected abstract void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newWsersIndexes, int newWsersIndexesCount);

		protected abstract JobHandle OnScheduling(JobHandle dependsOn);

		protected abstract JobHandle OnSchedulingFirstTimeUsers(NativeArray<int>.ReadOnly firstTimeUsersIndexes, JobHandle dependsOn);

		protected abstract JobHandle OnSchedule(int arrayLength, int innerloopBatchCount, JobHandle dependsOn);

		protected abstract void OnScheduled(JobHandle dependsOn);

		protected abstract void OnCompleting();

		protected abstract void OnCompleted();

		JobHandle ISystemaSchedulable.Schedule(JobHandle dependsOn)
		{
			if (!m_initiated)
			{
				return dependsOn;
			}
			return Schedule(dependsOn);
		}

		void ISystemaSchedulable.Complete()
		{
			if (m_initiated)
			{
				Complete();
				this.completedCalled?.Invoke((TSystema)this);
			}
		}

		string ISystemaConUsers.name => base.name;
	}
}
