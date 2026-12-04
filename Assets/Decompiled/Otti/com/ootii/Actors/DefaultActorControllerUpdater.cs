using System;
using UnityEngine;

namespace com.ootii.Actors
{
	[RequireComponent(typeof(ActorController))]
	public class DefaultActorControllerUpdater : MonoBehaviour, ITValleActorControllerUpdater
	{
		private ActorController m_ActorController;

		private void Awake()
		{
			m_ActorController = GetComponent<ActorController>();
			if (m_ActorController == null)
			{
				throw new ArgumentNullException("m_ActorController", "m_ActorController null reference.");
			}
		}

		public void FixedUpdate()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.FixedUpdateActor();
			}
		}

		public void LateUpdate()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.LateUpdateActor();
			}
		}

		public void Update()
		{
			if (m_ActorController.enabled)
			{
				m_ActorController.UpdateActor();
			}
		}
	}
}
