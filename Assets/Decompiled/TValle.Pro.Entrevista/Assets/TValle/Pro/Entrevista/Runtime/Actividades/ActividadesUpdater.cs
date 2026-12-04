using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	[RequireComponent(typeof(ActividadesManager))]
	public sealed class ActividadesUpdater : CustomUpdatedMonobehaviourBase
	{
		private ActividadesManager m_instance;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.updateAfterPupetMaster;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterDynamicColliders;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.beforeFixedUpdates3;

		public override GlobalUpdater.UpdateType? updateEvent4 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		public override GlobalUpdater.UpdateType? updateEvent5 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent6 => GlobalUpdater.UpdateType.meshUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_instance = GetComponent<ActividadesManager>();
		}

		public override void OnUpdateEvent1()
		{
			m_instance.current?.BeforeAnimationsUpdate();
		}

		public override void OnUpdateEvent2()
		{
			m_instance.current?.AfterAnimationsUpdate();
		}

		public override void OnUpdateEvent3()
		{
			m_instance.current?.BeforePhysicsUpdate();
		}

		public override void OnUpdateEvent4()
		{
			m_instance.current?.AfterPhysicsUpdate();
		}

		public override void OnUpdateEvent5()
		{
			m_instance.current?.BeforeAIUpdate();
		}

		public override void OnUpdateEvent6()
		{
			m_instance.current?.AfterAIUpdate();
		}
	}
}
