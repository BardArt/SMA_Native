using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	internal class UsuariosDeSystema<TSystema, TIUserDeSystema> : IDisposable where TSystema : ISystemaConUsers where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		private static ProfilerMarker PROF_ON_USERS_CHANGED = new ProfilerMarker("Systema.UserChanged");

		private static ProfilerMarker PROF_UPDATING_USERS = new ProfilerMarker("Systema.UpdatingUsers");

		private bool m_usersChanged;

		private bool m_usersHadChanged;

		private TSystema m_systema;

		private Dictionary<EntityId, TIUserDeSystema> m_instanceID_To_User = new Dictionary<EntityId, TIUserDeSystema>(10);

		private NativeParallelHashMap<EntityId, int> m_userToIndex;

		private NativeParallelHashSet<EntityId> m_usuariosIDHashes;

		private FakeJobList<EntityId> m_UsuariosIDs;

		private FakeJobListPedidoDeUsuario m_ChangingUsuarios;

		[Obsolete("", true)]
		private FakeJobListInt m_RemovingUsuarios;

		[Obsolete("", true)]
		private FakeJobListInt m_AddingUsuarios;

		public bool usersHadChanged => m_usersHadChanged;

		public event OnUsersChangedHandler onUsersChanged;

		public UsuariosDeSystema(TSystema systema)
		{
			if (systema == null)
			{
				throw new ArgumentNullException("systema", "systema null reference.");
			}
			m_systema = systema;
			m_usuariosIDHashes = new NativeParallelHashSet<EntityId>(10, Allocator.Persistent);
			m_ChangingUsuarios = new FakeJobListPedidoDeUsuario(10);
			m_UsuariosIDs = new FakeJobList<EntityId>(10);
			m_userToIndex = new NativeParallelHashMap<EntityId, int>(10, Allocator.Persistent);
		}

		public void Dispose()
		{
			m_userToIndex.Dispose();
			m_usuariosIDHashes.Dispose();
			if (m_ChangingUsuarios != null)
			{
				m_ChangingUsuarios.Dispose();
			}
			if (m_UsuariosIDs != null)
			{
				m_UsuariosIDs.Dispose();
			}
			m_instanceID_To_User = null;
		}

		public IReadOnlyList<TIUserDeSystema> ObtenerCopiaDeInstanciasDeUsuarios()
		{
			return m_instanceID_To_User.Values.ToArray();
		}

		public NativeArray<EntityId>.ReadOnly ObtenerUsers()
		{
			return m_UsuariosIDs.GetNativeItems().AsReadOnly();
		}

		public int ObtenerUsersCount()
		{
			return m_UsuariosIDs.Count;
		}

		public bool TryGetUsuario(EntityId id, out TIUserDeSystema user)
		{
			return m_instanceID_To_User.TryGetValue(id, out user);
		}

		public TIUserDeSystema ObtenerUsuario(EntityId instanceID)
		{
			return m_instanceID_To_User[instanceID];
		}

		public int ObtenerIndexDeUsuario(TIUserDeSystema user)
		{
			m_userToIndex.TryGetValue(user.instanceID, out var item);
			return item;
		}

		public bool AddUser(TIUserDeSystema user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user", "user null reference.");
			}
			if (m_instanceID_To_User.ContainsKey(user.instanceID))
			{
				return false;
			}
			m_usersChanged = true;
			EntityId instanceID = user.instanceID;
			m_instanceID_To_User.Add(instanceID, user);
			if (m_ChangingUsuarios.Count >= m_ChangingUsuarios.capacity)
			{
				m_ChangingUsuarios.Resize(m_ChangingUsuarios.Count * 2);
			}
			m_ChangingUsuarios.Add(new PedidoDeUsuario(instanceID, Add: true));
			return true;
		}

		public bool RemoveUser(TIUserDeSystema user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user", "user null reference.");
			}
			if (!m_instanceID_To_User.ContainsKey(user.instanceID))
			{
				return false;
			}
			m_usersChanged = true;
			EntityId instanceID = user.instanceID;
			if (m_ChangingUsuarios.Count >= m_ChangingUsuarios.capacity)
			{
				m_ChangingUsuarios.Resize(m_ChangingUsuarios.Count * 2);
			}
			m_instanceID_To_User.Remove(instanceID);
			m_ChangingUsuarios.Add(new PedidoDeUsuario(instanceID, Add: false));
			return true;
		}

		public void CheckUsersChanged()
		{
			if (m_usersChanged)
			{
				UsersChanged();
				m_usersHadChanged = true;
				m_usersChanged = false;
			}
		}

		private void UsersChanged()
		{
			NativeArray<EntityId> lastUsers = new NativeArray<EntityId>(m_UsuariosIDs.GetNativeItems(), Allocator.TempJob);
			int count = m_UsuariosIDs.Count;
			NativeList<int2> nativeList = new NativeList<int2>(m_usersHadChanged ? count : 0, Allocator.TempJob);
			NativeParallelHashSet<EntityId> nativeParallelHashSet = new NativeParallelHashSet<EntityId>(m_ChangingUsuarios.Count, Allocator.TempJob);
			NativeList<int> nativeList2 = new NativeList<int>(m_ChangingUsuarios.Count, Allocator.TempJob);
			JobHandle dependsOn = default(JobHandle);
			try
			{
				if (m_ChangingUsuarios.Count > 0)
				{
					dependsOn = new JobChangeUsers
					{
						changingUsersCount = m_ChangingUsuarios.GetNativeCount(),
						changingUsers = m_ChangingUsuarios.GetNativeItems(),
						usersSet = m_usuariosIDHashes,
						newUserSet = nativeParallelHashSet
					}.Schedule(dependsOn);
				}
				m_UsuariosIDs.Clear();
				if (m_instanceID_To_User.Count > m_UsuariosIDs.capacity)
				{
					m_UsuariosIDs.Resize(m_instanceID_To_User.Count);
				}
				dependsOn = new JobRefreshUsers
				{
					users = m_UsuariosIDs.GetNativeItems(),
					usersCount = m_UsuariosIDs.GetNativeCount(),
					usersSet = m_usuariosIDHashes,
					userToIndex = m_userToIndex,
					newUsersSet = nativeParallelHashSet,
					newUserIndexes = nativeList2
				}.Schedule(dependsOn);
				if (m_usersHadChanged)
				{
					dependsOn = new JobTrackUsersIndexChange
					{
						lastUsersCount = count,
						lastUsers = lastUsers,
						currentUsersCountNative = m_UsuariosIDs.GetNativeCount(),
						currentUsers = m_UsuariosIDs.GetNativeItems(),
						currentUsersChecker = m_usuariosIDHashes,
						fromTo = nativeList
					}.Schedule(dependsOn);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				dependsOn.Complete();
			}
			lastUsers.Dispose();
			m_ChangingUsuarios.Clear();
			if (m_userToIndex.Count() != m_UsuariosIDs.Count || m_instanceID_To_User.Count != m_UsuariosIDs.Count)
			{
				Debug.LogError("UsersChanged: Cantidad de usuarios esta desfasada: en systema " + m_systema.name + " de tipo" + GetType().Name + ", usuario a index count: " + m_userToIndex.Count() + " instances id count: " + m_instanceID_To_User.Count + " usuarios count: " + m_UsuariosIDs.Count + " usuarios: " + string.Join(" ", m_instanceID_To_User.Select(p => (p.Value as UnityEngine.Object)?.name)), m_systema as UnityEngine.Object);
			}
			if (!m_usersHadChanged && nativeList.Length > 0)
			{
				Debug.LogError("UsersChanged: Usuarios Intercabiados debe ser zero: en systema " + m_systema.name + " de tipo" + GetType().Name, m_systema as UnityEngine.Object);
			}
			try
			{
				this.onUsersChanged?.Invoke(m_usersHadChanged, nativeList, nativeList.Length, nativeList2, nativeList2.Length);
			}
			finally
			{
				nativeList2.Dispose();
				nativeParallelHashSet.Dispose();
				nativeList.Dispose();
			}
		}
	}
}
