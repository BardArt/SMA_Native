using Assets.Base.Globales.Runtime.Cameras;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.OnScreen
{
	public class AlwaysFaceActiveCamera : CustomUpdatedMonobehaviourBase
	{
		public bool yAxisOnly;

		private Transform myTransform;

		public override int updateEvent1Index => 42;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			myTransform = base.transform;
		}

		public override void OnUpdateEvent1()
		{
			Camera currentActivedCamera = Singleton<GameActiveCamerasController>.instance.currentActivedCamera;
			if (myTransform != null && currentActivedCamera != null)
			{
				if (yAxisOnly)
				{
					Vector3 vector = new Vector3(currentActivedCamera.transform.position.x, myTransform.position.y, currentActivedCamera.transform.position.z);
					myTransform.LookAt(myTransform.position - vector);
				}
				else
				{
					myTransform.rotation = Quaternion.LookRotation(myTransform.position - currentActivedCamera.transform.position);
				}
			}
		}
	}
}
