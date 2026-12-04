using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace InputIcons
{
	internal class InputIconsRebindManager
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

		private readonly InputIconsPlayerProfileManager playerProfileManager;

		private static HashSet<InputActionAsset> subscribedAssetsForRebinding = new HashSet<InputActionAsset>();

		private static readonly string PLAYERPREFS_KEY = "II-Rebinds_";

		private static readonly string MIGRATION_COMPLETED_KEY = "II-MigrationCompleted";

		private static HashSet<InputActionAsset> subscribedAssetsForSaving = new HashSet<InputActionAsset>();

		public event Action OnNewBindingsSaved;

		public event Action OnBindingsLoaded;

		public event Action OnBindingsReset;

		public event Action OnBindingsChangeStart;

		public event Action OnBindingsChangeCanceled;

		public event Action OnBindingsChangeCompleted;

		public InputIconsRebindManager(InputIconsManagerSO settings, InputIconsPlayerProfileManager playerProfileManager)
		{
			this.settings = settings;
			this.playerProfileManager = playerProfileManager;
		}

		public void Initialize()
		{
			LoadUserRebinds();
		}

		public Dictionary<string, string> GetSavedBindingOverrides()
		{
			try
			{
				string text = "";
				if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
				{
					string rebindsFilePath = playerProfileManager.GetRebindsFilePath();
					if (File.Exists(rebindsFilePath))
					{
						text = File.ReadAllText(rebindsFilePath);
					}
					else if (settings.currentPlayerProfile == 0 && PlayerPrefs.HasKey(PLAYERPREFS_KEY))
					{
						text = PlayerPrefs.GetString(PLAYERPREFS_KEY);
						InputIconsLogger.LogWarning("InputIcons: Loading rebinds from PlayerPrefs (legacy). Data will be migrated to file on next save.");
					}
				}
				else
				{
					string playerPrefsKey = playerProfileManager.GetPlayerPrefsKey();
					if (PlayerPrefs.HasKey(playerPrefsKey))
					{
						text = PlayerPrefs.GetString(playerPrefsKey);
					}
					else if (settings.currentPlayerProfile == 0 && PlayerPrefs.HasKey(PLAYERPREFS_KEY))
					{
						text = PlayerPrefs.GetString(PLAYERPREFS_KEY);
						if (!string.IsNullOrEmpty(text))
						{
							PlayerPrefs.SetString(playerPrefsKey, text);
							PlayerPrefs.DeleteKey(PLAYERPREFS_KEY);
							PlayerPrefs.Save();
							InputIconsLogger.Log("InputIcons: Migrated PlayerPrefs data to new profile structure.");
						}
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					return new Dictionary<string, string>();
				}
				if (!(JsonUtility.FromJson(text, typeof(OverrideBindingDataWrapperClass)) is OverrideBindingDataWrapperClass overrideBindingDataWrapperClass))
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
				InputIconsLogger.LogError("InputIcons: Exception parsing saved rebinds: " + ex.Message);
				return new Dictionary<string, string>();
			}
		}

		private void SaveBindingsToJsonFile(OverrideBindingDataWrapperClass bindingList)
		{
			try
			{
				string text = JsonUtility.ToJson(bindingList, prettyPrint: true);
				string rebindsFilePath = playerProfileManager.GetRebindsFilePath();
				File.WriteAllText(rebindsFilePath, text);
				if (File.Exists(rebindsFilePath))
				{
					if (File.ReadAllText(rebindsFilePath).Length != text.Length)
					{
						InputIconsLogger.LogError("InputIcons: File save verification failed - data corruption detected!");
					}
				}
				else
				{
					InputIconsLogger.LogError("InputIcons: File save failed - file does not exist after save attempt!");
				}
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("InputIcons: Exception during JSON file save: " + ex.Message);
				try
				{
					SaveBindingsToPlayerPrefs(bindingList);
					InputIconsLogger.LogWarning("InputIcons: Fell back to PlayerPrefs due to file save failure.");
				}
				catch (Exception ex2)
				{
					InputIconsLogger.LogError("InputIcons: Fallback to PlayerPrefs also failed: " + ex2.Message);
				}
			}
		}

		private void SaveBindingsToPlayerPrefs(OverrideBindingDataWrapperClass bindingList)
		{
			try
			{
				string text = JsonUtility.ToJson(bindingList);
				string playerPrefsKey = playerProfileManager.GetPlayerPrefsKey();
				if (text.Length > 30000)
				{
					InputIconsLogger.LogWarning($"InputIcons: Binding data is large ({text.Length} chars). Consider using JsonFile storage method for better reliability.");
				}
				PlayerPrefs.SetString(playerPrefsKey, text);
				PlayerPrefs.Save();
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("InputIcons: Exception during PlayerPrefs save: " + ex.Message);
			}
		}

		private void MigrateFromPlayerPrefsIfNeeded()
		{
			if (settings.rebindStorageMethod != InputIconsManagerSO.RebindStorageMethod.JsonFile || PlayerPrefs.GetInt(MIGRATION_COMPLETED_KEY, 0) == 1)
			{
				return;
			}
			if (!PlayerPrefs.HasKey(PLAYERPREFS_KEY))
			{
				PlayerPrefs.SetInt(MIGRATION_COMPLETED_KEY, 1);
				PlayerPrefs.Save();
				return;
			}
			try
			{
				string rebindsFilePath = playerProfileManager.GetRebindsFilePath();
				if (File.Exists(rebindsFilePath))
				{
					PlayerPrefs.SetInt(MIGRATION_COMPLETED_KEY, 1);
					PlayerPrefs.Save();
					return;
				}
				string text = PlayerPrefs.GetString(PLAYERPREFS_KEY);
				if (!string.IsNullOrEmpty(text) && JsonUtility.FromJson(text, typeof(OverrideBindingDataWrapperClass)) is OverrideBindingDataWrapperClass overrideBindingDataWrapperClass)
				{
					string contents = JsonUtility.ToJson(overrideBindingDataWrapperClass, prettyPrint: true);
					File.WriteAllText(rebindsFilePath, contents);
					InputIconsLogger.Log($"InputIcons: Successfully migrated {overrideBindingDataWrapperClass.bindingList?.Count ?? 0} rebind overrides from PlayerPrefs to file.");
					PlayerPrefs.DeleteKey(PLAYERPREFS_KEY);
				}
				PlayerPrefs.SetInt(MIGRATION_COMPLETED_KEY, 1);
				PlayerPrefs.Save();
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("InputIcons: Exception during PlayerPrefs migration: " + ex.Message);
			}
		}

		public void ApplyBindingOverridesToInputActionAssets(InputAction action, int bindingIndex, string overridePath)
		{
			bool flag = false;
			foreach (InputActionAsset usedActionAsset in settings.usedActionAssets)
			{
				foreach (InputActionMap actionMap in usedActionAsset.actionMaps)
				{
					InputAction inputAction = actionMap.FindAction(action.id);
					if (inputAction != null)
					{
						InputBinding inputBinding = inputAction.bindings[bindingIndex];
						if (inputBinding.overridePath != null && overridePath == null)
						{
							inputAction.RemoveBindingOverride(bindingIndex);
							flag = true;
						}
						else if (inputBinding.overridePath == null && overridePath != null)
						{
							inputAction.ApplyBindingOverride(bindingIndex, overridePath);
							flag = true;
						}
						else if (inputBinding.overridePath != overridePath)
						{
							inputAction.ApplyBindingOverride(bindingIndex, overridePath);
							flag = true;
						}
						break;
					}
				}
			}
			if (flag)
			{
				HandleInputBindingsChanged();
			}
		}

		public void SetOverridesEmpty(InputActionMap map, string overridePath, InputBinding bindingException)
		{
			if (string.IsNullOrEmpty(overridePath))
			{
				return;
			}
			InputAction inputAction = map.FindAction(bindingException.action);
			InputBinding inputBinding = bindingException;
			if (inputAction != null)
			{
				for (int i = 0; i < inputAction.bindings.Count; i++)
				{
					if (inputAction.bindings[i].id == bindingException.id)
					{
						inputBinding = inputAction.bindings[i];
						break;
					}
				}
			}
			ReadOnlyArray<InputBinding> bindings = map.bindings;
			for (int j = 0; j < bindings.Count; j++)
			{
				if (bindings[j].id == bindingException.id || bindings[j].effectivePath != overridePath)
				{
					continue;
				}
				if (inputAction != null)
				{
					InputAction inputAction2 = map.FindAction(bindings[j].action);
					if (inputAction2 != null && !InputIconsUtility.AreTrueBindingDuplicates(inputAction, inputBinding, inputAction2, bindings[j]) && !InputIconsUtility.AreFullCombosDuplicates(inputAction, inputBinding, inputAction2, bindings[j]))
					{
						continue;
					}
				}
				map.ApplyBindingOverride(j, new InputBinding
				{
					overridePath = ""
				});
			}
		}

		public void RegisterInputActionAssetForRebinding(InputActionAsset inputActionAsset)
		{
			subscribedAssetsForRebinding.Add(inputActionAsset);
		}

		public void UnregisterInputActionAssetForRebinding(InputActionAsset inputActionAsset)
		{
			subscribedAssetsForRebinding.Remove(inputActionAsset);
		}

		public void UpdateAllRegisteredInputActionAssetsForRebinding()
		{
			Dictionary<string, string> savedBindingOverrides = GetSavedBindingOverrides();
			subscribedAssetsForRebinding.Remove(null);
			foreach (InputActionAsset item in subscribedAssetsForRebinding)
			{
				UpdateRegisteredInputActionAssetsForRebinding(item, savedBindingOverrides);
			}
		}

		public void UpdateRegisteredInputActionAssetsForRebinding(InputActionAsset asset, Dictionary<string, string> overrides = null)
		{
			if (overrides == null)
			{
				overrides = GetSavedBindingOverrides();
			}
			asset.RemoveAllBindingOverrides();
			foreach (InputActionMap actionMap in asset.actionMaps)
			{
				ReadOnlyArray<InputBinding> bindings = actionMap.bindings;
				for (int i = 0; i < bindings.Count; i++)
				{
					if (overrides.TryGetValue((actionMap.name + "/" + bindings[i].id.ToString()).ToString(), out var value))
					{
						actionMap.ApplyBindingOverride(i, new InputBinding
						{
							overridePath = value
						});
					}
				}
			}
		}

		public void ResetRegisteredInputActionAssetsForRebinding()
		{
			subscribedAssetsForRebinding.Remove(null);
			foreach (InputActionAsset item in subscribedAssetsForRebinding)
			{
				item.RemoveAllBindingOverrides();
			}
		}

		public void ResetAllBindings()
		{
			foreach (InputActionAsset usedActionAsset in settings.usedActionAssets)
			{
				usedActionAsset.RemoveAllBindingOverrides();
			}
			SaveUserBindings(forced: true);
			HandleInputBindingsChanged();
			this.OnBindingsReset?.Invoke();
		}

		public void ResetBindingsOfAsset(InputActionAsset asset)
		{
			asset.RemoveAllBindingOverrides();
			SaveUserBindings(forced: true);
			HandleInputBindingsChanged();
			this.OnBindingsReset?.Invoke();
		}

		public void OnInputBindingsChangeStarted()
		{
			this.OnBindingsChangeStart?.Invoke();
		}

		public void OnInputBindingsChangeCanceled()
		{
			this.OnBindingsChangeCanceled?.Invoke();
		}

		public void OnInputBindingsChangeCompleted()
		{
			this.OnBindingsChangeCompleted?.Invoke();
		}

		private void HandleInputBindingsChanged()
		{
			settings.CreateInputStyleData();
		}

		public void RegisterInputActionAssetForSaving(InputActionAsset inputActionAsset)
		{
			subscribedAssetsForSaving.Add(inputActionAsset);
		}

		public void SaveUserBindings(bool forced = false)
		{
			if (!settings.loadAndSaveInputBindingOverrides && !forced)
			{
				return;
			}
			OverrideBindingDataWrapperClass overrideBindingDataWrapperClass = new OverrideBindingDataWrapperClass();
			HashSet<InputActionAsset> hashSet = new HashSet<InputActionAsset>();
			hashSet.UnionWith(subscribedAssetsForSaving);
			hashSet.UnionWith(settings.usedActionAssets);
			foreach (InputActionAsset item in hashSet)
			{
				foreach (InputActionMap actionMap in item.actionMaps)
				{
					foreach (InputBinding binding in actionMap.bindings)
					{
						if (binding.overridePath != null && !(binding.overridePath == binding.path))
						{
							string bindingId = actionMap.name + "/" + binding.id.ToString();
							overrideBindingDataWrapperClass.bindingList.Add(new OverrideBindingData(bindingId, binding.overridePath));
						}
					}
				}
			}
			if (settings.rebindStorageMethod == InputIconsManagerSO.RebindStorageMethod.JsonFile)
			{
				SaveBindingsToJsonFile(overrideBindingDataWrapperClass);
			}
			else
			{
				SaveBindingsToPlayerPrefs(overrideBindingDataWrapperClass);
			}
			this.OnNewBindingsSaved?.Invoke();
		}

		public void LoadUserRebinds()
		{
			if (!settings.loadAndSaveInputBindingOverrides)
			{
				settings.CreateInputStyleData();
				return;
			}
			MigrateFromPlayerPrefsIfNeeded();
			try
			{
				Dictionary<string, string> savedBindingOverrides = GetSavedBindingOverrides();
				if (savedBindingOverrides.Count > 0)
				{
					HashSet<InputActionAsset> hashSet = new HashSet<InputActionAsset>();
					hashSet.UnionWith(subscribedAssetsForSaving);
					hashSet.UnionWith(settings.usedActionAssets);
					foreach (InputActionAsset item in hashSet)
					{
						foreach (InputActionMap actionMap in item.actionMaps)
						{
							ReadOnlyArray<InputBinding> bindings = actionMap.bindings;
							for (int i = 0; i < bindings.Count; i++)
							{
								string key = actionMap.name + "/" + bindings[i].id.ToString();
								if (savedBindingOverrides.TryGetValue(key, out var value))
								{
									try
									{
										actionMap.ApplyBindingOverride(i, new InputBinding
										{
											overridePath = value
										});
										SetOverridesEmpty(actionMap, value, bindings[i]);
									}
									catch (Exception ex)
									{
										InputIconsLogger.LogError("InputIcons: Exception applying rebind override: " + ex.Message);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				InputIconsLogger.LogError("InputIcons: Exception during rebind load: " + ex2.Message);
			}
			settings.CreateInputStyleData();
			this.OnBindingsLoaded?.Invoke();
		}

		public void Cleanup()
		{
			subscribedAssetsForRebinding.Clear();
			subscribedAssetsForSaving.Clear();
		}
	}
}
