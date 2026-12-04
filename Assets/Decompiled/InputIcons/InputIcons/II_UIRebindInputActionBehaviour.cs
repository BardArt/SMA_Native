using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_UIRebindInputActionBehaviour : MonoBehaviour
	{
		public enum DisplayType
		{
			Sprites,
			Font
		}

		public delegate void OnRebindOperationCompleted(II_UIRebindInputActionBehaviour rebindBehaviour);

		[Tooltip("Reference to action that is to be rebound from the UI.")]
		[SerializeField]
		private InputActionReference m_Action;

		public int m_bindingIndex;

		[SerializeField]
		private InputIconsUtility.BindingType m_BindingType;

		[SerializeField]
		private InputIconsUtility.DeviceType m_RebindType;

		public int keyboardControlSchemeIndex;

		public int gamepadControlSchemeIndex;

		public DisplayType displayType;

		[SerializeField]
		public InputBindingComposite part;

		private string previousBinding;

		private static InputActionRebindingExtensions.RebindingOperation rebindOperation;

		public static OnRebindOperationCompleted onRebindOperationCompleted;

		public static UnityEvent<InputBinding> duplicateBindingFoundOnRebindOperation;

		public bool canBeRebound = true;

		public bool ignoreOtherButtons;

		[Header("UI Display - Action Text")]
		public TextMeshProUGUI actionNameDisplayText;

		[Header("UI Display - Binding Text")]
		public TextMeshProUGUI bindingNameDisplayText;

		[Header("UI Display - Buttons")]
		public GameObject rebindButtonObject;

		public GameObject resetButtonObject;

		[Header("UI Display - Listening Text")]
		public GameObject listeningForInputObject;

		[Header("UI Display - Key Already Used")]
		public GameObject keyAlreadyUsedObject;

		public string keyboardCancelKey = "<Keyboard>/escape";

		public string gamepadCancelKey = "<Gamepad>/start";

		private static InputDevice deviceToRebind;

		public InputActionReference actionReference
		{
			get
			{
				return m_Action;
			}
			set
			{
				m_Action = value;
				UpdateBindingDisplay();
			}
		}

		public InputIconsUtility.DeviceType deviceType
		{
			get
			{
				return m_RebindType;
			}
			set
			{
				m_RebindType = value;
				UpdateBindingDisplay();
			}
		}

		public InputIconsUtility.BindingType bindingType
		{
			get
			{
				return m_BindingType;
			}
			set
			{
				m_BindingType = value;
				UpdateBindingDisplay();
			}
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
			if (!ignoreOtherButtons)
			{
				onRebindOperationCompleted = (OnRebindOperationCompleted)Delegate.Combine(onRebindOperationCompleted, new OnRebindOperationCompleted(HandleAnyRebindOperationCompleted));
			}
			UpdateBehaviour();
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(HandleControlsChanged));
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateBehaviour));
		}

		private void OnDisable()
		{
			onRebindOperationCompleted = (OnRebindOperationCompleted)Delegate.Remove(onRebindOperationCompleted, new OnRebindOperationCompleted(HandleAnyRebindOperationCompleted));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(HandleControlsChanged));
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateBehaviour));
		}

		private void OnDestroy()
		{
		}

		public void HandleControlsChanged(InputDevice inputDevice)
		{
			UpdateBehaviour();
		}

		public void ButtonPressedStartRebind()
		{
			if (canBeRebound)
			{
				StartRebindProcess();
			}
		}

		public string GetBindingOverride()
		{
			return actionReference.action.bindings[GetMyBindingIndex()].overridePath;
		}

		public int GetMyBindingIndex()
		{
			string controlScheme = InputIconsUtility.GetActiveDeviceString();
			if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
			{
				controlScheme = InputIconsManagerSO.GetKeyboardControlSchemeName(0);
			}
			if (deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(0);
			}
			return InputIconsUtility.GetIndexOfBindingType(m_Action.action, bindingType, controlScheme, m_bindingIndex);
		}

		private void StartRebindProcess()
		{
			InputDevice currentInputDevice = InputIconsManagerSO.GetCurrentInputDevice();
			if ((deviceType != InputIconsUtility.DeviceType.KeyboardAndMouse || InputIconsManagerSO.DeviceIsKeyboardOrMouse(currentInputDevice)) && (deviceType != InputIconsUtility.DeviceType.Gamepad || currentInputDevice is Gamepad))
			{
				if (rebindOperation != null)
				{
					rebindOperation.Cancel();
				}
				ToggleGameObjectState(rebindButtonObject, newState: false);
				ToggleGameObjectState(resetButtonObject, newState: false);
				ToggleGameObjectState(listeningForInputObject, newState: true);
				m_Action.action.Disable();
				deviceToRebind = currentInputDevice;
				int index = GetMyBindingIndex();
				rebindOperation = m_Action.action.PerformInteractiveRebinding(index);
				previousBinding = m_Action.action.bindings[index].path;
				rebindOperation.WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta").OnMatchWaitForAnother(0.1f)
					.OnCancel(delegate
					{
						RebindCanceled();
					})
					.OnComplete(delegate
					{
						RebindCompleted(index);
					});
				if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(deviceToRebind))
				{
					rebindOperation.WithCancelingThrough(gamepadCancelKey);
				}
				else
				{
					rebindOperation.WithCancelingThrough(keyboardCancelKey);
				}
				rebindOperation.Start();
			}
		}

		private void RebindCanceled()
		{
			m_Action.action.Enable();
			rebindOperation.Dispose();
			rebindOperation = null;
			m_Action.action.Enable();
			ToggleGameObjectState(rebindButtonObject, newState: true);
			ToggleGameObjectState(resetButtonObject, newState: true);
			ToggleGameObjectState(listeningForInputObject, newState: false);
		}

		private void RebindCompleted(int bindingIndex)
		{
			bool flag = rebindOperation.canceled;
			if (!flag)
			{
				if (m_Action.action.bindings[bindingIndex].overridePath == keyboardCancelKey || m_Action.action.bindings[bindingIndex].overridePath == gamepadCancelKey)
				{
					flag = true;
				}
				if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(deviceToRebind))
				{
					if (m_Action.action.bindings[bindingIndex].overridePath.Contains("<Gamepad>"))
					{
						flag = true;
					}
				}
				else if (m_Action.action.bindings[bindingIndex].overridePath.Contains("<Keyboard>"))
				{
					flag = true;
				}
			}
			if (!flag && InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.CancelOverrideIfBindingAlreadyExists)
			{
				InputBinding inputBinding = CheckDuplicateBindings(m_Action, bindingIndex);
				if (inputBinding.path != "")
				{
					if (!DuplicateBindingIsSecondaryAndPrimaryAvailable(inputBinding))
					{
						InputIconsLogger.Log("Duplicate binding: " + inputBinding.action.ToString() + " " + inputBinding.effectivePath);
						flag = true;
						duplicateBindingFoundOnRebindOperation?.Invoke(inputBinding);
						if ((bool)keyAlreadyUsedObject)
						{
							keyAlreadyUsedObject.SetActive(value: true);
						}
						StartCoroutine(DisableAlreadyUsedObject());
					}
					else
					{
						InputIconsLogger.Log("duplicate binding is secondary and primary is available. Accept rebind: " + inputBinding.action.ToString() + " " + inputBinding.effectivePath);
					}
				}
			}
			if (flag)
			{
				m_Action.action.ApplyBindingOverride(bindingIndex, previousBinding);
				RebindCanceled();
				return;
			}
			for (int i = 0; i < m_Action.action.bindings.Count; i++)
			{
				m_Action.action.GetBindingDisplayString(i, out var _, out var _);
			}
			InputIconsManagerSO.SaveUserBindings();
			rebindOperation.Dispose();
			rebindOperation = null;
			m_Action.action.Enable();
			onRebindOperationCompleted?.Invoke(this);
			InputIconsManagerSO.HandleInputBindingsChanged();
			ToggleGameObjectState(rebindButtonObject, newState: true);
			ToggleGameObjectState(resetButtonObject, newState: true);
			ToggleGameObjectState(listeningForInputObject, newState: false);
		}

		private IEnumerator DisableAlreadyUsedObject()
		{
			yield return new WaitForSecondsRealtime(0.7f);
			if ((bool)keyAlreadyUsedObject)
			{
				keyAlreadyUsedObject.SetActive(value: false);
			}
		}

		private InputBinding CheckDuplicateBindings(InputAction action, int bindingIndex)
		{
			if (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound)
			{
				InputBinding result = CheckDuplicateBindings(action.actionMap, action, bindingIndex);
				if (result.path != "")
				{
					return result;
				}
			}
			else
			{
				foreach (InputActionMap actionMap in action.actionMap.asset.actionMaps)
				{
					InputBinding result2 = CheckDuplicateBindings(actionMap, action, bindingIndex);
					if (result2.path != "")
					{
						return result2;
					}
				}
			}
			return new InputBinding("");
		}

		private InputBinding CheckDuplicateBindings(InputActionMap actionMap, InputAction action, int bindingIndex)
		{
			InputBinding inputBinding = action.bindings[bindingIndex];
			foreach (InputBinding binding in actionMap.bindings)
			{
				if ((!(binding == inputBinding) || (binding.isPartOfComposite && (!(binding.action == inputBinding.action) || !(binding.id == inputBinding.id)))) && !(inputBinding.effectivePath == "") && binding.effectivePath == inputBinding.effectivePath)
				{
					return binding;
				}
			}
			return new InputBinding("");
		}

		public bool DuplicateBindingIsSecondaryAndPrimaryAvailable(InputBinding duplicateBinding)
		{
			InputAction actionOfBinding = GetActionOfBinding(duplicateBinding);
			for (int i = 0; i < actionOfBinding.bindings.Count; i++)
			{
				if (actionOfBinding.bindings[i].groups == duplicateBinding.groups)
				{
					if (actionOfBinding.bindings[i].id == duplicateBinding.id)
					{
						return false;
					}
					if (actionOfBinding.bindings[i].effectivePath != "")
					{
						return true;
					}
				}
			}
			return false;
		}

		public InputAction GetActionOfBinding(InputBinding inputBinding)
		{
			if (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound)
			{
				foreach (InputAction action in m_Action.action.actionMap.actions)
				{
					foreach (InputBinding binding in action.bindings)
					{
						if (binding == inputBinding)
						{
							return action;
						}
					}
				}
			}
			else
			{
				foreach (InputActionMap actionMap in m_Action.action.actionMap.asset.actionMaps)
				{
					foreach (InputAction action2 in actionMap.actions)
					{
						foreach (InputBinding binding2 in action2.bindings)
						{
							if (binding2 == inputBinding)
							{
								return action2;
							}
						}
					}
				}
			}
			return null;
		}

		public void HandleAnyRebindOperationCompleted(II_UIRebindInputActionBehaviour rebindBehaviour)
		{
			if (ignoreOtherButtons || InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.AlwaysApplyAndKeepOtherBindings || !canBeRebound || rebindBehaviour == this || (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound && rebindBehaviour.actionReference.action.actionMap != m_Action.action.actionMap) || (rebindBehaviour.actionReference.action == m_Action.action && (!InputIconsUtility.ActionIsComposite(rebindBehaviour.actionReference.action) || rebindBehaviour.m_BindingType == m_BindingType)) || rebindBehaviour.deviceType != deviceType)
			{
				return;
			}
			string controlScheme = ((m_RebindType != InputIconsUtility.DeviceType.KeyboardAndMouse && !InputIconsManagerSO.CurrentInputDeviceIsKeyboard()) ? InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndex) : InputIconsManagerSO.GetKeyboardControlSchemeName(keyboardControlSchemeIndex));
			List<InputBinding> bindings = InputIconsUtility.GetBindings(rebindBehaviour.actionReference, rebindBehaviour.bindingType, controlScheme);
			List<InputBinding> bindings2 = InputIconsUtility.GetBindings(m_Action, m_BindingType, controlScheme);
			for (int i = 0; i < bindings.Count; i++)
			{
				for (int j = 0; j < bindings2.Count; j++)
				{
					if (bindings[i].effectivePath == bindings2[j].effectivePath && bindings[i].id != bindings2[j].id)
					{
						int indexOfInputBinding = InputIconsUtility.GetIndexOfInputBinding(m_Action.action, bindings2[j]);
						m_Action.action.ApplyBindingOverride(indexOfInputBinding, "");
						InputIconsManagerSO.SaveUserBindings();
					}
				}
			}
		}

		public void ButtonPressedResetBinding()
		{
			ResetBinding();
		}

		public void ResetBinding()
		{
			m_Action.action.RemoveAllBindingOverrides();
			onRebindOperationCompleted?.Invoke(this);
			InputIconsManagerSO.HandleInputBindingsChanged();
			InputIconsManagerSO.SaveUserBindings();
		}

		public void UpdateBindingDisplay()
		{
			if (m_Action == null || m_Action.action == null)
			{
				return;
			}
			string text = m_Action.action.actionMap.name + "/" + m_Action.action.name;
			if (InputIconsUtility.ActionIsComposite(m_Action.action))
			{
				text = text + "/" + bindingType.ToString().ToLower();
			}
			bool flag = false;
			if (deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				flag = true;
			}
			if (displayType == DisplayType.Sprites)
			{
				InputIconsUtility.InputStyleData inputStyleData = ((deviceType != InputIconsUtility.DeviceType.Auto) ? InputIconsManagerSO.GetInputStyleDataSpecific(text, flag, m_bindingIndex) : InputIconsManagerSO.GetInputStyleData(text, m_bindingIndex));
				string text2 = "";
				if (inputStyleData != null)
				{
					text2 = inputStyleData.inputStyleString_singleInput;
				}
				bindingNameDisplayText.SetText(text2);
			}
			else if (displayType == DisplayType.Font)
			{
				if (deviceType == InputIconsUtility.DeviceType.Auto && !InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice()))
				{
					flag = true;
				}
				string fontDisplaySingleInputDeviceSpecific = InputIconsUtility.GetFontDisplaySingleInputDeviceSpecific(text, flag, m_bindingIndex);
				fontDisplaySingleInputDeviceSpecific = Regex.Unescape(fontDisplaySingleInputDeviceSpecific);
				bindingNameDisplayText.text = fontDisplaySingleInputDeviceSpecific;
			}
		}

		public void UpdateBehaviour()
		{
			UpdateBindingDisplay();
			rebindButtonObject.GetComponent<Button>().interactable = canBeRebound;
		}

		private void ToggleGameObjectState(GameObject targetGameObject, bool newState)
		{
			if ((bool)targetGameObject)
			{
				targetGameObject.SetActive(newState);
			}
		}

		public int GetNumberOfAvailableBindings()
		{
			string controlScheme = InputIconsManagerSO.GetKeyboardControlSchemeName(keyboardControlSchemeIndex);
			if (deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndex);
			}
			if (deviceType == InputIconsUtility.DeviceType.Auto && !InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice()))
			{
				controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndex);
			}
			InputIconsUtility.CompositeType compositeType = InputIconsUtility.CompositeType.NonComposite;
			if (InputIconsUtility.ActionIsComposite(m_Action))
			{
				compositeType = InputIconsUtility.CompositeType.Composite;
			}
			return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(m_Action, compositeType, m_BindingType, controlScheme).Count - 1;
		}

		public void OnValidate()
		{
			int numberOfAvailableBindings = GetNumberOfAvailableBindings();
			if (m_bindingIndex > numberOfAvailableBindings)
			{
				m_bindingIndex = numberOfAvailableBindings;
				UpdateBindingDisplay();
			}
			if (m_bindingIndex < 0)
			{
				m_bindingIndex = 0;
				UpdateBindingDisplay();
			}
		}
	}
}
