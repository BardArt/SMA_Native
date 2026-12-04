using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_UIRebindMultipleBindingsBehaviour : MonoBehaviour
	{
		public delegate void OnRebindOperationCompleted(II_UIRebindMultipleBindingsBehaviour rebindBehaviour);

		[Header("Multi-Binding Configuration")]
		public II_MultiBindingRebindData rebindData;

		private int currentRebindingIndex = -1;

		private bool isRebinding;

		private InputActionRebindingExtensions.RebindingOperation rebindOperation;

		private static InputDevice deviceToRebind;

		private List<string> previousBindings = new List<string>();

		public static OnRebindOperationCompleted onRebindOperationCompleted;

		private void OnEnable()
		{
			if (rebindData != null)
			{
				if (!rebindData.ignoreOtherButtons)
				{
					onRebindOperationCompleted = (OnRebindOperationCompleted)Delegate.Combine(onRebindOperationCompleted, new OnRebindOperationCompleted(HandleAnyRebindOperationCompleted));
				}
				UpdateBehaviour();
				InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(HandleControlsChanged));
				InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateBehaviour));
				InputIconsManagerSO.onBindingsReset += UpdateBehaviourDelayed;
				ToggleGameObjectState(rebindData.listeningForInputObject, newState: false);
				ToggleGameObjectState(rebindData.keyAlreadyUsedObject, newState: false);
			}
		}

		private void OnDisable()
		{
			onRebindOperationCompleted = (OnRebindOperationCompleted)Delegate.Remove(onRebindOperationCompleted, new OnRebindOperationCompleted(HandleAnyRebindOperationCompleted));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(HandleControlsChanged));
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateBehaviour));
			InputIconsManagerSO.onBindingsReset -= UpdateBehaviourDelayed;
		}

		private void OnDestroy()
		{
			CleanupRebindOperation();
		}

		private void OnValidate()
		{
			if (rebindData != null)
			{
				UpdateAllBindingDisplays();
			}
		}

		public void HandleControlsChanged(InputDevice inputDevice)
		{
			UpdateBehaviour();
		}

		private void HandleAnyRebindOperationCompleted(II_UIRebindMultipleBindingsBehaviour rebindBehaviour)
		{
			if (rebindBehaviour == null || rebindBehaviour == this || (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound && rebindBehaviour.rebindData.actionReference.action.actionMap != rebindData.actionReference.action.actionMap))
			{
				return;
			}
			if (rebindBehaviour.rebindData.actionReference.action == rebindData.actionReference.action)
			{
				InputIconsUtility.ActionIsComposite(rebindBehaviour.rebindData.actionReference.action);
			}
			else
			{
				if (rebindBehaviour.rebindData.deviceType != rebindData.deviceType && rebindBehaviour.rebindData.deviceType != InputIconsUtility.DeviceType.Auto && rebindData.deviceType != InputIconsUtility.DeviceType.Auto)
				{
					return;
				}
				int controlSchemeIndex = ((rebindData.deviceType != InputIconsUtility.DeviceType.KeyboardAndMouse && !InputIconsManagerSO.CurrentInputDeviceIsKeyboard()) ? rebindData.gamepadControlSchemeIndex : rebindData.keyboardControlSchemeIndex);
				bool isKeyboard = InputIconsManagerSO.CurrentInputDeviceIsKeyboard();
				List<II_BindingToRebind> activeBindingsToRebind = rebindData.GetActiveBindingsToRebind(isKeyboard);
				List<InputBinding> list = new List<InputBinding>();
				foreach (II_BindingToRebind item in rebindBehaviour.rebindData.GetActiveBindingsToRebind(isKeyboard))
				{
					int bindingIndex = item.GetBindingIndex(rebindBehaviour.rebindData.actionReference.action, controlSchemeIndex, isKeyboard);
					if (bindingIndex >= 0 && bindingIndex < rebindBehaviour.rebindData.actionReference.action.bindings.Count)
					{
						list.Add(rebindBehaviour.rebindData.actionReference.action.bindings[bindingIndex]);
					}
				}
				foreach (II_BindingToRebind item2 in activeBindingsToRebind)
				{
					int bindingIndex2 = item2.GetBindingIndex(rebindData.actionReference.action, controlSchemeIndex, isKeyboard);
					if (bindingIndex2 < 0 || bindingIndex2 >= rebindData.actionReference.action.bindings.Count)
					{
						continue;
					}
					InputBinding inputBinding = rebindData.actionReference.action.bindings[bindingIndex2];
					foreach (InputBinding item3 in list)
					{
						if (InputIconsUtility.AreTrueBindingDuplicates(rebindBehaviour.rebindData.actionReference.action, item3, rebindData.actionReference.action, inputBinding) || InputIconsUtility.AreFullCombosDuplicates(rebindBehaviour.rebindData.actionReference.action, item3, rebindData.actionReference.action, inputBinding))
						{
							rebindData.actionReference.action.ApplyBindingOverride(bindingIndex2, "");
							InputIconsManagerSO.SaveUserBindings();
						}
					}
				}
			}
		}

		public void UpdateBehaviourDelayed()
		{
			StartCoroutine(WaitAndUpdateBehavior());
		}

		private IEnumerator WaitAndUpdateBehavior()
		{
			yield return new WaitForEndOfFrame();
			UpdateBehaviour();
		}

		public void UpdateBehaviour()
		{
			UpdateAllBindingDisplays();
			if (rebindData != null && (bool)rebindData.rebindButtonObject)
			{
				Button component = rebindData.rebindButtonObject.GetComponent<Button>();
				if (component != null)
				{
					component.interactable = rebindData.canBeRebound;
				}
			}
		}

		public void ButtonPressedStartRebind()
		{
			if (rebindData.canBeRebound)
			{
				StartRebindingSequence();
			}
		}

		public void ButtonPressedResetBinding()
		{
			ResetBindings();
		}

		public void StartRebindingSequence()
		{
			if (rebindData.canBeRebound && !isRebinding)
			{
				InputDevice currentInputDevice = InputIconsManagerSO.GetCurrentInputDevice();
				if ((rebindData.deviceType != InputIconsUtility.DeviceType.KeyboardAndMouse || InputIconsManagerSO.DeviceIsKeyboardOrMouse(currentInputDevice)) && (rebindData.deviceType != InputIconsUtility.DeviceType.Gamepad || currentInputDevice is Gamepad))
				{
					StartCoroutine(RebindSequenceCoroutine());
				}
			}
		}

		private IEnumerator RebindSequenceCoroutine()
		{
			isRebinding = true;
			InputDevice currentInputDevice = InputIconsManagerSO.GetCurrentInputDevice();
			bool isKeyboard = InputIconsManagerSO.DeviceIsKeyboardOrMouse(currentInputDevice);
			deviceToRebind = currentInputDevice;
			List<II_BindingToRebind> bindingsToRebind = rebindData.GetActiveBindingsToRebind(isKeyboard);
			int controlSchemeIndex = (isKeyboard ? rebindData.keyboardControlSchemeIndex : rebindData.gamepadControlSchemeIndex);
			previousBindings.Clear();
			foreach (II_BindingToRebind item in bindingsToRebind)
			{
				int bindingIndex = item.GetBindingIndex(rebindData.actionReference.action, controlSchemeIndex, isKeyboard);
				if (bindingIndex >= 0)
				{
					previousBindings.Add(rebindData.actionReference.action.bindings[bindingIndex].path);
				}
			}
			ToggleGameObjectState(rebindData.rebindButtonObject, newState: false);
			ToggleGameObjectState(rebindData.resetButtonObject, newState: false);
			ToggleGameObjectState(rebindData.listeningForInputObject, newState: true);
			InputIconsManagerSO.OnInputBindingsChangeStarted();
			for (int i = 0; i < bindingsToRebind.Count; i++)
			{
				currentRebindingIndex = i;
				II_BindingToRebind iI_BindingToRebind = bindingsToRebind[i];
				InputIconsLogger.Log($"[Loop] Starting binding {i + 1}/{bindingsToRebind.Count}, isRebinding={isRebinding}");
				if (rebindData.listeningTextComponent != null)
				{
					string text = GetBindingDisplayName(iI_BindingToRebind);
					if (iI_BindingToRebind.compositeType == InputIconsUtility.CompositeType.Composite && rebindData.actionDisplayName != "")
					{
						text = rebindData.actionDisplayName + " " + text;
					}
					if (iI_BindingToRebind.compositeType == InputIconsUtility.CompositeType.NonComposite)
					{
						text = rebindData.actionReference.action.name;
						if (rebindData.actionDisplayName != "")
						{
							text = rebindData.actionDisplayName;
						}
					}
					string text2 = rebindData.listeningTextFormat.Replace("{actionname}", text);
					rebindData.listeningTextComponent.text = text2;
				}
				yield return StartRebindingBinding(iI_BindingToRebind, isKeyboard);
				InputIconsLogger.Log($"[Loop] Returned from StartRebindingBinding, isRebinding={isRebinding}");
				if (!isRebinding)
				{
					Debug.Log("[Loop] Rebind was cancelled, breaking");
					InputIconsManagerSO.OnInputBindingsChangeCanceled();
					break;
				}
				InputIconsLogger.Log("[Loop] Continuing to next binding (if any)");
				yield return new WaitForSecondsRealtime(0.1f);
			}
			currentRebindingIndex = -1;
			isRebinding = false;
			ToggleGameObjectState(rebindData.listeningForInputObject, newState: false);
			ToggleGameObjectState(rebindData.rebindButtonObject, newState: true);
			ToggleGameObjectState(rebindData.resetButtonObject, newState: true);
			UpdateAllBindingDisplays();
			onRebindOperationCompleted?.Invoke(this);
			InputIconsManagerSO.SaveUserBindings();
			InputIconsManagerSO.HandleInputBindingsChanged();
		}

		private IEnumerator StartRebindingBinding(II_BindingToRebind binding, bool isKeyboard)
		{
			int controlSchemeIndex = (isKeyboard ? rebindData.keyboardControlSchemeIndex : rebindData.gamepadControlSchemeIndex);
			InputAction action = rebindData.actionReference.action;
			int bindingIndex = binding.GetBindingIndex(action, controlSchemeIndex, isKeyboard);
			if (bindingIndex < 0 || bindingIndex >= action.bindings.Count)
			{
				InputIconsLogger.LogError($"Invalid binding index: {bindingIndex}");
				yield break;
			}
			if (rebindOperation != null)
			{
				rebindOperation.Cancel();
			}
			bool wasEnabled = action.enabled;
			if (wasEnabled)
			{
				action.Disable();
			}
			bool rebindCompleted = false;
			bool rebindCancelled = false;
			string previousBinding = action.bindings[bindingIndex].path;
			rebindOperation = action.PerformInteractiveRebinding(bindingIndex).WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta")
				.OnComplete(delegate
				{
					if (!ValidateRebindResult(action, bindingIndex, isKeyboard))
					{
						InputIconsLogger.Log("rebind complete");
						rebindCompleted = true;
					}
					else
					{
						action.ApplyBindingOverride(bindingIndex, previousBinding);
						rebindCancelled = true;
						isRebinding = false;
						InputIconsLogger.Log("rebind cancelled");
					}
					CleanupRebindOperation();
				})
				.OnCancel(delegate
				{
					rebindCancelled = true;
					isRebinding = false;
					CleanupRebindOperation();
				});
			if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(deviceToRebind))
			{
				rebindOperation.WithCancelingThrough(rebindData.gamepadCancelKey);
			}
			else
			{
				rebindOperation.WithCancelingThrough(rebindData.keyboardCancelKey);
			}
			InputBinding binding2 = action.bindings[bindingIndex];
			II_RebindFilterUtility.ApplyGamepadBindingFilters(rebindOperation, binding2);
			rebindOperation.Start();
			InputIconsLogger.Log("rebind started");
			while (!rebindCompleted && !rebindCancelled)
			{
				yield return null;
			}
			InputIconsLogger.Log($"rebind complete 2 - rebindCompleted={rebindCompleted}, rebindCancelled={rebindCancelled}");
			if (rebindCompleted)
			{
				InputIconsManagerSO.SaveUserBindings();
				InputIconsManagerSO.UpdatePromptDisplayBehavioursManually();
			}
			if (wasEnabled)
			{
				action.Enable();
			}
		}

		private bool ValidateRebindResult(InputAction action, int bindingIndex, bool isKeyboard)
		{
			string overridePath = action.bindings[bindingIndex].overridePath;
			InputIconsLogger.Log($"[ValidateRebindResult] Validating: bindingIndex={bindingIndex}, path={overridePath}");
			if (overridePath == rebindData.keyboardCancelKey || overridePath == rebindData.gamepadCancelKey)
			{
				InputIconsLogger.Log("[ValidateRebindResult] Cancel key detected - CANCELLING");
				return true;
			}
			if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(deviceToRebind))
			{
				if (overridePath.Contains("<Gamepad>"))
				{
					InputIconsLogger.Log("[ValidateRebindResult] Wrong device: gamepad when expecting keyboard - CANCELLING");
					return true;
				}
			}
			else if (overridePath.Contains("<Keyboard>") || overridePath.Contains("<Mouse>"))
			{
				InputIconsLogger.Log("[ValidateRebindResult] Wrong device: keyboard/mouse when expecting gamepad - CANCELLING");
				return true;
			}
			InputIconsLogger.Log($"[ValidateRebindResult] Rebind behaviour: {InputIconsManagerSO.Instance.rebindBehaviour}");
			if (InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.CancelOverrideIfBindingAlreadyExists)
			{
				InputBinding inputBinding = CheckDuplicateBindings(rebindData.actionReference, bindingIndex);
				if (!string.IsNullOrEmpty(inputBinding.path))
				{
					InputIconsLogger.Log("[ValidateRebindResult] Duplicate found: " + inputBinding.path);
					if (!DuplicateBindingIsSecondaryAndPrimaryAvailable(inputBinding))
					{
						InputIconsLogger.Log("Duplicate binding: " + inputBinding.action.ToString() + " " + inputBinding.effectivePath);
						II_UIRebindInputActionImageBehaviour.duplicateBindingFoundOnRebindOperation?.Invoke(inputBinding);
						ToggleGameObjectState(rebindData.keyAlreadyUsedObject, newState: true);
						StartCoroutine(HideDuplicateWarningAfterDelay(2f));
						InputIconsLogger.Log("[ValidateRebindResult] Duplicate not acceptable - CANCELLING");
						return true;
					}
				}
				else
				{
					InputIconsLogger.Log("[ValidateRebindResult] No duplicate found");
				}
			}
			else if (InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.OverrideExisting)
			{
				InputIconsLogger.Log("[ValidateRebindResult] OverrideExisting mode - removing duplicates");
				if (!rebindData.ignoreOtherButtons)
				{
					RemoveDuplicateBindingsFromOtherActions(rebindData.actionReference, bindingIndex);
				}
			}
			InputIconsLogger.Log("[ValidateRebindResult] Validation PASSED - rebind accepted");
			return false;
		}

		private InputBinding CheckDuplicateBindings(InputActionReference actionReference, int bindingIndex)
		{
			return InputIconsUtility.FindDuplicateBinding(actionReference.action, bindingIndex);
		}

		private bool DuplicateBindingIsSecondaryAndPrimaryAvailable(InputBinding duplicateBinding)
		{
			return false;
		}

		private void RemoveDuplicateBindingsFromOtherActions(InputActionReference actionReference, int bindingIndex)
		{
			InputIconsUtility.RemoveDuplicateBindingsFromOtherActions(actionReference.action, bindingIndex);
		}

		private IEnumerator HideDuplicateWarningAfterDelay(float delay)
		{
			yield return new WaitForSecondsRealtime(delay);
			ToggleGameObjectState(rebindData.keyAlreadyUsedObject, newState: false);
		}

		private void CleanupRebindOperation()
		{
			if (rebindOperation != null)
			{
				rebindOperation.Dispose();
				rebindOperation = null;
			}
		}

		public void ResetBindings()
		{
			if (rebindData == null || rebindData.actionReference == null)
			{
				return;
			}
			bool flag = InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice());
			List<II_BindingToRebind> activeBindingsToRebind = rebindData.GetActiveBindingsToRebind(flag);
			int controlSchemeIndex = (flag ? rebindData.keyboardControlSchemeIndex : rebindData.gamepadControlSchemeIndex);
			foreach (II_BindingToRebind item in activeBindingsToRebind)
			{
				int bindingIndex = item.GetBindingIndex(rebindData.actionReference.action, controlSchemeIndex, flag);
				if (bindingIndex >= 0)
				{
					rebindData.actionReference.asset.FindActionMap(rebindData.actionReference.action.actionMap.id).FindAction(rebindData.actionReference.action.id).RemoveBindingOverride(bindingIndex);
				}
			}
			onRebindOperationCompleted?.Invoke(this);
			UpdateAllBindingDisplays();
			InputIconsManagerSO.SaveUserBindings();
			InputIconsManagerSO.HandleInputBindingsChanged();
		}

		public void UpdateAllBindingDisplays()
		{
			if (rebindData != null && !(rebindData.actionReference == null))
			{
				rebindData.UpdateBindingDisplays();
			}
		}

		private string GetBindingDisplayName(II_BindingToRebind binding)
		{
			return binding.bindingType.ToString();
		}

		private void ToggleGameObjectState(GameObject targetGameObject, bool newState)
		{
			if ((bool)targetGameObject)
			{
				targetGameObject.SetActive(newState);
			}
		}
	}
}
