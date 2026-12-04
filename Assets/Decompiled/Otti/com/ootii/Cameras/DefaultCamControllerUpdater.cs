using System;
using UnityEngine;

namespace com.ootii.Cameras
{
	[RequireComponent(typeof(BaseCameraRig))]
	public class DefaultCamControllerUpdater : MonoBehaviour, ITValleCamControllerUpdater
	{
		private BaseCameraRig m_Controller;

		private void Awake()
		{
			m_Controller = GetComponent<BaseCameraRig>();
			if (m_Controller == null)
			{
				throw new ArgumentNullException("m_Controller", "m_Controller null reference.");
			}
		}

		public void FixedUpdate()
		{
			if (m_Controller.enabled)
			{
				m_Controller.FixedUpdateCamera();
			}
		}

		public void LateUpdate()
		{
			if (m_Controller.enabled)
			{
				m_Controller.LateUpdateCamera();
			}
		}

		public void Update()
		{
			if (m_Controller.enabled)
			{
				m_Controller.UpdateCamera();
			}
		}
	}
}
