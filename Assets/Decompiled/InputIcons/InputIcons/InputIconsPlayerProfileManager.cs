using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	internal class InputIconsPlayerProfileManager
	{
		[Serializable]
		private class OverrideBindingDataWrapperClass
		{
			public List<OverrideBindingData> bindingList = new List<OverrideBindingData>();
		}

		[Serializable]
		private class OverrideBindingData
		{
			public string id;

			public string path;

			public OverrideBindingData(string bindingId, string bindingPath)
			{
				id = bindingId;
				path = bindingPath;
			}
		}

		private readonly InputIconsManagerSO settings;

		private static readonly string REBINDS_FOLDER_NAME = "InputIconsData";

		private static readonly string REBINDS_FILE_NAME = "rebinds.json";

		private static readonly string PLAYERPREFS_KEY = "II-Rebinds_";

		private static readonly string PROFILE_FOLDER_NAME = "PlayerProfiles";

		private static readonly string PROFILE_FILE_PREFIX = "player_";

		private static readonly string PROFILE_FILE_SUFFIX = "_rebinds.json";

		public InputIconsPlayerProfileManager(InputIconsManagerSO settings)
		{
			this.settings = settings;
		}

		public void Initialize()
		{
		}

		public void Cleanup()
		{
		}

		public void SwitchToPlayerProfile(int profileIndex)
		{
			if (profileIndex < 0 || profileIndex >= settings.maxPlayerProfiles)
			{
				InputIconsLogger.LogError($"InputIcons: Invalid player profile index {profileIndex}. Must be between 0 and {settings.maxPlayerProfiles - 1}");
				return;
			}
			if (!settings.enableMultiPlayerProfiles)
			{
				InputIconsLogger.LogWarning("InputIcons: Multi-player profiles are disabled. Enable them in the InputIconsManager to use this feature.");
				return;
			}
			if (settings.currentPlayerProfile == profileIndex)
			{
				InputIconsLogger.Log($"InputIcons: Already using player profile {profileIndex}");
				return;
			}
			InputIconsLogger.Log($"InputIcons: Switching from player profile {settings.currentPlayerProfile} to {profileIndex}");
			Dictionary<string, string> dictionary = LoadBindingsFromPlayerProfile(profileIndex);
			bool num = dictionary.Count > 0;
			settings.currentPlayerProfile = profileIndex;
			if (num)
			{
				InputIconsLogger.Log($"InputIcons: Loading existing bindings for profile {profileIndex} ({dictionary.Count} bindings)");
				InputIconsManagerSO.LoadUserRebinds();
			}
			else
			{
				InputIconsLogger.Log($"InputIcons: Profile {profileIndex} is new - resetting to default bindings");
				ResetToDefaultBindings();
			}
			InputIconsManagerSO.HandleInputBindingsChanged();
		}

		private void ResetToDefaultBindings()
		{
			foreach (InputActionAsset usedActionAsset in settings.usedActionAssets)
			{
				if (usedActionAsset != null)
				{
					usedActionAsset.RemoveAllBindingOverrides();
				}
			}
			settings.CreateInputStyleData();
			InputIconsLogger.Log("InputIcons: Reset to default bindings");
		}

		public void SaveBindingsToPlayerProfile(int profileIndex)
		{
			if (profileIndex < 0 || profileIndex >= settings.maxPlayerProfiles)
			{
				InputIconsLogger.LogError($"InputIcons: Invalid player profile index {profileIndex}. Must be between 0 and {settings.maxPlayerProfiles - 1}");
				return;
			}
			if (!settings.enableMultiPlayerProfiles)
			{
				InputIconsLogger.LogWarning("InputIcons: Multi-player profiles are disabled. Enable them in the InputIconsManager to use this feature.");
				return;
			}
			OverrideBindingDataWrapperClass overrideBindingDataWrapperClass = CollectCurrentBindings();
			try
			{
				string text = JsonUtility.ToJson(overrideBindingDataWrapperClass, prettyPrint: true);
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					File.WriteAllText(GetRebindsFilePath(profileIndex), text);
				}
				else
				{
					PlayerPrefs.SetString(GetPlayerPrefsKey(profileIndex), text);
					PlayerPrefs.Save();
				}
				InputIconsLogger.Log($"InputIcons: Saved {overrideBindingDataWrapperClass.bindingList.Count} bindings to player profile {profileIndex} using {settings.rebindStorageMethod}");
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError($"InputIcons: Exception saving bindings to player profile {profileIndex}: {ex.Message}");
			}
		}

		public Dictionary<string, string> LoadBindingsFromPlayerProfile(int profileIndex)
		{
			if (profileIndex < 0 || profileIndex >= settings.maxPlayerProfiles)
			{
				InputIconsLogger.LogError($"InputIcons: Invalid player profile index {profileIndex}. Must be between 0 and {settings.maxPlayerProfiles - 1}");
				return new Dictionary<string, string>();
			}
			try
			{
				string text = "";
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					string rebindsFilePath = GetRebindsFilePath(profileIndex);
					if (File.Exists(rebindsFilePath))
					{
						text = File.ReadAllText(rebindsFilePath);
					}
				}
				else
				{
					string playerPrefsKey = GetPlayerPrefsKey(profileIndex);
					if (PlayerPrefs.HasKey(playerPrefsKey))
					{
						text = PlayerPrefs.GetString(playerPrefsKey);
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					return new Dictionary<string, string>();
				}
				OverrideBindingDataWrapperClass overrideBindingDataWrapperClass = JsonUtility.FromJson<OverrideBindingDataWrapperClass>(text);
				if (overrideBindingDataWrapperClass == null)
				{
					return new Dictionary<string, string>();
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (overrideBindingDataWrapperClass.bindingList != null)
				{
					foreach (OverrideBindingData binding in overrideBindingDataWrapperClass.bindingList)
					{
						if (binding != null && !string.IsNullOrEmpty(binding.id) && !dictionary.ContainsKey(binding.id))
						{
							dictionary.Add(binding.id, binding.path);
						}
					}
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError($"InputIcons: Exception loading bindings from player profile {profileIndex}: {ex.Message}");
				return new Dictionary<string, string>();
			}
		}

		public void CopyPlayerProfile(int fromProfile, int toProfile)
		{
			if (fromProfile < 0 || fromProfile >= settings.maxPlayerProfiles || toProfile < 0 || toProfile >= settings.maxPlayerProfiles)
			{
				InputIconsLogger.LogError("InputIcons: Invalid player profile indices for copying");
				return;
			}
			if (fromProfile == toProfile)
			{
				InputIconsLogger.LogWarning("InputIcons: Cannot copy profile to itself");
				return;
			}
			Dictionary<string, string> dictionary = LoadBindingsFromPlayerProfile(fromProfile);
			if (dictionary.Count == 0)
			{
				InputIconsLogger.LogWarning($"InputIcons: Source profile {fromProfile} has no bindings to copy");
				return;
			}
			OverrideBindingDataWrapperClass overrideBindingDataWrapperClass = new OverrideBindingDataWrapperClass();
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				overrideBindingDataWrapperClass.bindingList.Add(new OverrideBindingData(item.Key, item.Value));
			}
			try
			{
				string text = JsonUtility.ToJson(overrideBindingDataWrapperClass, prettyPrint: true);
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					File.WriteAllText(GetRebindsFilePath(toProfile), text);
				}
				else
				{
					PlayerPrefs.SetString(GetPlayerPrefsKey(toProfile), text);
					PlayerPrefs.Save();
				}
				InputIconsLogger.Log($"InputIcons: Copied {dictionary.Count} bindings from profile {fromProfile} to profile {toProfile}");
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("InputIcons: Exception copying player profile: " + ex.Message);
			}
		}

		public void DeletePlayerProfile(int profileIndex)
		{
			if (profileIndex < 0 || profileIndex >= settings.maxPlayerProfiles)
			{
				InputIconsLogger.LogError($"InputIcons: Invalid player profile index {profileIndex}");
				return;
			}
			if (profileIndex == 0)
			{
				InputIconsLogger.LogWarning("InputIcons: Cannot delete the default player profile (profile 0)");
				return;
			}
			try
			{
				bool flag = false;
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					string rebindsFilePath = GetRebindsFilePath(profileIndex);
					if (File.Exists(rebindsFilePath))
					{
						File.Delete(rebindsFilePath);
						flag = true;
					}
				}
				else
				{
					string playerPrefsKey = GetPlayerPrefsKey(profileIndex);
					if (PlayerPrefs.HasKey(playerPrefsKey))
					{
						PlayerPrefs.DeleteKey(playerPrefsKey);
						PlayerPrefs.Save();
						flag = true;
					}
				}
				if (flag)
				{
					InputIconsLogger.Log($"InputIcons: Deleted player profile {profileIndex}");
					if (settings.currentPlayerProfile == profileIndex)
					{
						SwitchToPlayerProfile(0);
					}
				}
				else
				{
					InputIconsLogger.LogWarning($"InputIcons: Player profile {profileIndex} does not exist");
				}
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError($"InputIcons: Exception deleting player profile {profileIndex}: {ex.Message}");
			}
		}

		public List<int> GetExistingPlayerProfiles()
		{
			List<int> list = new List<int>();
			if (!settings.enableMultiPlayerProfiles)
			{
				bool flag = false;
				if ((settings.rebindStorageMethod != InputIconsManagerSO.RebindStorageMethod.JsonFile) ? (PlayerPrefs.HasKey(GetPlayerPrefsKey(0)) || PlayerPrefs.HasKey(PLAYERPREFS_KEY)) : (File.Exists(GetRebindsFilePath(0)) || PlayerPrefs.HasKey(PLAYERPREFS_KEY)))
				{
					list.Add(0);
				}
				return list;
			}
			for (int i = 0; i < settings.maxPlayerProfiles; i++)
			{
				bool flag2 = false;
				if ((settings.rebindStorageMethod != InputIconsManagerSO.RebindStorageMethod.JsonFile) ? PlayerPrefs.HasKey(GetPlayerPrefsKey(i)) : File.Exists(GetRebindsFilePath(i)))
				{
					list.Add(i);
				}
			}
			return list;
		}

		public string GetPlayerProfileInfo()
		{
			string text = $"Storage Method: {settings.rebindStorageMethod}\n";
			text = text + "Multi-Player Profiles: " + (settings.enableMultiPlayerProfiles ? "Enabled" : "Disabled") + "\n";
			text += $"Current Profile: {settings.currentPlayerProfile}\n";
			text += $"Max Profiles: {settings.maxPlayerProfiles}\n";
			List<int> existingPlayerProfiles = GetExistingPlayerProfiles();
			text = text + "Existing Profiles: " + string.Join(", ", existingPlayerProfiles) + "\n\n";
			foreach (int item in existingPlayerProfiles)
			{
				Dictionary<string, string> dictionary = LoadBindingsFromPlayerProfile(item);
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					string rebindsFilePath = GetRebindsFilePath(item);
					if (File.Exists(rebindsFilePath))
					{
						FileInfo fileInfo = new FileInfo(rebindsFilePath);
						text += $"Profile {item}: {dictionary.Count} bindings, {fileInfo.Length} bytes, modified {fileInfo.LastWriteTime}\n";
					}
				}
				else
				{
					string playerPrefsKey = GetPlayerPrefsKey(item);
					if (PlayerPrefs.HasKey(playerPrefsKey))
					{
						string text2 = PlayerPrefs.GetString(playerPrefsKey);
						text += $"Profile {item}: {dictionary.Count} bindings, {text2.Length} characters in PlayerPrefs\n";
					}
				}
			}
			return text;
		}

		public string GetRebindsFilePath(int playerProfile = -1)
		{
			if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
			{
				string text = Path.Combine(Application.persistentDataPath, REBINDS_FOLDER_NAME);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				if (settings.enableMultiPlayerProfiles)
				{
					int num = ((playerProfile >= 0) ? playerProfile : settings.currentPlayerProfile);
					string text2 = Path.Combine(text, PROFILE_FOLDER_NAME);
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string path = PROFILE_FILE_PREFIX + num + PROFILE_FILE_SUFFIX;
					return Path.Combine(text2, path);
				}
				return Path.Combine(text, REBINDS_FILE_NAME);
			}
			return "";
		}

		public string GetPlayerPrefsKey(int playerProfile = -1)
		{
			if (settings.enableMultiPlayerProfiles)
			{
				int num = ((playerProfile >= 0) ? playerProfile : settings.currentPlayerProfile);
				return PLAYERPREFS_KEY + num;
			}
			return PLAYERPREFS_KEY;
		}

		private OverrideBindingDataWrapperClass CollectCurrentBindings()
		{
			OverrideBindingDataWrapperClass overrideBindingDataWrapperClass = new OverrideBindingDataWrapperClass();
			foreach (InputActionAsset usedActionAsset in settings.usedActionAssets)
			{
				foreach (InputActionMap actionMap in usedActionAsset.actionMaps)
				{
					foreach (InputBinding binding in actionMap.bindings)
					{
						if (binding.overridePath != null)
						{
							string bindingId = actionMap.name + "/" + binding.id.ToString();
							overrideBindingDataWrapperClass.bindingList.Add(new OverrideBindingData(bindingId, binding.overridePath));
						}
					}
				}
			}
			return overrideBindingDataWrapperClass;
		}
	}
}
