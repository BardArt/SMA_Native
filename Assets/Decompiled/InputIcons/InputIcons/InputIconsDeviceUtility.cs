using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;

namespace InputIcons
{
	public class InputIconsDeviceUtility
	{
		private readonly InputIconsBindingResolver bindingResolver;

		public InputIconsDeviceUtility(InputIconsBindingResolver bindingResolver = null)
		{
			this.bindingResolver = bindingResolver ?? new InputIconsBindingResolver();
		}

		public string GetActiveDeviceString()
		{
			if (InputIconsManagerSO.GetCurrentInputDevice() is Gamepad)
			{
				return InputIconsManagerSO.GetGamepadControlSchemeName(0);
			}
			return InputIconsManagerSO.GetKeyboardControlSchemeName(0);
		}

		public bool IsCurrentDeviceKeyboardOrMouse()
		{
			return InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice());
		}

		public bool IsCurrentDeviceGamepad()
		{
			return InputIconsManagerSO.GetCurrentInputDevice() is Gamepad;
		}

		public string GetCurrentDeviceDisplayName()
		{
			return InputIconsManagerSO.GetCurrentInputDevice()?.displayName ?? "Unknown Device";
		}

		public InputIconsUtility.DeviceType GetCurrentDeviceType()
		{
			if (IsCurrentDeviceGamepad())
			{
				return InputIconsUtility.DeviceType.Gamepad;
			}
			if (IsCurrentDeviceKeyboardOrMouse())
			{
				return InputIconsUtility.DeviceType.KeyboardAndMouse;
			}
			return InputIconsUtility.DeviceType.Auto;
		}

