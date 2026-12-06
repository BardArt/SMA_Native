using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Collections;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	public abstract class ModificadorDeContactosBase<TSystema, TUser, TData> : Singleton<TSystema> where TSystema : ModificadorDeContactosBase<TSystema, TUser, TData> where TUser : ModificadorDeContactosUserBase<TData> where TData : struct
	{
		private HashSet<TUser> m_usuarios = new HashSet<TUser>();

		protected HashSet<EntityId> m_collidersIds = new HashSet<EntityId>();

		protected Dictionary<int, string> m_colliderToName = new Dictionary<int, string>();

		protected Dictionary<EntityId, EntityId> m_colliderToUserID = new Dictionary<EntityId, EntityId>();

		protected Dictionary<EntityId, TData> m_dataDeUserID = new Dictionary<EntityId, TData>();

		public void Add(TUser user)
		{
			if (!m_usuarios.Add(user))
			{
				return;
			}
			EntityId instanceID = user.GetEntityId();
			m_dataDeUserID.Add(instanceID, default(TData));
			for (int i = 0; i < user.colliders.Count; i++)
			{
				Collider collider = user.colliders[i];
				collider.hasModifiableContacts = true;
				EntityId instanceID2 = collider.GetEntityId();
				if (m_collidersIds.Add(instanceID2))
				{
					m_colliderToUserID.Add(instanceID2, instanceID);
				}
			}
		}

		public void Remove(TUser user)
		{
			m_usuarios.Remove(user);
			m_dataDeUserID.Remove(user.GetEntityId());
			for (int i = 0; i < user.colliders.Count; i++)
			{
				EntityId instanceID = user.colliders[i].GetEntityId();
				m_collidersIds.Remove(instanceID);
				m_colliderToUserID.Remove(instanceID);
			}
		}

		protected override void Initiated()
		{
			base.Initiated();
			GlobalUpdater.instancia.beforePhysics -= Instancia_beforePhysics;
			GlobalUpdater.instancia.beforePhysics += Instancia_beforePhysics;
			Physics.ContactModifyEvent -= Physics_ContactModifyEvent;
			Physics.ContactModifyEvent += Physics_ContactModifyEvent;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater.instancia.beforePhysics -= Instancia_beforePhysics;
			}
			Physics.ContactModifyEvent -= Physics_ContactModifyEvent;
		}

		private void Instancia_beforePhysics()
		{
			foreach (TUser usuario in m_usuarios)
			{
				usuario.UpdateData();
				m_dataDeUserID[usuario.GetEntityId()] = usuario.data;
			}
		}

		protected abstract void Physics_ContactModifyEvent(PhysicsScene arg1, NativeArray<ModifiableContactPair> arg2);
	}
}
