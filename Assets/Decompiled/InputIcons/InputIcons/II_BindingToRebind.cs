using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	[Serializable]
	public class II_BindingToRebind
	{
		[Tooltip("Use direct binding index instead of binding type")]
		public bool useBindingIndex;

		[Header("Display Order")]
		[Tooltip("The position where this binding should be displayed (0 = first position). Leave -1 to use definition order.")]
		public int displayOrder = -1;

		[Header("Binding Type Configuration")]
		public InputIconsUtility.CompositeType compositeType = InputIconsUtility.CompositeType.NonComposite;

		public InputIconsUtility.BindingType bindingType;

		public int bindingIDInAvailableList;

		[Header("Direct Binding Index Configuration")]
		public int keyboardBindingIndex;

		public int gamepadBindingIndex;

		public int GetBindingIndex(InputAction action, int controlSchemeIndex, bool isKeyboard)
		{
			if (action == null)
			{
				return -1;
			}
			if (useBindingIndex)
			{
				if (!isKeyboard)
				{
					return gamepadBindingIndex;
				}
				return keyboardBindingIndex;
			}
			string controlScheme = (isKeyboard ? InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndex) : InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndex));
			InputIconsUtility.CompositeType compositeType = this.compositeType;
			return InputIconsUtility.GetIndexOfBindingType(action, compositeType, bindingType, controlScheme, bindingIDInAvailableList);
		}

		public static II_BindingToRebind Clone(II_BindingToRebind original)
		{
			return new II_BindingToRebind
			{
				useBindingIndex = original.useBindingIndex,
				displayOrder = original.displayOrder,
				compositeType = original.compositeType,
				bindingType = original.bindingType,
				bindingIDInAvailableList = original.bindingIDInAvailableList,
				keyboardBindingIndex = original.keyboardBindingIndex,
				gamepadBindingIndex = original.gamepadBindingIndex
			};
		}
	}
}