		public static InputIconSetConfiguratorSO.InputIconsDevice GetInputIconsDeviceByInputDevice(InputDevice device)
		{
			if (InputIconsDeviceManager.DeviceIsKeyboardOrMouse(device))
			{
				return InputIconSetConfiguratorSO.InputIconsDevice.Keyboard;
			}
			if (InputIconsDeviceManager.DeviceIsGamepad(device))
			{
				if (device is XInputController)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.XBox;
				}
				if (device is DualShock3GamepadHID)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS3;
				}
				if (device is DualShock4GamepadHID)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS4;
				}
				if (device is DualSenseGamepadHID)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS5;
				}
				if (device is SwitchProControllerHID)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.Switch;
				}
				if (device is DualShockGamepad)
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS4;
				}
				if (device.name.Contains("DualShock3"))
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS3;
				}
				if (device.name.Contains("DualShock4"))
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS4;
				}
				if (device.name.Contains("DualSense"))
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.PS5;
				}
				if (device.name.Contains("ProController"))
				{
					return InputIconSetConfiguratorSO.InputIconsDevice.Switch;
				}
				return InputIconSetConfiguratorSO.InputIconsDevice.Fallback;
			}
			return InputIconSetConfiguratorSO.InputIconsDevice.Keyboard;
		}

		public int GetNumberOfBindings(InputAction action)
		{
			return action?.bindings.Count ?? 0;
		}

		public int GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(InputAction action, string controlSchemeName)
		{
			return bindingResolver.GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(action, controlSchemeName);
		}

		public int GetNumberOfBindingsForDeviceType(InputAction action, InputIconsUtility.DeviceType deviceType)
		{
			if (action == null)
			{
				return 0;
			}
			int num = 0;
			foreach (InputBinding binding in action.bindings)
			{
				switch (deviceType)
				{
				case InputIconsUtility.DeviceType.KeyboardAndMouse:
					if (InputIconsManagerSO.InputBindingContainsKeyboardControlSchemes(binding))
					{
						num++;
					}
					break;
				case InputIconsUtility.DeviceType.Gamepad:
					if (InputIconsManagerSO.InputBindingContainsGamepadControlSchemes(binding))
					{
						num++;
					}
					break;
				}
			}
			return num;
		}

		public List<InputBinding> GetBindings(InputAction action, InputIconsUtility.BindingType bindingType, string controlScheme)
		{
			List<InputBinding> list = new List<InputBinding>();
			if (action == null)
			{
				return list;
			}
			List<int> indexesOfBindingType = bindingResolver.GetIndexesOfBindingType(action, bindingType, controlScheme);
			for (int i = 0; i < indexesOfBindingType.Count; i++)
			{
				list.Add(action.bindings[indexesOfBindingType[i]]);
			}
			return list;
		}

		public List<InputBinding> GetBindingsForControlScheme(InputAction action, string controlScheme)
		{
			List<InputBinding> list = new List<InputBinding>();
			if (action == null)
			{
				return list;
			}
			foreach (InputBinding binding in action.bindings)
			{
				if (bindingResolver.BindingGroupContainsControlScheme(binding.groups, controlScheme))
				{
					list.Add(binding);
				}
			}
			return list;
		}

		public List<InputBinding> GetBindingsForCurrentDevice(InputAction action)
		{
			string activeDeviceString = GetActiveDeviceString();
			return GetBindingsForControlScheme(action, activeDeviceString);
		}

		public int GetIndexOfInputBinding(InputAction action, InputBinding binding)
		{
			if (action == null)
			{
				return -1;
			}
			string activeDeviceString = GetActiveDeviceString();
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (bindingResolver.BindingGroupContainsControlScheme(action.bindings[i].groups, activeDeviceString) && action.bindings[i].id == binding.id)
				{
					return i;
				}
			}
			return -1;
		}

		public InputBinding? GetBindingAtIndex(InputAction action, int index)
		{
			if (action == null || index < 0 || index >= action.bindings.Count)
			{
				return null;
			}
			return action.bindings[index];
		}

		public bool ActionHasBindingsForDeviceType(InputAction action, InputIconsUtility.DeviceType deviceType)
		{
			if (action == null)
			{
				return false;
			}
			foreach (InputBinding binding in action.bindings)
			{
				switch (deviceType)
				{
				case InputIconsUtility.DeviceType.KeyboardAndMouse:
					if (InputIconsManagerSO.InputBindingContainsKeyboardControlSchemes(binding))
					{
						return true;
					}
					break;
				case InputIconsUtility.DeviceType.Gamepad:
					if (InputIconsManagerSO.InputBindingContainsGamepadControlSchemes(binding))
					{
						return true;
					}
					break;
				}
			}
			return false;
		}

		public bool ActionHasBindingsForCurrentDevice(InputAction action)
		{
			InputIconsUtility.DeviceType currentDeviceType = GetCurrentDeviceType();
			return ActionHasBindingsForDeviceType(action, currentDeviceType);
		}

		public List<InputIconsUtility.DeviceType> GetSupportedDeviceTypesForAction(InputAction action)
		{
			List<InputIconsUtility.DeviceType> list = new List<InputIconsUtility.DeviceType>();
			if (ActionHasBindingsForDeviceType(action, InputIconsUtility.DeviceType.KeyboardAndMouse))
			{
				list.Add(InputIconsUtility.DeviceType.KeyboardAndMouse);
			}
			if (ActionHasBindingsForDeviceType(action, InputIconsUtility.DeviceType.Gamepad))
			{
				list.Add(InputIconsUtility.DeviceType.Gamepad);
			}
			return list;
		}

		public Dictionary<string, object> AnalyzeAction(InputAction action)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (action == null)
			{
				dictionary["Error"] = "Action is null";
				return dictionary;
			}
			dictionary["ActionName"] = action.name;
			dictionary["ActionMap"] = action.actionMap?.name ?? "None";
			dictionary["TotalBindings"] = GetNumberOfBindings(action);
			dictionary["IsComposite"] = bindingResolver.ActionIsComposite(action);
			dictionary["SupportedDeviceTypes"] = GetSupportedDeviceTypesForAction(action);
			dictionary["KeyboardBindings"] = GetNumberOfBindingsForDeviceType(action, InputIconsUtility.DeviceType.KeyboardAndMouse);
			dictionary["GamepadBindings"] = GetNumberOfBindingsForDeviceType(action, InputIconsUtility.DeviceType.Gamepad);
			dictionary["HasBindingsForCurrentDevice"] = ActionHasBindingsForCurrentDevice(action);
			dictionary["CurrentDeviceType"] = GetCurrentDeviceType().ToString();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (InputBinding binding in action.bindings)
			{
				if (string.IsNullOrEmpty(binding.groups))
				{
					continue;
				}
				string[] array = binding.groups.Split(';');
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text.Trim()))
					{
						hashSet.Add(text.Trim());
					}
				}
			}
			dictionary["ControlSchemes"] = new List<string>(hashSet);
			return dictionary;
		}

		public string GetActionSummary(InputAction action)
		{
			Dictionary<string, object> dictionary = AnalyzeAction(action);
			if (dictionary.ContainsKey("Error"))
			{
				return dictionary["Error"].ToString();
			}
			return string.Concat(string.Concat(string.Concat(string.Concat(string.Format("Action: {0} ", dictionary["ActionName"]) + string.Format("(Map: {0}) ", dictionary["ActionMap"]), string.Format("- {0} bindings ", dictionary["TotalBindings"])), string.Format("(KB: {0}, GP: {1}) ", dictionary["KeyboardBindings"], dictionary["GamepadBindings"])), string.Format("- Composite: {0} ", dictionary["IsComposite"])), string.Format("- Current Device Support: {0}", dictionary["HasBindingsForCurrentDevice"]));
		}

		public List<Dictionary<string, object>> GetConnectedDevicesInfo()
		{
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (InputDevice device in InputSystem.devices)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["Name"] = device.name;
				dictionary["DisplayName"] = device.displayName;
				dictionary["DeviceType"] = device.GetType().Name;
				dictionary["IsGamepad"] = device is Gamepad;
				dictionary["IsKeyboard"] = device is Keyboard;
				dictionary["IsMouse"] = device is Mouse;
				dictionary["Enabled"] = device.enabled;
				dictionary["DeviceId"] = device.deviceId;
				list.Add(dictionary);
			}
			return list;
		}

		public void LogConnectedDevicesInfo()
		{
			List<Dictionary<string, object>> connectedDevicesInfo = GetConnectedDevicesInfo();
			InputIconsLogger.Log($"Connected Input Devices ({connectedDevicesInfo.Count}):");
			foreach (Dictionary<string, object> item in connectedDevicesInfo)
			{
				InputIconsLogger.Log(string.Format("  {0} ({1}) - ", item["DisplayName"], item["DeviceType"]) + string.Format("Enabled: {0}, ID: {1}", item["Enabled"], item["DeviceId"]));
			}
		}

		public List<string> ValidateAction(InputAction action)
		{
			List<string> list = new List<string>();
			if (action == null)
			{
				list.Add("Action is null");
				return list;
			}
			if (string.IsNullOrEmpty(action.name))
			{
				list.Add("Action name is empty");
			}
			if (action.actionMap == null)
			{
				list.Add("Action is not part of an action map");
			}
			if (GetNumberOfBindings(action) == 0)
			{
				list.Add("Action has no bindings");
			}
			bool num = ActionHasBindingsForDeviceType(action, InputIconsUtility.DeviceType.KeyboardAndMouse);
			bool flag = ActionHasBindingsForDeviceType(action, InputIconsUtility.DeviceType.Gamepad);
			if (!num && !flag)
			{
				list.Add("Action has no bindings for any supported device type");
			}
			foreach (InputBinding binding in action.bindings)
			{
				if (string.IsNullOrEmpty(binding.groups))
				{
					list.Add("Binding '" + binding.path + "' has no control scheme assigned");
				}
			}
			return list;
		}

		public void LogActionValidation(InputAction action)
		{
			List<string> list = ValidateAction(action);
			if (list.Count == 0)
			{
				InputIconsLogger.Log("Action '" + action?.name + "' validation: PASSED");
				return;
			}
			InputIconsLogger.LogWarning("Action '" + action?.name + "' validation issues:");
			foreach (string item in list)
			{
				InputIconsLogger.LogWarning("  - " + item);
			}
		}

		public bool ValidateDependencies()
		{
			if (bindingResolver == null)
			{
				InputIconsLogger.LogError("InputIconsDeviceUtility: bindingResolver is null");
				return false;
			}
			return true;
		}
	}
}
