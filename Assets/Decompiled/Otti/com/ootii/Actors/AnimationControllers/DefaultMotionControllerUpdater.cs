using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[RequireComponent(typeof(MotionController))]
	public class DefaultMotionControllerUpdater : MonoBehaviour, ITValleMotionControllerUpdater
	{
		private MotionController m_controller;

		private void Awake()
		{
			m_controller = GetComponent<MotionController>();
		}

		public void FixedUpdate()
		{
			if (m_controller.enabled)
			{
				m_controller.FixedUpdateMotion();
			}
		}
	}
}
