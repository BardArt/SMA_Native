using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Cameras
{
	public class AlwaysFaceCameraTvalle : CustomUpdatedMonobehaviourBase
	{
		public bool yAxisOnly;

		private Transform myTransform;

		[SerializeField]
		private Camera m_mainCamera;

		public override int updateEvent1Index => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			myTransform = base.transform;
		}

		public override void OnUpdateEvent1()
		{
			if (m_mainCamera == null)
			{
				m_mainCamera = Camera.main;
				if (m_mainCamera == null)
				{
					return;
				}
			}
			if (myTransform != null && m_mainCamera != null)
			{
				if (yAxisOnly)
				{
					Vector3 vector = new Vector3(m_mainCamera.transform.position.x, myTransform.position.y, m_mainCamera.transform.position.z);
					myTransform.LookAt(myTransform.position - vector);
				}
				else
				{
					myTransform.rotation = Quaternion.LookRotation(myTransform.position - m_mainCamera.transform.position);
				}
			}
		}
	}
}
