using UnityEngine;
using com.ootii.Cameras;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	[RequireComponent(typeof(BaseCameraRig))]
	public class BaseCameraRigUpdater : CustomUpdatedMonobehaviourBase, ITValleCamControllerUpdater
	{
		private BaseCameraRig m_Controller;

		public override int updateEvent1Index => 34;

		public override int updateEvent2Index => 38;

		public override int updateEvent3Index => 35;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Controller = GetComponent<BaseCameraRig>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_Controller.enabled)
			{
				m_Controller.UpdateCamera();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_Controller.enabled)
			{
				m_Controller.LateUpdateCamera();
			}
		}

		public override void OnUpdateEvent3()
		{
			if (m_Controller.enabled)
			{
				m_Controller.FixedUpdateCamera();
			}
		}
	}
}
