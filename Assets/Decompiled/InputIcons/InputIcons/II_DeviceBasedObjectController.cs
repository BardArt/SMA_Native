using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_DeviceBasedObjectController : MonoBehaviour
	{
		public enum DeviceType
		{
			KeyboardAndMouse,
			Gamepad,
			Mobile
		}

		public DeviceType showOnDeviceType;

		public GameObject objectToShow;

		private void OnEnable()
		{
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(ShowOrHide));
			ShowOrHide();
		}

		private void OnDisable()
		{
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(ShowOrHide));
		}

		private void ShowOrHide(InputDevice inputDevice)
		{
			ShowOrHide();
		}

		private void ShowOrHide()
		{
			if (showOnDeviceType switch
			{
				DeviceType.KeyboardAndMouse => InputIconsManagerSO.CurrentInputDeviceIsKeyboard(), 
				DeviceType.Gamepad => InputIconsManagerSO.CurrentInputDeviceIsGamepad(), 
				DeviceType.Mobile => false, 
				_ => false, 
			})
			{
				ShowObject();
			}
			else
			{
				HideObject();
			}
		}

		private void ShowObject()
		{
			if ((bool)objectToShow)
			{
				objectToShow.SetActive(value: true);
			}
		}

		private void HideObject()
		{
			if ((bool)objectToShow)
			{
				objectToShow.SetActive(value: false);
			}
		}
	}
}
