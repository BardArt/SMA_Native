using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_ShowDeviceIconsAfterDelay : MonoBehaviour
	{
		private static II_ShowDeviceIconsAfterDelay instance;

		private Coroutine deviceChangeCoroutine;

		private bool deviceChangeScheduled;

		public string deviceToDisplay;

		public static II_ShowDeviceIconsAfterDelay Instance
		{
			get
			{
				if (instance == null)
				{
					instance = Object.FindObjectOfType<II_ShowDeviceIconsAfterDelay>();
					if (instance == null)
					{
						GameObject obj = new GameObject("II_DeviceDisplayChanger");
						instance = obj.AddComponent<II_ShowDeviceIconsAfterDelay>();
						Object.DontDestroyOnLoad(obj);
					}
				}
				return instance;
			}
			set
			{
				instance = value;
			}
		}

		public void ScheduleDeviceDisplayChange(InputDevice newDevice, float delay)
		{
			if (!deviceChangeScheduled)
			{
				deviceChangeCoroutine = StartCoroutine(WaitAndShowDevice(newDevice, delay));
			}
		}

		public void CancelScheduledDeviceChange()
		{
			deviceChangeScheduled = false;
			if (deviceChangeCoroutine != null)
			{
				StopCoroutine(deviceChangeCoroutine);
			}
		}

		private IEnumerator WaitAndShowDevice(InputDevice device, float delay)
		{
			deviceChangeScheduled = true;
			deviceToDisplay = device.displayName;
			yield return new WaitForSecondsRealtime(delay);
			if (deviceChangeScheduled)
			{
				InputIconsManagerSO.SetDeviceAndRefreshDisplayedIcons(device);
			}
			deviceChangeScheduled = false;
		}

		public void ShowGamepadIconsAfterDelay()
		{
			StartCoroutine(WaitAndSwitchToGamepadIcons());
		}

		private IEnumerator WaitAndSwitchToGamepadIcons()
		{
			yield return new WaitForSecondsRealtime(0.1f);
			InputIconsManagerSO.ShowGamepadIconsIfGamepadAvailable();
		}

		public void ShowKeyboardIconsAfterDelay()
		{
			StartCoroutine(WaitAndSwitchToKeyboardIcons());
		}

		private IEnumerator WaitAndSwitchToKeyboardIcons()
		{
			yield return new WaitForSecondsRealtime(0.1f);
			InputIconsManagerSO.ShowKeyboardIconsIfKeyboardAvailable();
		}

		public void DestroyAfterDelay(float delay)
		{
			Object.Destroy(base.gameObject, delay);
		}
	}
}
