using System;
using UnityEngine;
using com.ootii.Actors;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	[RequireComponent(typeof(ActorController))]
	public class ActorControllerUpdater : CustomUpdatedMonobehaviourBase, ITValleActorControllerUpdater
	{
		private ActorController m_ActorController;

		public override int updateEvent1Index => 36;

		public override int updateEvent2Index => 37;

		public override int updateEvent3Index => 12;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ActorController = GetComponent<ActorController>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.UpdateActor();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.LateUpdateActor();
			}
		}

		public override void OnUpdateEvent3()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.FixedUpdateActor();
			}
		}

		void ITValleActorControllerUpdater.Update()
		{
			throw new NotImplementedException();
		}

		void ITValleActorControllerUpdater.LateUpdate()
		{
			throw new NotImplementedException();
		}
	}
}
