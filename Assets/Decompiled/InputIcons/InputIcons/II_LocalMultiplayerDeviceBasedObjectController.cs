using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_LocalMultiplayerDeviceBasedObjectController : MonoBehaviour
	{
		[Serializable]
		public struct DeviceObjectList
		{
			public InputIconSetConfiguratorSO.InputIconsDevice showOnDeviceType;

			public List<GameObject> objectsToShow;
		}

		public int playerID;

		public InputIconSetConfiguratorSO.InputIconsDevice debug_currentPlayerDevice;

		public List<DeviceObjectList> settings;

		public bool useGamepadOverwrite;

		public List<GameObject> gamepadOverwriteObjects;

		private void Awake()
		{
			UpdateDisplayedObjects();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedObjects));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedObjects));
			InputIconsManagerSO.onInputUsersChanged = (InputIconsManagerSO.OnInputUsersChanged)Delegate.Combine(InputIconsManagerSO.onInputUsersChanged, new InputIconsManagerSO.OnInputUsersChanged(UpdateDisplayedObjects));
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedObjects));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedObjects));
			InputIconsManagerSO.onInputUsersChanged = (InputIconsManagerSO.OnInputUsersChanged)Delegate.Remove(InputIconsManagerSO.onInputUsersChanged, new InputIconsManagerSO.OnInputUsersChanged(UpdateDisplayedObjects));
		}

		public void UpdateDisplayedObjects()
		{
			InputDevice deviceForPlayer = InputIconsManagerSO.localMultiplayerManagement.GetDeviceForPlayer(playerID);
			InputIconSetConfiguratorSO.InputIconsDevice inputIconsDevice = (debug_currentPlayerDevice = InputIconsDeviceUtility.GetInputIconsDeviceByInputDevice(deviceForPlayer));
			HashSet<GameObject> hashSet = new HashSet<GameObject>();
			HashSet<GameObject> hashSet2 = new HashSet<GameObject>();
			if (InputIconsDeviceManager.DeviceIsGamepad(deviceForPlayer) && useGamepadOverwrite)
			{
				foreach (DeviceObjectList setting in settings)
				{
					foreach (GameObject item in setting.objectsToShow)
					{
						if (item != null)
						{
							hashSet2.Add(item);
						}
					}
				}
				foreach (GameObject gamepadOverwriteObject in gamepadOverwriteObjects)
				{
					if (gamepadOverwriteObject != null)
					{
						hashSet.Add(gamepadOverwriteObject);
						hashSet2.Remove(gamepadOverwriteObject);
					}
				}
			}
			else
			{
				foreach (DeviceObjectList setting2 in settings)
				{
					bool flag = setting2.showOnDeviceType == inputIconsDevice;
					foreach (GameObject item2 in setting2.objectsToShow)
					{
						if (item2 != null)
						{
							if (flag)
							{
								hashSet.Add(item2);
								hashSet2.Remove(item2);
							}
							else if (!hashSet.Contains(item2))
							{
								hashSet2.Add(item2);
							}
						}
					}
				}
			}
			foreach (GameObject item3 in hashSet2)
			{
				item3.SetActive(value: false);
			}
			foreach (GameObject item4 in hashSet)
			{
				item4.SetActive(value: true);
			}
		}

		private void UpdateDisplayedObjects(InputDevice inputDevice)
		{
			UpdateDisplayedObjects();
		}
	}
}
