using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;

namespace InputIcons
{
	[CreateAssetMenu(fileName = "Input Icon Set Configurator", menuName = "Input Icons/InputIconSetConfigurator", order = 503)]
	public class InputIconSetConfiguratorSO : ScriptableObject
	{
		public delegate void OnIconSetUpdated();

		public enum InputIconsDevice
		{
			Keyboard,
			PS3,
			PS4,
			PS5,
			Switch,
			XBox,
			Fallback,
			Mobile
		}

		[Serializable]
		public struct DeviceSet
		{
			public string deviceRawPath;

			public InputIconSetBasicSO iconSetSO;
		}

		[Serializable]
		public struct DisconnectedSettings
		{
			public string disconnectedDisplayName;

			public Color disconnectedDisplayColor;
		}

		public bool isActualManager = true;

		private static InputIconSetConfiguratorSO instance;

		private static InputIconSetBasicSO currentIconSet;

		public static OnIconSetUpdated onIconSetUpdated;

		public InputIconSetBasicSO keyboardIconSet;

		public InputIconSetBasicSO ps3IconSet;

		public InputIconSetBasicSO ps4IconSet;

		public InputIconSetBasicSO ps5IconSet;

		public InputIconSetBasicSO switchIconSet;

		public InputIconSetBasicSO xBoxIconSet;

		public InputIconSetBasicSO mobileIconSet;

		private InputIconSetBasicSO last_ps3IconSet;

		private InputIconSetBasicSO last_ps4IconSet;

		private InputIconSetBasicSO last_ps5IconSet;

		private InputIconSetBasicSO last_switchIconSet;

		private InputIconSetBasicSO last_xBoxIconSet;

		private InputIconSetBasicSO last_overwriteIconSet;

		private InputIconSetBasicSO last_fallbackIconSet;

		public InputIconSetBasicSO overwriteIconSet;

		public InputIconSetBasicSO fallbackGamepadIconSet;

		private InputIconSetBasicSO lastUsedGamepadIconSet;

		public DisconnectedSettings disconnectedDeviceSettings;

		public static InputIconSetConfiguratorSO Instance
		{
			get
			{
				if (instance != null)
				{
					return instance;
				}
				InputIconSetConfiguratorSO[] array = Resources.LoadAll<InputIconSetConfiguratorSO>("InputIcons");
				instance = array.FirstOrDefault((InputIconSetConfiguratorSO c) => c.isActualManager);
				if (instance != null)
				{
					return instance;
				}
				instance = FindAllConfigurators().FirstOrDefault((InputIconSetConfiguratorSO c) => c.isActualManager);
				if (instance != null)
				{
					Debug.LogWarning("InputIconSetConfigurator with isActualManager found outside Resources/InputIcons/ folder. Please move it to a Resources folder.");
					return instance;
				}
				if (array.Length != 0)
				{
					instance = array[0];
					if (instance != null)
					{
						instance.isActualManager = true;
					}
					return instance;
				}
				Debug.LogWarning("No InputIconSetConfigurator found.");
				return null;
			}
			set
			{
				instance = value;
			}
		}

		private static InputIconSetConfiguratorSO[] FindAllConfigurators()
		{
			return new InputIconSetConfiguratorSO[0];
		}

		public InputIconSetBasicSO GetGuessedNewlyAssignedGamepadIconSet()
		{
			if (last_ps3IconSet != ps3IconSet)
			{
				return ps3IconSet;
			}
			if (last_ps4IconSet != ps4IconSet)
			{
				return ps4IconSet;
			}
			if (last_ps5IconSet != ps5IconSet)
			{
				return ps5IconSet;
			}
			if (last_switchIconSet != switchIconSet)
			{
				return switchIconSet;
			}
			if (last_xBoxIconSet != xBoxIconSet)
			{
				return xBoxIconSet;
			}
			if (last_overwriteIconSet != overwriteIconSet)
			{
				return overwriteIconSet;
			}
			if (last_fallbackIconSet != fallbackGamepadIconSet)
			{
				return fallbackGamepadIconSet;
			}
			return null;
		}

		public void RememberAssignedGamepadIconSets()
		{
			last_ps3IconSet = ps3IconSet;
			last_ps4IconSet = ps4IconSet;
			last_ps5IconSet = ps5IconSet;
			last_switchIconSet = switchIconSet;
			last_xBoxIconSet = xBoxIconSet;
			last_overwriteIconSet = overwriteIconSet;
			last_fallbackIconSet = fallbackGamepadIconSet;
		}

		private void Awake()
		{
			if (isActualManager)
			{
				Instance = this;
			}
		}

		private void OnEnable()
		{
			if (isActualManager)
			{
				Instance = this;
			}
		}

		public static void UpdateCurrentIconSet(InputDevice device)
		{
			currentIconSet = GetIconSet(device);
			SetCurrentIconSet(currentIconSet);
			onIconSetUpdated?.Invoke();
		}

		public static void SetCurrentIconSet(InputIconsDevice iconSet)
		{
			if (iconSet == InputIconsDevice.Keyboard)
			{
				currentIconSet = Instance.keyboardIconSet;
			}
			if (iconSet == InputIconsDevice.PS3)
			{
				currentIconSet = Instance.ps3IconSet;
			}
			if (iconSet == InputIconsDevice.PS4)
			{
				currentIconSet = Instance.ps4IconSet;
			}
			if (iconSet == InputIconsDevice.PS5)
			{
				currentIconSet = Instance.ps5IconSet;
			}
			if (iconSet == InputIconsDevice.Switch)
			{
				currentIconSet = Instance.switchIconSet;
			}
			if (iconSet == InputIconsDevice.XBox)
			{
				currentIconSet = Instance.xBoxIconSet;
			}
			if (iconSet == InputIconsDevice.Fallback)
			{
				currentIconSet = Instance.fallbackGamepadIconSet;
			}
			if (iconSet == InputIconsDevice.Mobile)
			{
				currentIconSet = Instance.mobileIconSet;
			}
			if (currentIconSet != Instance.keyboardIconSet)
			{
				Instance.lastUsedGamepadIconSet = currentIconSet;
			}
		}

