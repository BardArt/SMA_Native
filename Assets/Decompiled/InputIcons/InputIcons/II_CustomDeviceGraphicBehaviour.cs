using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_CustomDeviceGraphicBehaviour : MonoBehaviour
	{
		[Header("Target Components")]
		public SpriteRenderer spriteRenderer;

		public Image image;

		public Sprite keyboardSprite;

		public Sprite gamepadOverrideSprite;

		public Sprite nintendoSprite;

		public Sprite ps3Sprite;

		public Sprite ps4Sprite;

		public Sprite ps5Sprite;

		public Sprite xBoxSprite;

		public Sprite mobileSprite;

		public Sprite fallbackSprite;

		private void Awake()
		{
			if (spriteRenderer == null)
			{
				spriteRenderer = GetComponent<SpriteRenderer>();
			}
			if (image == null)
			{
				image = GetComponent<Image>();
			}
		}

		private void OnEnable()
		{
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(DisplayCurrentDeviceSprite));
			DisplayCurrentDeviceSprite(InputIconsManagerSO.GetCurrentInputDevice());
		}

		private void OnDisable()
		{
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(DisplayCurrentDeviceSprite));
		}

		public void DisplayCurrentDeviceSprite()
		{
			Sprite spriteByIconSet = GetSpriteByIconSet(InputIconSetConfiguratorSO.GetCurrentIconSet());
			DisplaySprite(spriteByIconSet);
		}

		private void DisplayCurrentDeviceSprite(InputDevice inputDevice)
		{
			Sprite spriteByInputDevice = GetSpriteByInputDevice(inputDevice);
			DisplaySprite(spriteByInputDevice);
		}

		private void DisplaySprite(Sprite spriteToDisplay)
		{
			if (spriteToDisplay == null)
			{
				spriteToDisplay = fallbackSprite;
			}
			if ((bool)spriteRenderer)
			{
				spriteRenderer.sprite = spriteToDisplay;
			}
			if ((bool)image)
			{
				image.sprite = spriteToDisplay;
			}
		}

		private Sprite GetSpriteByIconSet(InputIconSetBasicSO iconSet)
		{
			if (iconSet is InputIconSetKeyboardSO)
			{
				return keyboardSprite;
			}
			if (gamepadOverrideSprite != null)
			{
				return gamepadOverrideSprite;
			}
			InputIconSetConfiguratorSO instance = InputIconSetConfiguratorSO.Instance;
			if (iconSet == instance.ps3IconSet)
			{
				return ps3Sprite;
			}
			if (iconSet == instance.ps4IconSet)
			{
				return ps4Sprite;
			}
			if (iconSet == instance.ps5IconSet)
			{
				return ps5Sprite;
			}
			if (iconSet == instance.switchIconSet)
			{
				return nintendoSprite;
			}
			if (iconSet == instance.xBoxIconSet)
			{
				return xBoxSprite;
			}
			if (iconSet == instance.mobileIconSet)
			{
				return mobileSprite;
			}
			return fallbackSprite;
		}

		public Sprite GetSpriteByInputDevice(InputDevice device)
		{
			if (!(device is Gamepad))
			{
				return keyboardSprite;
			}
			if (gamepadOverrideSprite != null)
			{
				return gamepadOverrideSprite;
			}
			if (device is XInputController)
			{
				return xBoxSprite;
			}
			if (device is DualShock3GamepadHID)
			{
				return ps3Sprite;
			}
			if (device is DualShock4GamepadHID)
			{
				return ps4Sprite;
			}
			if (device is DualSenseGamepadHID)
			{
				return ps5Sprite;
			}
			if (device is SwitchProControllerHID)
			{
				return nintendoSprite;
			}
			if (device is DualShockGamepad)
			{
				return ps4Sprite;
			}
			if (device.name.Contains("DualShock3"))
			{
				return ps3Sprite;
			}
			if (device.name.Contains("DualShock4"))
			{
				return ps4Sprite;
			}
			if (device.name.Contains("DualSense"))
			{
				return ps5Sprite;
			}
			if (device.name.Contains("ProController"))
			{
				return nintendoSprite;
			}
			return fallbackSprite;
		}
	}
}
