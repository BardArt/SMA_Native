using UnityEngine.InputSystem;

namespace InputIcons
{
	public static class II_RebindFilterUtility
	{
		public static void ApplyGamepadBindingFilters(InputActionRebindingExtensions.RebindingOperation rebindOperation, InputBinding binding)
		{
			if (rebindOperation == null || string.IsNullOrEmpty(binding.path))
			{
				return;
			}
			if (binding.isPartOfComposite)
			{
				rebindOperation.WithControlsExcluding("<Gamepad>/leftStick").WithControlsExcluding("<Gamepad>/leftStick/x").WithControlsExcluding("<Gamepad>/leftStick/y")
					.WithControlsExcluding("<Gamepad>/rightStick")
					.WithControlsExcluding("<Gamepad>/rightStick/x")
					.WithControlsExcluding("<Gamepad>/rightStick/y");
				return;
			}
			bool num = binding.path.Contains("leftStick") || binding.path.Contains("rightStick");
			bool flag = binding.path.EndsWith("Press");
			if (num && !flag)
			{
				rebindOperation.WithControlsExcluding("<Gamepad>/dpad").WithControlsExcluding("<Gamepad>/dpad/*").WithControlsExcluding("<Gamepad>/button*")
					.WithControlsExcluding("<Gamepad>/leftTrigger")
					.WithControlsExcluding("<Gamepad>/rightTrigger")
					.WithControlsExcluding("<Gamepad>/leftShoulder")
					.WithControlsExcluding("<Gamepad>/rightShoulder")
					.WithControlsExcluding("<Gamepad>/leftStickPress")
					.WithControlsExcluding("<Gamepad>/rightStickPress");
			}
		}
	}
}
