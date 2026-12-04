using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace InputIcons
{
	internal class InputIconsDeviceManager
	{
		private readonly InputIconsManagerSO settings;

		private InputDevice currentInputDevice;

		private Gamepad firstConnectedGamepad;

		private static DateTime sceneLoadedTime;

		private static bool listeningForDeviceChange;

		public event Action<InputDevice> OnControlsChanged;

		public InputIconsDeviceManager(InputIconsManagerSO settings)
		{
			this.settings = settings;
		}

		public void Initialize()
		{
			UpdateFirstConnectedGamepadOnStartup();
			InputSystem.onDeviceChange += UpdateFirstConnectedGamepad;
			StartUpdatingIconsBehaviour();
		}

		public void Cleanup()
		{
			InputSystem.onDeviceChange -= UpdateFirstConnectedGamepad;
			StopUpdatingIconsBehaviour();
		}

		public InputDevice GetCurrentInputDevice()
		{
			return currentInputDevice;
		}

		public void SetCurrentInputDevice(InputDevice device)
		{
			if (device == null)
			{
				InputIconsLogger.Log("device is null");
				return;
			}
			currentInputDevice = device;
			InputIconsManagerSO.inputDeviceToChangeTo = device;
		}

		public bool CurrentInputDeviceIsKeyboard()
		{
			return DeviceIsKeyboardOrMouse(currentInputDevice);
		}

		public bool CurrentInputDeviceIsGamepad()
		{
			return DeviceIsGamepad(currentInputDevice);
		}

		public static bool DeviceIsGamepad(InputDevice device)
		{
			if (device is Gamepad)
			{
				return true;
			}
			if (device is Joystick && InputIconsManagerSO.Instance.showFallbackSpritesOnJoystick)
			{
				return true;
			}
			return false;
		}

		public static bool DeviceIsKeyboardOrMouse(InputDevice device)
		{
			if (device == null)
			{
				return false;
			}
			if (!(device is Keyboard))
			{
				return device is Mouse;
			}
			return true;
		}

		public void ShowDeviceIconsBasedOnSettings()
		{
			InputIconsUtility.DeviceType defaultStartDeviceType = settings.defaultStartDeviceType;
			if (defaultStartDeviceType == InputIconsUtility.DeviceType.Auto)
			{
				return;
			}
			if (Application.isPlaying)
			{
				switch (defaultStartDeviceType)
				{
				case InputIconsUtility.DeviceType.KeyboardAndMouse:
					InputIconsLogger.Log("show preferred device type ... keyboard and mouse");
					II_ShowDeviceIconsAfterDelay.Instance.ShowKeyboardIconsAfterDelay();
					break;
				case InputIconsUtility.DeviceType.Gamepad:
					InputIconsLogger.Log("show preferred device type ... gamepad");
					II_ShowDeviceIconsAfterDelay.Instance.ShowGamepadIconsAfterDelay();
					break;
				}
			}
			else
			{
				switch (defaultStartDeviceType)
				{
				case InputIconsUtility.DeviceType.KeyboardAndMouse:
					ShowKeyboardIconsIfKeyboardAvailable();
					break;
				case InputIconsUtility.DeviceType.Gamepad:
					ShowGamepadIconsIfGamepadAvailable();
					break;
				}
			}
		}

		public void ShowGamepadIconsIfGamepadAvailable()
		{
			if (Gamepad.current != null)
			{
				SetCurrentInputDevice(Gamepad.current);
				RefreshCurrentInputDeviceSprites();
			}
		}

		public void ShowKeyboardIconsIfKeyboardAvailable()
		{
			if (Keyboard.current != null)
			{
				SetCurrentInputDevice(Keyboard.current);
				RefreshCurrentInputDeviceSprites();
			}
		}

		public void RefreshCurrentInputDeviceSprites()
		{
			InputIconSetConfiguratorSO.UpdateCurrentIconSet(GetCurrentInputDevice());
			if (settings.automaticStyleSheetUpdatingEnabled)
			{
				settings.UpdateInputStyleData();
			}
			this.OnControlsChanged?.Invoke(GetCurrentInputDevice());
			InputIconsUtility.RefreshAllTMProUGUIObjects();
		}

		public void SetDeviceAndRefreshDisplayedIcons(InputDevice device)
		{
			if (device == null)
			{
				ShowDeviceIconsBasedOnSettings();
				return;
			}
			SetCurrentInputDevice(device);
			InputDevice inputDevice = GetCurrentInputDevice();
			if (DeviceIsGamepad(device) && settings.gamepadIconDisplaySetting == InputIconsManagerSO.GamepadIconDisplaySetting.FirstConnected && firstConnectedGamepad != null)
			{
				inputDevice = firstConnectedGamepad;
			}
			InputIconSetConfiguratorSO.UpdateCurrentIconSet(inputDevice);
			if (settings.automaticStyleSheetUpdatingEnabled)
			{
				settings.UpdateInputStyleData();
			}
			this.OnControlsChanged?.Invoke(inputDevice);
			InputIconsManagerSO.inputDeviceToChangeTo = inputDevice;
			InputIconsUtility.RefreshAllTMProUGUIObjects();
		}

		public void SetDeviceAndRefreshDisplayedIcons(InputIconSetConfiguratorSO.InputIconsDevice inputIconsDevice)
		{
			InputIconSetConfiguratorSO.SetCurrentIconSet(inputIconsDevice);
			UpdatePromptDisplayBehavioursManually();
			if (settings.automaticStyleSheetUpdatingEnabled)
			{
				settings.UpdateInputStyleData();
			}
			InputIconsUtility.RefreshAllTMProUGUIObjects();
			this.OnControlsChanged?.Invoke(GetCurrentInputDevice());
		}

		public void HandleControlsChanged(InputDevice inputDevice)
		{
			if (settings.autoShowAndHideCursor)
			{
				if (DeviceIsKeyboardOrMouse(inputDevice))
				{
					Cursor.visible = true;
				}
				else
				{
					Cursor.visible = false;
				}
			}
		}

		public void StartUpdatingIconsBehaviour()
		{
			if (!listeningForDeviceChange)
			{
				InputIconsLogger.Log("device manager listening for device changes");
				SceneManager.sceneLoaded += HandleSceneLoaded;
				InputSystem.onActionChange += HandleDeviceChange;
				listeningForDeviceChange = true;
			}
		}

		public void StopUpdatingIconsBehaviour()
		{
			SceneManager.sceneLoaded -= HandleSceneLoaded;
			InputSystem.onActionChange -= HandleDeviceChange;
			listeningForDeviceChange = false;
		}

		public void RequestDeviceDisplayChange(InputDevice device)
		{
			CancelRequestedDeviceDisplayChange();
			InputIconsManagerSO.inputDeviceToChangeTo = device;
			II_ShowDeviceIconsAfterDelay.Instance.ScheduleDeviceDisplayChange(device, settings.deviceChangeDelay);
		}

		public void CancelRequestedDeviceDisplayChange()
		{
			InputIconsManagerSO.inputDeviceToChangeTo = null;
			II_ShowDeviceIconsAfterDelay.Instance.CancelScheduledDeviceChange();
		}

		private void HandleSceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			if (Application.isPlaying)
			{
				sceneLoadedTime = DateTime.Now;
				CancelRequestedDeviceDisplayChange();
				SetDeviceAndRefreshDisplayedIcons(GetCurrentInputDevice());
			}
		}

		private void HandleDeviceChange(object obj, InputActionChange change)
		{
			if ((sceneLoadedTime != default(DateTime) && (DateTime.Now - sceneLoadedTime).TotalSeconds < (double)(settings.deviceChangeDelay + 0.2f)) || change != InputActionChange.ActionPerformed)
			{
				return;
			}
			InputDevice device = ((InputAction)obj).activeControl.device;
			if (device == null)
			{
				return;
			}
			if (device is Mouse mouse)
			{
				bool num = mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed;
				bool flag = mouse.delta.ReadValue().sqrMagnitude > 0.1f;
				if (!num && !flag)
				{
					return;
				}
			}
			if (obj is InputAction inputAction && DeviceIsGamepad(device))
			{
				try
				{
					Type type = inputAction.activeControl?.valueType;
					int num2;
					int num3;
					if (!(type == typeof(Vector2)) && !(inputAction.expectedControlType == "Vector2"))
					{
						num2 = ((inputAction.expectedControlType == "Stick") ? 1 : 0);
						if (num2 == 0)
						{
							num3 = ((type == typeof(float) || inputAction.expectedControlType == "Axis") ? 1 : 0);
							goto IL_0143;
						}
					}
					else
					{
						num2 = 1;
					}
					num3 = 0;
					goto IL_0143;
					IL_0143:
					bool flag2 = (byte)num3 != 0;
					if (num2 != 0)
					{
						if (inputAction.ReadValue<Vector2>().magnitude < settings.minGamepadStickMagnitudeForChange)
						{
							return;
						}
					}
					else if (flag2 && Mathf.Abs(inputAction.ReadValue<float>()) < settings.minGamepadStickMagnitudeForChange)
					{
						return;
					}
				}
				catch (Exception ex)
				{
					InputIconsLogger.Log("Error reading gamepad input value: " + ex.Message);
				}
			}
			InputDevice inputDevice = GetCurrentInputDevice();
			if (!device.ToString().Contains("VirtualMouse"))
			{
				if ((DeviceIsKeyboardOrMouse(inputDevice) && DeviceIsKeyboardOrMouse(device)) || inputDevice == device)
				{
					CancelRequestedDeviceDisplayChange();
					InputIconsManagerSO.inputDeviceToChangeTo = null;
				}
				else if (InputIconsManagerSO.inputDeviceToChangeTo != device && (!DeviceIsKeyboardOrMouse(InputIconsManagerSO.inputDeviceToChangeTo) || !DeviceIsKeyboardOrMouse(device)))
				{
					RequestDeviceDisplayChange(device);
				}
			}
		}

		private void UpdateFirstConnectedGamepadOnStartup()
		{
			foreach (Gamepad item in Gamepad.all)
			{
				if (item != null && firstConnectedGamepad == null)
				{
					firstConnectedGamepad = item;
					break;
				}
			}
		}

		private void UpdateFirstConnectedGamepad(InputDevice device, InputDeviceChange change)
		{
			if (change == InputDeviceChange.Added && DeviceIsGamepad(device))
			{
				if (firstConnectedGamepad == null)
				{
					firstConnectedGamepad = (Gamepad)device;
					InputIconsLogger.Log("First gamepad connected: " + firstConnectedGamepad.displayName);
				}
			}
			else
			{
				if (change != InputDeviceChange.Removed || device != firstConnectedGamepad)
				{
					return;
				}
				firstConnectedGamepad = null;
				foreach (Gamepad item in Gamepad.all)
				{
					if (item != null)
					{
						firstConnectedGamepad = item;
						break;
					}
				}
			}
		}

		public void UpdatePromptDisplayBehavioursManually()
		{
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				II_SpritePrompt[] componentsInChildren = gameObject.GetComponentsInChildren<II_SpritePrompt>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].UpdateDisplayedSprites(invokeEvent: false);
				}
				II_ImagePrompt[] componentsInChildren2 = gameObject.GetComponentsInChildren<II_ImagePrompt>();
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].UpdateDisplayedImages(invokeEvent: false);
				}
				II_TextPrompt[] componentsInChildren3 = gameObject.GetComponentsInChildren<II_TextPrompt>();
				for (int j = 0; j < componentsInChildren3.Length; j++)
				{
					componentsInChildren3[j].UpdateDisplayedSprites(invokeEvent: false);
				}
				II_LocalMultiplayerSpritePrompt[] componentsInChildren4 = gameObject.GetComponentsInChildren<II_LocalMultiplayerSpritePrompt>();
				for (int j = 0; j < componentsInChildren4.Length; j++)
				{
					componentsInChildren4[j].UpdateDisplayedSprites();
				}
				II_LocalMultiplayerImagePrompt[] componentsInChildren5 = gameObject.GetComponentsInChildren<II_LocalMultiplayerImagePrompt>();
				for (int j = 0; j < componentsInChildren5.Length; j++)
				{
					componentsInChildren5[j].UpdateDisplayedSprites();
				}
				II_CustomDeviceGraphicBehaviour[] componentsInChildren6 = gameObject.GetComponentsInChildren<II_CustomDeviceGraphicBehaviour>();
				for (int j = 0; j < componentsInChildren6.Length; j++)
				{
					componentsInChildren6[j].DisplayCurrentDeviceSprite();
				}
			}
		}
	}
}
