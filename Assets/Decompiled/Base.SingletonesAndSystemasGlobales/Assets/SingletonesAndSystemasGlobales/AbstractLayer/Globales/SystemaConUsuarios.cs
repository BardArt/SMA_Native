using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public abstract class SystemaConUsuarios<TSystema, TIUserDeSystema> : Singleton<TSystema>, ISystemaSchedulable, ISystemaConUsers where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[SerializeField]
		private int m_userCount;

		private static ProfilerMarker PROF_USERS_COMPLETED = new ProfilerMarker("Systema.UsersCompleted");

		private static ProfilerMarker PROF_USERS_SCHEDULING = new ProfilerMarker("Systema.UsersScheduling");

		private UsuariosDeSystema<TSystema, TIUserDeSystema> m_usuarios;

		private HashSet<TIUserDeSystema> m_scheduledUsers = new HashSet<TIUserDeSystema>();

		private JobHandle? m_lastSchedule;

		public UsoDeProcesadores usoDeProcesadores;

		bool ISystemaConUsers.existe => Singleton<TSystema>.existeEnScena;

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

		protected override void Initiated()
		{
			base.Initiated();
			m_usuarios = new UsuariosDeSystema<TSystema, TIUserDeSystema>((TSystema)this);
			m_usuarios.onUsersChanged += OnUsersChanged;
		}

		protected sealed override void OnDestroyed(bool wasInitiated)
		{
			if (m_usuarios != null)
			{
				m_usuarios.onUsersChanged -= OnUsersChanged;
			}
			if (wasInitiated)
			{
				m_usuarios.Dispose();
				m_scheduledUsers = null;
			}
			OnDestroyed(wasInitiated, m_usuarios?.usersHadChanged == true);
		}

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
						TSystema system = Singleton<TSystema>.self;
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
						TSystema system = Singleton<TSystema>.self;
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
			if (!initiated)
			{
				return dependsOn;
			}
			return Schedule(dependsOn);
		}

		void ISystemaSchedulable.Complete()
		{
			if (initiated)
			{
				Complete();
				this.completedCalled?.Invoke(Singleton<TSystema>.instance);
			}
		}

		string ISystemaConUsers.name => base.name;
	}
}
