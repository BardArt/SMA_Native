using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemaMeshColliderBake.Implementation;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public sealed class MeshColliderSystemasUpdater : CustomUpdatedMonobehaviourBase
	{
		private ISystemaSchedulable m_heavy;

		private ISystemaSchedulable m_light;

		private ISystemaSchedulable m_altaPresicionV2;

		private ISystemaSchedulable m_afterPhysicsLowPriority;

		private ISystemaSchedulable m_LowPriority;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onDynamicColliders;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeFixedUpdates1;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public override GlobalUpdater.UpdateType? updateEvent4 => GlobalUpdater.UpdateType.meshUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent5 => GlobalUpdater.UpdateType.meshUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_heavy = GetComponentInChildren<SystemaMeshColliderBakerHeavy>();
			m_light = GetComponentInChildren<SystemaMeshColliderBakerLight>();
			m_altaPresicionV2 = GetComponentInChildren<SystemaMeshColliderBakerAltaPresicion>();
			m_afterPhysicsLowPriority = GetComponentInChildren<SystemaMeshColliderBakerAfterLowPriorityPhysics>();
			m_LowPriority = GetComponentInChildren<SystemaMeshColliderBakerLowPriority>();
			Singleton<CustomPhysicsUpdate>.instance.fixedUpdating += Instance_fixedUpdating;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<CustomPhysicsUpdate>.IsInScene)
			{
				Singleton<CustomPhysicsUpdate>.instance.fixedUpdating -= Instance_fixedUpdating;
			}
		}

		private void Instance_fixedUpdating(int fixedUpdateIndex, int fixedUpdateCount, int fixedUpdateRestantes)
		{
			// OnUpdateEvent1 (onDynamicColliders) already bakes AltaPresicion every rendered frame right before physics.
			// Re-baking a second time mid-frame resets MeshCollider.sharedMesh & hasModifiableContacts during physics substeps,
			// invalidating PhysX persistent contact caches and triggering redundant OnCollisionEnter waves.
		}

		public override void OnUpdateEvent1()
		{
			m_heavy?.Schedule();
			m_light?.Schedule();
			m_altaPresicionV2?.Schedule();
			m_heavy?.Complete();
			m_light?.Complete();
			m_altaPresicionV2?.Complete();
		}

		public override void OnUpdateEvent2()
		{
			m_afterPhysicsLowPriority?.Complete();
		}

		public override void OnUpdateEvent3()
		{
			m_afterPhysicsLowPriority?.Schedule();
		}

		public override void OnUpdateEvent4()
		{
			m_LowPriority?.Complete();
		}

		public override void OnUpdateEvent5()
		{
			m_LowPriority?.Schedule();
		}
	}
}
