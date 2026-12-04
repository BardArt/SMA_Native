using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_UIRebindInputActionImageBehaviour : MonoBehaviour
	{
		public delegate void OnRebindOperationCompleted(II_UIRebindInputActionImageBehaviour rebindBehaviour);

		public II_RebindData rebindData;

		private string previousBinding;

		private static InputActionRebindingExtensions.RebindingOperation rebindOperation;

		public static OnRebindOperationCompleted onRebindOperationCompleted;

		public static UnityEvent<InputBinding> duplicateBindingFoundOnRebindOperation;

		private static InputDevice deviceToRebind;

		private void Awake()
		{
		}

		private void OnEnable()
		{
			if (!rebindData.ignoreOtherButtons)
			{
				onRebindOperationCompleted = (OnRebindOperationCompleted)Delegate.Combine(onRebindOperationCompleted, new OnRebindOperationCompleted(HandleAnyRebindOperationCompleted));
			}
			UpdateBehaviour();
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(HandleControlsChanged));
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateBehaviour));
			InputIconsManagerSO.onBindingsReset += UpdateBehaviourDelayed;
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
		}

		public void HandleControlsChanged(InputDevice inputDevice)
		{
			UpdateBehaviour();
		}

		public void ButtonPressedStartRebind()
		{
			if (rebindData.canBeRebound)
			{
				StartRebindProcess();
			}
		}

		private void StartRebindProcess()
		{
			InputDevice currentInputDevice = InputIconsManagerSO.GetCurrentInputDevice();
			if ((rebindData.deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse && !InputIconsManagerSO.DeviceIsKeyboardOrMouse(currentInputDevice)) || (rebindData.deviceType == InputIconsUtility.DeviceType.Gamepad && !(currentInputDevice is Gamepad)))
			{
				return;
			}
			if (rebindOperation != null)
			{
				rebindOperation.Cancel();
			}
			bool flag = true;
			if (currentInputDevice is Gamepad || rebindData.deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				flag = false;
			}
			ToggleGameObjectState(rebindData.rebindButtonObject, newState: false);
			ToggleGameObjectState(rebindData.resetButtonObject, newState: false);
			ToggleGameObjectState(rebindData.listeningForInputObject, newState: true);
			rebindData.actionReference.action.Disable();
			deviceToRebind = currentInputDevice;
			int index = rebindData.GetMyBindingIndex();
			rebindOperation = rebindData.actionReference.action.PerformInteractiveRebinding(index);
			previousBinding = rebindData.actionReference.action.bindings[index].path;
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
				rebindOperation.WithCancelingThrough(rebindData.gamepadCancelKey);
			}
			else
			{
				rebindOperation.WithCancelingThrough(rebindData.keyboardCancelKey);
			}
			InputBinding binding = rebindData.actionReference.action.bindings[index];
			II_RebindFilterUtility.ApplyGamepadBindingFilters(rebindOperation, binding);
			rebindOperation.Start();
			if (rebindData.listeningTextComponent != null)
			{
				InputIconsUtility.CompositeType compositeType = rebindData.compositeTypeKeyboard;
				string newValue = rebindData.compositeTypeKeyboard.ToString();
				if (!flag)
				{
					compositeType = rebindData.compositeTypeGamepad;
					newValue = rebindData.compositeTypeGamepad.ToString();
				}
				if (compositeType == InputIconsUtility.CompositeType.NonComposite)
				{
					newValue = rebindData.actionReference.action.name;
				}
				if (rebindData.actionDisplayName != "")
				{
					newValue = rebindData.actionDisplayName;
				}
				string text = rebindData.listeningTextFormat.Replace("{actionname}", newValue);
				rebindData.listeningTextComponent.text = text;
			}
			InputIconsManagerSO.OnInputBindingsChangeStarted();
		}

		private void RebindCanceled()
		{
			rebindData.actionReference.action.Enable();
			rebindOperation.Dispose();
			rebindOperation = null;
			rebindData.actionReference.action.Enable();
			ToggleGameObjectState(rebindData.rebindButtonObject, newState: true);
			ToggleGameObjectState(rebindData.resetButtonObject, newState: true);
			ToggleGameObjectState(rebindData.listeningForInputObject, newState: false);
			InputIconsManagerSO.OnInputBindingsChangeCanceled();
		}

		private void RebindCompleted(int bindingIndex)
		{
			bool flag = rebindOperation.canceled;
			if (!flag)
			{
				if (rebindData.actionReference.action.bindings[bindingIndex].overridePath == rebindData.keyboardCancelKey || rebindData.actionReference.action.bindings[bindingIndex].overridePath == rebindData.gamepadCancelKey)
				{
					flag = true;
				}
				if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(deviceToRebind))
				{
					if (rebindData.actionReference.action.bindings[bindingIndex].overridePath.Contains("<Gamepad>"))
					{
						flag = true;
					}
				}
				else if (rebindData.actionReference.action.bindings[bindingIndex].overridePath.Contains("<Keyboard>"))
				{
					flag = true;
				}
			}
			if (!flag && InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.CancelOverrideIfBindingAlreadyExists)
			{
				InputBinding inputBinding = CheckDuplicateBindings(rebindData.actionReference, bindingIndex);
				if (inputBinding.path != "")
				{
					if (!DuplicateBindingIsSecondaryAndPrimaryAvailable(inputBinding))
					{
						InputIconsLogger.Log("Duplicate binding: " + inputBinding.action.ToString() + " " + inputBinding.effectivePath);
						flag = true;
						duplicateBindingFoundOnRebindOperation?.Invoke(inputBinding);
						if ((bool)rebindData.keyAlreadyUsedObject)
						{
							rebindData.keyAlreadyUsedObject.SetActive(value: true);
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
				rebindData.actionReference.action.ApplyBindingOverride(bindingIndex, previousBinding);
				RebindCanceled();
				return;
			}
			InputIconsManagerSO.SaveUserBindings();
			InputIconsManagerSO.OnInputBindingsChangeCompleted();
			rebindOperation.Dispose();
			rebindOperation = null;
			rebindData.actionReference.action.Enable();
			onRebindOperationCompleted?.Invoke(this);
			InputIconsManagerSO.HandleInputBindingsChanged();
			ToggleGameObjectState(rebindData.rebindButtonObject, newState: true);
			ToggleGameObjectState(rebindData.resetButtonObject, newState: true);
			ToggleGameObjectState(rebindData.listeningForInputObject, newState: false);
		}

		private IEnumerator DisableAlreadyUsedObject()
		{
			yield return new WaitForSecondsRealtime(0.7f);
			if ((bool)rebindData.keyAlreadyUsedObject)
			{
				rebindData.keyAlreadyUsedObject.SetActive(value: false);
			}
		}

		private InputBinding CheckDuplicateBindings(InputAction action, int bindingIndex)
		{
			bool checkAllActionMaps = !InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound;
			return InputIconsUtility.FindDuplicateBinding(action, bindingIndex, checkAllActionMaps);
		}

		public bool DuplicateBindingIsSecondaryAndPrimaryAvailable(InputBinding duplicateBinding)
		{
			InputAction action = GetActionOfBinding(duplicateBinding);
			if (action == null)
			{
				return false;
			}
			ReadOnlyArray<InputBinding> bindings = action.bindings;
			List<IGrouping<string, InputBinding>> list = (from b in bindings
				where b.isPartOfComposite
				group b by GetCompositeGroupId(action, b)).ToList();
			foreach (IGrouping<string, InputBinding> item in list)
			{
				if (item.Any((InputBinding b) => b.effectivePath == duplicateBinding.effectivePath))
				{
					return item != list.First();
				}
			}
			return (from b in bindings
				where b.groups == duplicateBinding.groups
				where !string.IsNullOrEmpty(b.effectivePath)
				select b).FirstOrDefault().id != duplicateBinding.id;
		}

		private string GetCompositeGroupId(InputAction action, InputBinding binding)
		{
			int num = InputIconsUtility.GetIndexOfInputBinding(action, binding);
			while (num > 0)
			{
				num--;
				InputBinding inputBinding = action.bindings[num];
				if (inputBinding.isComposite)
				{
					return inputBinding.name + num;
				}
			}
			return string.Empty;
		}

		public InputAction GetActionOfBinding(InputBinding inputBinding)
		{
			if (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound)
			{
				foreach (InputAction action in rebindData.actionReference.action.actionMap.actions)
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
				foreach (InputActionMap actionMap in rebindData.actionReference.action.actionMap.asset.actionMaps)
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

		public void HandleAnyRebindOperationCompleted(II_UIRebindInputActionImageBehaviour rebindBehaviour)
		{
			if (rebindData.ignoreOtherButtons || rebindBehaviour.rebindData.actionReference == null || rebindData.actionReference == null || InputIconsManagerSO.Instance.rebindBehaviour == InputIconsManagerSO.RebindBehaviour.AlwaysApplyAndKeepOtherBindings || !rebindData.canBeRebound || rebindBehaviour == this || (InputIconsManagerSO.Instance.checkOnlySameActionMapsOnBindingRebound && rebindBehaviour.rebindData.actionReference.action.actionMap != rebindData.actionReference.action.actionMap) || (rebindBehaviour.rebindData.actionReference.action == rebindData.actionReference.action && (!InputIconsUtility.ActionIsComposite(rebindBehaviour.rebindData.actionReference.action) || rebindBehaviour.rebindData.bindingTypeKeyboard == rebindData.bindingTypeKeyboard)) || (rebindBehaviour.rebindData.deviceType != rebindData.deviceType && rebindBehaviour.rebindData.deviceType != InputIconsUtility.DeviceType.Auto && rebindData.deviceType != InputIconsUtility.DeviceType.Auto))
			{
				return;
			}
			string controlScheme = ((rebindData.deviceType != InputIconsUtility.DeviceType.KeyboardAndMouse && !InputIconsManagerSO.CurrentInputDeviceIsKeyboard()) ? InputIconsManagerSO.GetGamepadControlSchemeName(rebindData.controlSchemeIndexGamepad) : InputIconsManagerSO.GetKeyboardControlSchemeName(rebindData.controlSchemeIndexKeyboard));
			List<InputBinding> bindings = InputIconsUtility.GetBindings(rebindBehaviour.rebindData.actionReference, rebindBehaviour.rebindData.bindingTypeKeyboard, controlScheme);
			List<InputBinding> bindings2 = InputIconsUtility.GetBindings(rebindData.actionReference, rebindData.bindingTypeKeyboard, controlScheme);
			for (int i = 0; i < bindings.Count; i++)
			{
				for (int j = 0; j < bindings2.Count; j++)
				{
					if (InputIconsUtility.AreTrueBindingDuplicates(rebindBehaviour.rebindData.actionReference.action, bindings[i], rebindData.actionReference.action, bindings2[j]) || InputIconsUtility.AreFullCombosDuplicates(rebindBehaviour.rebindData.actionReference.action, bindings[i], rebindData.actionReference.action, bindings2[j]))
					{
						int indexOfInputBinding = InputIconsUtility.GetIndexOfInputBinding(rebindData.actionReference.action, bindings2[j]);
						rebindData.actionReference.action.ApplyBindingOverride(indexOfInputBinding, "");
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
			rebindData.actionReference.asset.FindActionMap(rebindData.actionReference.action.actionMap.id).FindAction(rebindData.actionReference.action.id).RemoveBindingOverride(rebindData.GetMyBindingIndex());
			onRebindOperationCompleted?.Invoke(this);
			InputIconsManagerSO.SaveUserBindings();
			InputIconsManagerSO.HandleInputBindingsChanged();
		}

		public void UpdateBindingDisplay()
		{
			if (rebindData.actionReference == null || rebindData.actionReference.action == null)
			{
				return;
			}
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.GetCurrentIconSet();
			string keyboardControlSchemeName = InputIconsManagerSO.GetKeyboardControlSchemeName(rebindData.controlSchemeIndexKeyboard);
			string gamepadControlSchemeName = InputIconsManagerSO.GetGamepadControlSchemeName(rebindData.controlSchemeIndexGamepad);
			string spriteName = "";
			int myBindingIndex = rebindData.GetMyBindingIndex();
			if (rebindData.bindingSearchStrategy == II_RebindData.BindingSearchStrategy.BindingType)
			{
				if (rebindData.deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
				{
					inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
					spriteName = InputIconsUtility.GetSpriteName(rebindData.actionReference, myBindingIndex, gamepad: false);
				}
				else if (rebindData.deviceType == InputIconsUtility.DeviceType.Gamepad)
				{
					inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
					spriteName = InputIconsUtility.GetSpriteName(rebindData.actionReference, myBindingIndex, gamepad: true);
				}
				else
				{
					string controlSchemeName = keyboardControlSchemeName;
					InputIconsUtility.BindingType bindingType = rebindData.bindingTypeKeyboard;
					int bindingIDInList = rebindData.bindingIDInAvailableListKeyboard;
					if (inputIconSetBasicSO is InputIconSetGamepadSO)
					{
						controlSchemeName = gamepadControlSchemeName;
						bindingType = rebindData.bindingTypeGamepad;
						bindingIDInList = rebindData.bindingIDInAvailableListGamepad;
					}
					spriteName = InputIconsUtility.GetSpriteName(rebindData.actionReference, bindingType, controlSchemeName, bindingIDInList);
				}
			}
			else if (rebindData.bindingSearchStrategy == II_RebindData.BindingSearchStrategy.BindingIndex)
			{
				if (rebindData.deviceType == InputIconsUtility.DeviceType.Gamepad || (rebindData.deviceType == InputIconsUtility.DeviceType.Auto && inputIconSetBasicSO is InputIconSetGamepadSO))
				{
					rebindData.bindingDisplayImage.sprite = InputIconsUtility.GetSpriteByBindingIndex(rebindData.actionReference.action, rebindData.bindingIndexGamepad, rebindData.optionalKeyboardIconSet, rebindData.optionalGamepadIconSet);
				}
				else
				{
					rebindData.bindingDisplayImage.sprite = InputIconsUtility.GetSpriteByBindingIndex(rebindData.actionReference.action, rebindData.bindingIndexKeyboard, rebindData.optionalKeyboardIconSet, rebindData.optionalGamepadIconSet);
				}
				return;
			}
			if (inputIconSetBasicSO is InputIconSetKeyboardSO && rebindData.optionalKeyboardIconSet != null)
			{
				inputIconSetBasicSO = rebindData.optionalKeyboardIconSet;
			}
			if (inputIconSetBasicSO is InputIconSetGamepadSO && rebindData.optionalGamepadIconSet != null)
			{
				inputIconSetBasicSO = rebindData.optionalGamepadIconSet;
			}
			if ((bool)rebindData.bindingDisplayImage && (bool)inputIconSetBasicSO)
			{
				rebindData.bindingDisplayImage.sprite = inputIconSetBasicSO.GetSprite(spriteName);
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
			UpdateBindingDisplay();
			if ((bool)rebindData.rebindButtonObject)
			{
				rebindData.rebindButtonObject.GetComponent<Button>().interactable = rebindData.canBeRebound;
			}
		}

		private void ToggleGameObjectState(GameObject targetGameObject, bool newState)
		{
			if ((bool)targetGameObject)
			{
				targetGameObject.SetActive(newState);
			}
		}

		public void OnValidate()
		{
			UpdateBindingDisplay();
		}
	}
}