		public static void SetCurrentIconSet(InputIconSetBasicSO iconSet)
		{
			if (!(iconSet == null))
			{
				currentIconSet = iconSet;
				if (iconSet.GetType() == typeof(InputIconSetGamepadSO))
				{
					Instance.lastUsedGamepadIconSet = iconSet;
				}
			}
		}

		public static InputIconSetBasicSO GetCurrentIconSet()
		{
			if (currentIconSet == null)
			{
				UpdateCurrentIconSet(InputIconsManagerSO.GetCurrentInputDevice());
			}
			return currentIconSet;
		}

		public static InputIconSetBasicSO GetIconSetOfDeviceID(int deviceID = 0)
		{
			InputDevice inputDevice = InputSystem.devices[deviceID];
			if (inputDevice == null)
			{
				return null;
			}
			return GetIconSet(inputDevice);
		}

		public static InputIconSetBasicSO GetLastUsedGamepadIconSet()
		{
			if (Instance.lastUsedGamepadIconSet == null)
			{
				return Instance.fallbackGamepadIconSet;
			}
			return Instance.lastUsedGamepadIconSet;
		}

		public static List<InputIconSetBasicSO> GetAllIconSetsOnConfigurator()
		{
			List<InputIconSetBasicSO> list = new List<InputIconSetBasicSO>();
			InputIconSetConfiguratorSO inputIconSetConfiguratorSO = Instance;
			if ((bool)inputIconSetConfiguratorSO)
			{
				list.Add(inputIconSetConfiguratorSO.keyboardIconSet);
				list.Add(inputIconSetConfiguratorSO.ps3IconSet);
				list.Add(inputIconSetConfiguratorSO.ps4IconSet);
				list.Add(inputIconSetConfiguratorSO.ps5IconSet);
				list.Add(inputIconSetConfiguratorSO.switchIconSet);
				list.Add(inputIconSetConfiguratorSO.xBoxIconSet);
				list.Add(inputIconSetConfiguratorSO.mobileIconSet);
				list.Add(inputIconSetConfiguratorSO.overwriteIconSet);
				list.Add(inputIconSetConfiguratorSO.fallbackGamepadIconSet);
			}
			return list;
		}

		public static InputIconSetBasicSO GetIconSet(InputDevice device)
		{
			if (Instance == null)
			{
				return null;
			}
			if (device == null)
			{
				return Instance.keyboardIconSet;
			}
			if (InputIconsDeviceManager.DeviceIsKeyboardOrMouse(device))
			{
				return Instance.keyboardIconSet;
			}
			if (InputIconsDeviceManager.DeviceIsGamepad(device))
			{
				if (Instance.overwriteIconSet != null)
				{
					return Instance.overwriteIconSet;
				}
				if (device is XInputController)
				{
					return Instance.xBoxIconSet;
				}
				if (device is DualShock3GamepadHID)
				{
					return Instance.ps3IconSet;
				}
				if (device is DualShock4GamepadHID)
				{
					return Instance.ps4IconSet;
				}
				if (device is DualSenseGamepadHID)
				{
					return Instance.ps5IconSet;
				}
				if (device is SwitchProControllerHID)
				{
					return Instance.switchIconSet;
				}
				if (device is DualShockGamepad)
				{
					return Instance.ps4IconSet;
				}
				if (device.name.Contains("DualShock3"))
				{
					return Instance.ps3IconSet;
				}
				if (device.name.Contains("DualShock4"))
				{
					return Instance.ps4IconSet;
				}
				if (device.name.Contains("DualSense"))
				{
					return Instance.ps5IconSet;
				}
				if (device.name.Contains("ProController"))
				{
					return Instance.switchIconSet;
				}
				return Instance.fallbackGamepadIconSet;
			}
			return Instance.keyboardIconSet;
		}

		public static InputIconSetBasicSO GetIconSet(string iconSetName)
		{
			List<InputIconSetBasicSO> allIconSetsOnConfigurator = GetAllIconSetsOnConfigurator();
			for (int i = 0; i < allIconSetsOnConfigurator.Count; i++)
			{
				if (!(allIconSetsOnConfigurator[i] == null) && allIconSetsOnConfigurator[i].iconSetName == iconSetName)
				{
					return allIconSetsOnConfigurator[i];
				}
			}
			InputIconsLogger.LogWarning("Icon Set not found: " + iconSetName);
			return null;
		}

		public static string GetCurrentDeviceName()
		{
			return GetCurrentIconSet().iconSetName;
		}

		public static Color GetCurrentDeviceColor()
		{
			return GetCurrentIconSet().deviceDisplayColor;
		}

		public static string GetDisconnectedName()
		{
			return Instance.disconnectedDeviceSettings.disconnectedDisplayName;
		}

		public static Color GetDisconnectedColor()
		{
			return Instance.disconnectedDeviceSettings.disconnectedDisplayColor;
		}

		public int RestoreBackupIconSets(bool renameOriginalSets = true)
		{
			return 0;
		}
	}
}
