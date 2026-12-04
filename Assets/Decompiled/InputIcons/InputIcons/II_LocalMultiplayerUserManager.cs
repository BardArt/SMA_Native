using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_LocalMultiplayerUserManager : MonoBehaviour
	{
		[Header("-- This component handles (re-)connecting devices --", order = 1)]
		[Space(10f, order = 2)]
		public int maxPlayers = 4;

		private void Start()
		{
			InitializesConnectedDevices();
			InputSystem.onDeviceChange += OnDeviceChange;
		}

		private void OnDestroy()
		{
			InputSystem.onDeviceChange -= OnDeviceChange;
		}

		public void InitializesConnectedDevices()
		{
			InputDevice[] array = InputSystem.devices.ToArray();
			bool flag = false;
			int num = 0;
			for (int i = 0; i < array.Length && num < maxPlayers; i++)
			{
				if (InputIconsManagerSO.DeviceIsKeyboardOrMouse(array[i]))
				{
					if (flag)
					{
						continue;
					}
					flag = true;
				}
				InputIconsLogger.Log("adding user device: " + array[i].description.ToString() + " " + array[i].name.ToString() + " - Player ID: " + num);
				InputIconsManagerSO.localMultiplayerManagement.AssignDeviceToPlayer(num, array[i], tryToReassign: true);
				num++;
			}
		}

		public void OnDeviceChange(InputDevice device, InputDeviceChange change)
		{
			switch (change)
			{
			case InputDeviceChange.Disconnected:
				UnassignDeviceFromPlayer(device);
				break;
			case InputDeviceChange.Added:
				AddUserForConnectedDevice(device);
				break;
			}
		}

		public void UnassignDeviceFromPlayer(InputDevice disconnectedDevice)
		{
			int playerIDForDevice = InputIconsManagerSO.localMultiplayerManagement.GetPlayerIDForDevice(disconnectedDevice);
			if (playerIDForDevice != -1)
			{
				InputIconsLogger.Log("unassign device: " + disconnectedDevice.description.ToString() + " ... " + playerIDForDevice);
				InputIconsManagerSO.localMultiplayerManagement.UnassignDeviceFromPlayer(playerIDForDevice);
			}
		}

		public void AddUserForConnectedDevice(InputDevice connectedDevice)
		{
			int nextAvailablePlayerID = GetNextAvailablePlayerID();
			if (nextAvailablePlayerID != -1)
			{
				InputIconsLogger.Log("add user for device: " + connectedDevice.description.ToString() + " ... " + connectedDevice.name.ToString() + " " + nextAvailablePlayerID);
				InputIconsManagerSO.localMultiplayerManagement.AssignDeviceToPlayer(nextAvailablePlayerID, connectedDevice, tryToReassign: true);
			}
			else
			{
				InputIconsLogger.Log("assigning device failed, no player slot available for device: " + connectedDevice.description.ToString());
			}
		}

		public int GetNextAvailablePlayerID()
		{
			for (int i = 0; i < maxPlayers; i++)
			{
				if (InputIconsManagerSO.localMultiplayerManagement.PlayerHasNoDevice(i))
				{
					return i;
				}
			}
			return -1;
		}
	}
}
