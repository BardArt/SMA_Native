using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemaMeshColliderBake.Abstract;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	[RequireComponent(typeof(IColliderBakerUserListiner))]
	public class GenericColliderBakerUser<TSystema, TUserDeSystema, TIUserDeSystema> : CustomMonobehaviour, IMeshColliderBakerUser<TSystema>, IUserDeSystema<TSystema>, IUserDeSystema where TSystema : SystemaMeshColliderBaker<TSystema, TIUserDeSystema> where TUserDeSystema : GenericColliderBakerUser<TSystema, TUserDeSystema, TIUserDeSystema>, TIUserDeSystema where TIUserDeSystema : IMeshColliderBakerUser<TSystema>
	{
		private (EntityId, bool, bool) m_lastState;

		private IColliderBakerUserListiner m_listiner;

		public EntityId instanceID => GetEntityId();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_listiner = GetComponent<IColliderBakerUserListiner>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<TSystema>.existeEnScena)
			{
				Singleton<TSystema>.instance.AddUser((TIUserDeSystema)(TUserDeSystema)this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<TSystema>.existeEnScena)
			{
				Singleton<TSystema>.instance.RemoveUser((TIUserDeSystema)(TUserDeSystema)this);
			}
		}

		public void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			m_listiner.Scheduling(firstSchedulingForUser, out var meshID, out var convex, out var doBake);
			(EntityId, bool, bool) lastState = (meshID, convex, doBake);
			bool flag = !lastState.Equals(m_lastState);
			m_lastState = lastState;
			if (firstSchedulingForUser || flag)
			{
				system.UpdateUserData(meshID, convex, doBake, (TIUserDeSystema)(TUserDeSystema)this);
			}
		}

		public void Completed(TSystema system)
		{
			m_listiner.Completed(m_lastState.Item3);
		}

		bool IUserDeSystema.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
