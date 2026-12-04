using UnityEngine;
using com.ootii.Actors.AnimationControllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	[RequireComponent(typeof(MotionController))]
	public class MotionControllerUpdater : CustomUpdatedMonobehaviourBase, ITValleMotionControllerUpdater
	{
		private MotionController m_Controller;

		public override int updateEvent1Index => 13;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Controller = GetComponent<MotionController>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_Controller.enabled)
			{
				m_Controller.FixedUpdateMotion();
			}
		}
	}
}
