using UnityEngine;

namespace PixelCrushers.DialogueSystem.Examples
{
	[AddComponentMenu("Dialogue System/Actor/Always Face Camera")]
	public class AlwaysFaceCamera : MonoBehaviour
	{
		public bool yAxisOnly;

		private Transform myTransform;

		private void Awake()
		{
			myTransform = base.transform;
		}

		private void Update()
		{
			if (myTransform != null && Camera.main != null)
			{
				if (yAxisOnly)
				{
					myTransform.LookAt(new Vector3(Camera.main.transform.position.x, myTransform.position.y, Camera.main.transform.position.z));
				}
				else
				{
					myTransform.LookAt(Camera.main.transform);
				}
			}
		}
	}
}
