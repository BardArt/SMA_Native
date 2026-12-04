using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class IKTransformCopiador : BaseTrasnFormCopiador
	{
		[SerializeField]
		private GlobalUpdater.UpdateType m_FollowTargetGlobalUpdate;

		[SerializeField]
		private IKUpdateType m_FollowTargetUpdate;

		protected IIKUpdater m_updater;

		public sealed override int updateEvent1Index
		{
			get
			{
				if (m_FollowTargetUpdate == IKUpdateType.None)
				{
					return (int)m_FollowTargetGlobalUpdate;
				}
				return -1;
			}
		}

		public override string aplicarButtonString => "Actualizar metodo de actualizacion";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEn<ICharacterRoot, IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Unsubscribe();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ActualizarEventos();
		}

		public void Init(IKUpdateType updateType, Transform target, bool followScale = true)
		{
			m_FollowTargetUpdate = updateType;
			Init(followScale, base.transform, target);
			ActualizarEventos();
		}

		public void Init(GlobalUpdater.UpdateType updateType, Transform target, bool followScale = true)
		{
			m_FollowTargetUpdate = IKUpdateType.None;
			m_FollowTargetGlobalUpdate = updateType;
			Init(followScale, base.transform, target);
			ActualizarEventos();
		}

		public sealed override void OnUpdateEvent1()
		{
			OnUpdateToFollowTarget(null);
		}

		private void OnUpdateToFollowTarget(IIKUpdater updater)
		{
			if (base.isActiveAndEnabled)
			{
				Follow();
			}
		}

		public virtual void ActualizarEventos()
		{
			ReSubscribeToGlobalUpdater();
			Unsubscribe();
			Subscribe();
		}

		private void Subscribe()
		{
			if (m_updater != null)
			{
				switch (m_FollowTargetUpdate)
				{
				case IKUpdateType.beforeIK:
					m_updater.onAllIKsUpdating += OnUpdateToFollowTarget;
					break;
				case IKUpdateType.afterIK:
					m_updater.onAllIKsUpdated += OnUpdateToFollowTarget;
					break;
				case IKUpdateType.afterPhysicsIK:
					m_updater.onPhysicsIKUpdated += OnUpdateToFollowTarget;
					break;
				default:
					throw new ArgumentOutOfRangeException(m_FollowTargetUpdate.ToString());
				case IKUpdateType.None:
					break;
				}
			}
		}

		private void Unsubscribe()
		{
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdating -= OnUpdateToFollowTarget;
				m_updater.onAllIKsUpdated -= OnUpdateToFollowTarget;
				m_updater.onPhysicsIKUpdated -= OnUpdateToFollowTarget;
			}
		}
	}
}
