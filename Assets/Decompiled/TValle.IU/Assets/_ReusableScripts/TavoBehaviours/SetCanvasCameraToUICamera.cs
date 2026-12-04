using System;
using UnityEngine;

namespace Assets._ReusableScripts.TavoBehaviours
{
	[RequireComponent(typeof(Canvas))]
	public class SetCanvasCameraToUICamera : MonoBehaviour
	{
		public const string UiCameraTag = "UICamera";

		private void Start()
		{
			Canvas component = GetComponent<Canvas>();
			Camera main = Camera.main;
			if (main == null)
			{
				throw new ArgumentNullException("mainCamera", "mainCamera null reference.");
			}
			component.worldCamera = main;
		}
	}
}
