using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace InputIcons
{
	[CreateAssetMenu(fileName = "InputIconsManager", menuName = "Input Icons/Input Icons Manager", order = 504)]
	public class InputIconsManagerSO : ScriptableObject
	{
		public enum DisplayType
		{
			Sprites,
			Text,
			TextInBrackets
		}

		public enum TextDisplayLanguage
		{
			EnglishOnly,
			SystemLanguage
		}

		[Serializable]
		public struct ActionRenamingStruct
		{
			public string originalString;

			public string outputString;
		}

		public enum GamepadIconDisplaySetting
		{
			LastUsed,
			FirstConnected
		}

		public enum TextUpdateOptions
		{
			SearchAndUpdate,
			ViaInputIconsTextComponents
		}

		public enum RebindBehaviour
		{
			OverrideExisting,
			CancelOverrideIfBindingAlreadyExists,
			AlwaysApplyAndKeepOtherBindings
		}

		public enum RebindStorageMethod
		{
			[Tooltip("Store rebinds in JSON files (no size limits, human readable, recommended for complex games)")]
			JsonFile,
			[Tooltip("Store rebinds in PlayerPrefs (legacy default - compatible with platform sync)")]
			PlayerPrefs
		}

		public delegate void OnInputUsersChanged();

		public delegate void OnControlsChanged(InputDevice inputDevice);

		public delegate void OnBindingsChanged();

		public class LocalMultiplayerManagement
		{
			public class InputIconsLocalMultiplayerData
			{
				public int playerID;

				public InputDeviceDescription deviceIdentifier;

				public InputDevice device;

				public string controlSchemeName = "";

				public InputIconsLocalMultiplayerData(int playerID, InputDeviceDescription deviceIdentifier, InputDevice device)
				{
					this.playerID = playerID;
					this.deviceIdentifier = deviceIdentifier;
					this.device = device;
				}

				public void SetControlSchemeName(string controlSchemeName)
				{
					this.controlSchemeName = controlSchemeName;
				}
			}

			public Dictionary<int, InputIconsLocalMultiplayerData> inputUsers = new Dictionary<int, InputIconsLocalMultiplayerData>();

			public int AssignDeviceToPlayer(int playerID, InputDevice device, bool tryToReassign)
			{
				bool flag = false;
				if (tryToReassign)
				{
					flag = TryReassignDevice(device);
				}
				if (!flag)
				{
					inputUsers[playerID] = new InputIconsLocalMultiplayerData(playerID, device.description, device);
					onInputUsersChanged?.Invoke();
				}
				return playerID;
			}

			public bool TryReassignDevice(InputDevice reconnectedDevice)
			{
				foreach (KeyValuePair<int, InputIconsLocalMultiplayerData> inputUser in inputUsers)
				{
					if (inputUser.Value.deviceIdentifier == reconnectedDevice.description)
					{
						inputUser.Value.device = reconnectedDevice;
						inputUser.Value.deviceIdentifier = reconnectedDevice.description;
						onInputUsersChanged?.Invoke();
						return true;
					}
				}
				return false;
			}

			public void UnassignDeviceFromPlayer(int playerID)
			{
				if (inputUsers.ContainsKey(playerID))
				{
					inputUsers[playerID].device = null;
					onInputUsersChanged?.Invoke();
				}
			}

			public bool PlayerHasNoDevice(int playerID)
			{
				foreach (KeyValuePair<int, InputIconsLocalMultiplayerData> inputUser in inputUsers)
				{
					if (inputUser.Value.playerID == playerID && inputUser.Value.device == null)
					{
						return true;
					}
					_ = inputUser.Value.playerID;
				}
				return false;
			}

			public int GetPlayerIDForDevice(InputDevice device)
			{
				foreach (KeyValuePair<int, InputIconsLocalMultiplayerData> inputUser in inputUsers)
				{
					if (inputUser.Value.deviceIdentifier == device.description)
					{
						return inputUser.Value.playerID;
					}
				}
				return -1;
			}

			public InputDevice GetDeviceForPlayer(int playerID)
			{
				if (inputUsers.ContainsKey(playerID))
				{
					return inputUsers[playerID].device;
				}
				return null;
			}

			public string GetControlSchemeForPlayer(int playerID)
			{
				if (inputUsers.ContainsKey(playerID))
				{
					return inputUsers[playerID].controlSchemeName;
				}
				return "";
			}

			public bool SetControlSchemeForPlayer(int playerID, string controlSchemeName)
			{
				if (inputUsers.ContainsKey(playerID))
				{
					inputUsers[playerID].SetControlSchemeName(controlSchemeName);
					return true;
				}
				return false;
			}
		}

		public bool isActualManager = true;

		public InputIconSetConfiguratorSO iconSetConfiguratorSO;

		public List<InputActionAsset> usedActionAssets;

		public List<string> controlSchemeNames_Keyboard;

		public List<string> controlSchemeNames_Gamepad;

		[Header("Display Options")]
		public bool autoShowAndHideCursor;

		[Tooltip("If true, will display 'WASD or Arrowkeys' in <style=Move> for example. If false, will only display WASD (or the first option set in the Input Action Asset).")]
		public bool showAllInputOptionsInStyles;

		public bool tintingEnabled;

		public string openingTag = "";

		public string closingTag = "";

		public string multipleInputsDelimiter = " <size=80%>or</size> ";

		public string compositeInputDelimiter = ", ";

		public string textDisplayForUnboundActions = "Unbound";

		public DisplayType displayType;

		public TextDisplayLanguage textDisplayLanguage;

		public bool saveAndLoadSelectedTextDisplayLanguage;

		private const string TEXT_DISPLAY_LANGUAGE_PREFSTRING = "II_LanguageType";

		public List<ActionRenamingStruct> actionNameRenamings = new List<ActionRenamingStruct>();

		[Header("Device Detection")]
		public InputIconsUtility.DeviceType defaultStartDeviceType = InputIconsUtility.DeviceType.KeyboardAndMouse;

		public GamepadIconDisplaySetting gamepadIconDisplaySetting;

		public float deviceChangeDelay = 0.3f;

		public float minGamepadStickMagnitudeForChange = 0.25f;

		public bool showFallbackSpritesOnJoystick;

		public TextUpdateOptions textUpdateOptions;

		public bool automaticStyleSheetUpdatingEnabled;

		public RebindBehaviour rebindBehaviour;

		public bool checkOnlySameActionMapsOnBindingRebound = true;

		public bool loadAndSaveInputBindingOverrides = true;

		[Tooltip("Choose where to store rebind data. PlayerPrefs maintains compatibility and may sync with platform services. JsonFile offers unlimited size and human readability.")]
		public RebindStorageMethod rebindStorageMethod;

		[Header("Player Profiles")]
		[Tooltip("Enable multiple player rebind profiles. Each player can have their own custom bindings.")]
		public bool enableMultiPlayerProfiles;

		[Tooltip("Current active player profile. Profile 0 is the default/main profile.")]
		public int currentPlayerProfile;

		[Tooltip("Maximum number of player profiles supported.")]
		public int maxPlayerProfiles = 4;

		[Header("Font Support")]
		public bool isUsingFonts;

		public string TEXTMESHPRO_SPRITEASSET_FOLDERPATH = "Assets/TextMesh Pro/Resources/Sprite Assets/";

		public string TEXTMESHPRO_FONTASSET_FOLDERPATH = "Assets/TextMesh Pro/Resources/Fonts & Materials/";

		[Header("Developer Options")]
		public bool useCompressionForCreatedAssets = true;

		public bool loggingEnabled = true;

		private static bool _initializationLoggingEnabled = true;

		public static string TEXT_TAG_VALUE = "<inputaction>";

		public static string TEXT_OPENING_TAG_VALUE = "";

		public static string TEXT_CLOSING_TAG_VALUE = "";

		private InputIconsDeviceManager deviceManager;

		private InputIconsStyleManager styleManager;

		private InputIconsRebindManager rebindManager;

		private InputIconsPlayerProfileManager playerProfileManager;

		public static InputDevice inputDeviceToChangeTo;

		public List<InputIconsUtility.InputStyleData> inputStyleKeyboardDataList;

		public List<InputIconsUtility.InputStyleData> inputStyleGamepadDataList;

		private static readonly List<InputIconsText> activeTexts = new List<InputIconsText>();

		public static LocalMultiplayerManagement localMultiplayerManagement = new LocalMultiplayerManagement();

		public static OnInputUsersChanged onInputUsersChanged;

		public static OnControlsChanged onControlsChanged;

		public static OnBindingsChanged onBindingsChanged;

		private static InputIconsManagerSO instance;

		public static InputIconsManagerSO Instance
		{
			get
			{
				if (instance == null)
				{
					InputIconsManagerSO[] source = Resources.LoadAll<InputIconsManagerSO>("InputIcons");
					instance = source.FirstOrDefault((InputIconsManagerSO m) => m.isActualManager);
					if (instance == null)
					{
						instance = source.FirstOrDefault((InputIconsManagerSO m) => m.isActualManager);
					}
					if (instance == null)
					{
						InputIconsManagerSO[] source2 = (from m in Resources.LoadAll<InputIconsManagerSO>("")
							where m.name == "InputIconsManager"
							select m).ToArray();
						instance = source2.FirstOrDefault((InputIconsManagerSO m) => m.isActualManager) ?? source2.FirstOrDefault();
					}
					if (instance == null)
					{
						instance = Resources.LoadAll<InputIconsManagerSO>("").FirstOrDefault((InputIconsManagerSO m) => m.isActualManager);
					}
					if (instance == null)
					{
						InputIconsManagerSO[] array = FindAllManagers();
						instance = array.FirstOrDefault((InputIconsManagerSO m) => m.isActualManager);
						if (instance != null)
						{
							InputIconsLogger.LogWarning("InputIconsManager with isActualManager found outside Resources folder. Please move it to Resources/InputIcons/ folder.");
						}
						else if (array.Length != 0)
						{
							instance = array.FirstOrDefault();
							if (instance != null)
							{
								InputIconsLogger.LogWarning("No InputIconsManager with 'isActualManager = true' found. Setting first available manager as actual manager.");
								instance.isActualManager = true;
							}
						}
					}
					if (instance == null)
					{
						Debug.LogWarning("No InputIconsManager found in project, creating new one...");
						if (instance == null)
						{
							Debug.LogError("Failed to create new InputIconsManager.");
							return null;
						}
						instance.isActualManager = true;
						instance.Initialize();
					}
					else
					{
						instance.isActualManager = true;
						instance.Initialize();
					}
				}
				return instance;
			}
			set
			{
				instance = value;
			}
		}

		public static bool IsLoggingEnabled
		{
			get
			{
				if (instance != null && instance.isActualManager)
				{
					return instance.loggingEnabled;
				}
				return _initializationLoggingEnabled;
			}
		}

		public static event Action onStylesPrepared;

		public static event Action onStylesAddedToStyleSheet;

		public static event Action onBeforeStyleSheetUpdated;

		public static event Action onNewBindingsSaved;

		public static event Action onBindingsLoaded;

		public static event Action onBindingsReset;

		public static event Action onStyleSheetsUpdated;

		public static event Action onBindingsChangeStart;

		public static event Action onBindingsChangeCanceled;

		public static event Action onBindingsChangeCompleted;

		private static InputIconsManagerSO CreateNewInputIconsManager()
		{
			InputIconsManagerSO inputIconsManagerSO = ScriptableObject.CreateInstance<InputIconsManagerSO>();
			inputIconsManagerSO.isActualManager = true;
			inputIconsManagerSO.Initialize();
			InputIconsLogger.LogWarning("Created runtime-only InputIconsManager (not saved to disk). Please create one in the editor.");
			return inputIconsManagerSO;
		}

		private static bool IsImportingSafely()
		{
			return false;
		}

		private static InputIconsManagerSO[] FindAllManagers()
		{
			return new InputIconsManagerSO[0];
		}

		private void Awake()
		{
			if (isActualManager && instance == null)
			{
				instance = this;
			}
		}

		private void OnEnable()
		{
			if (isActualManager)
			{
				Instance = this;
				Instance.Initialize();
				onNewBindingsSaved += UpdateAllRegisteredInputActionAssetsForRebinding;
				onBindingsReset += ResetRegisteredInputActionAssetsForRebinding;
				onControlsChanged = (OnControlsChanged)Delegate.Combine(onControlsChanged, new OnControlsChanged(HandleControlsChanged));
			}
		}

		private void OnDisable()
		{
			if (isActualManager)
			{
				try
				{
					deviceManager?.Cleanup();
					styleManager?.Cleanup();
					rebindManager?.Cleanup();
					playerProfileManager?.Cleanup();
					InputSystem.onEvent -= new Action<InputEventPtr, InputDevice>(OnInputSystemEvent);
				}
				catch (Exception ex)
				{
					InputIconsLogger.LogWarning("Error during cleanup: " + ex.Message);
				}
				onNewBindingsSaved -= UpdateAllRegisteredInputActionAssetsForRebinding;
				onBindingsReset -= ResetRegisteredInputActionAssetsForRebinding;
				onControlsChanged = (OnControlsChanged)Delegate.Remove(onControlsChanged, new OnControlsChanged(HandleControlsChanged));
			}
		}

		private void InitializeManagers()
		{
			try
			{
				if (deviceManager == null)
				{
					deviceManager = new InputIconsDeviceManager(this);
					deviceManager.OnControlsChanged += delegate(InputDevice device)
					{
						onControlsChanged?.Invoke(device);
						deviceManager.HandleControlsChanged(device);
					};
				}
				if (styleManager == null)
				{
					styleManager = new InputIconsStyleManager(this);
					styleManager.OnStylesPrepared += delegate
					{
						InputIconsManagerSO.onStylesPrepared?.Invoke();
					};
					styleManager.OnStylesAddedToStyleSheet += delegate
					{
						InputIconsManagerSO.onStylesAddedToStyleSheet?.Invoke();
					};
					styleManager.OnBeforeStyleSheetUpdated += delegate
					{
						InputIconsManagerSO.onBeforeStyleSheetUpdated?.Invoke();
					};
					styleManager.OnStyleSheetsUpdated += delegate
					{
						InputIconsManagerSO.onStyleSheetsUpdated?.Invoke();
					};
				}
				if (playerProfileManager == null)
				{
					playerProfileManager = new InputIconsPlayerProfileManager(this);
				}
				if (rebindManager == null)
				{
					rebindManager = new InputIconsRebindManager(this, playerProfileManager);
					rebindManager.OnNewBindingsSaved += delegate
					{
						InputIconsManagerSO.onNewBindingsSaved?.Invoke();
					};
					rebindManager.OnBindingsLoaded += delegate
					{
						InputIconsManagerSO.onBindingsLoaded?.Invoke();
					};
					rebindManager.OnBindingsReset += delegate
					{
						InputIconsManagerSO.onBindingsReset?.Invoke();
					};
					rebindManager.OnBindingsChangeStart += delegate
					{
						InputIconsManagerSO.onBindingsChangeStart?.Invoke();
					};
					rebindManager.OnBindingsChangeCanceled += delegate
					{
						InputIconsManagerSO.onBindingsChangeCanceled?.Invoke();
					};
					rebindManager.OnBindingsChangeCompleted += delegate
					{
						InputIconsManagerSO.onBindingsChangeCompleted?.Invoke();
					};
				}
				InputIconsKeyboardProcessor.ClearCache();
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("Failed to initialize managers: " + ex.Message);
			}
		}

		public void Initialize()
		{
			if (!isActualManager)
			{
				return;
			}
			try
			{
				InitializeManagers();
				deviceManager?.Initialize();
				styleManager?.Initialize();
				rebindManager?.Initialize();
				playerProfileManager?.Initialize();
				InputSystem.onEvent += new Action<InputEventPtr, InputDevice>(OnInputSystemEvent);
				if (saveAndLoadSelectedTextDisplayLanguage)
				{
					LoadLanguageType();
				}
				else
				{
					DeleteLanguagePlayerPref();
				}
				ForceUpdateStyleData();
				RefreshCurrentInputDeviceSprites();
				if (Application.isPlaying)
				{
					ShowDeviceIconsBasedOnSettings();
				}
			}
			catch (Exception ex)
			{
				InputIconsLogger.LogError("Failed to initialize InputIconsManager: " + ex.Message);
			}
		}

		public static void DeleteLanguagePlayerPref()
		{
			PlayerPrefs.DeleteKey("II_LanguageType");
		}

		public static void LoadLanguageType()
		{
			int defaultValue = ((Instance.textDisplayLanguage == TextDisplayLanguage.SystemLanguage) ? 1 : 0);
			SetDisplayLanguageType((TextDisplayLanguage)PlayerPrefs.GetInt("II_LanguageType", defaultValue));
		}

		public static void SetDisplayLanguageType(TextDisplayLanguage displayType)
		{
			Instance.textDisplayLanguage = displayType;
			InputIconsKeyboardProcessor.CheckForLayoutChange(forceLayoutChange: true);
			PlayerPrefs.SetInt("II_LanguageType", (int)displayType);
		}

		public static InputDevice GetCurrentInputDevice()
		{
			return Instance?.deviceManager?.GetCurrentInputDevice();
		}

		public static bool CurrentInputDeviceIsKeyboard()
		{
			return Instance?.deviceManager?.CurrentInputDeviceIsKeyboard() == true;
		}

		public static bool CurrentInputDeviceIsGamepad()
		{
			return Instance?.deviceManager?.CurrentInputDeviceIsGamepad() == true;
		}

		public static void SetCurrentInputDevice(InputDevice device)
		{
			Instance?.deviceManager?.SetCurrentInputDevice(device);
		}

		public static bool DeviceIsKeyboardOrMouse(InputDevice device)
		{
			return InputIconsDeviceManager.DeviceIsKeyboardOrMouse(device);
		}

		public static void ShowDeviceIconsBasedOnSettings()
		{
			if (Instance == null)
			{
				return;
			}
			InputIconsUtility.DeviceType deviceType = Instance.defaultStartDeviceType;
			if (deviceType == InputIconsUtility.DeviceType.Auto)
			{
				return;
			}
			if (Application.isPlaying)
			{
				if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
				{
					InputIconsLogger.Log("show preferred device type ... keyboard and mouse");
					II_ShowDeviceIconsAfterDelay.Instance?.ShowKeyboardIconsAfterDelay();
				}
				if (deviceType == InputIconsUtility.DeviceType.Gamepad)
				{
					InputIconsLogger.Log("show preferred device type ... gamepad");
					II_ShowDeviceIconsAfterDelay.Instance?.ShowGamepadIconsAfterDelay();
				}
			}
			else
			{
				if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
				{
					ShowKeyboardIconsIfKeyboardAvailable();
				}
				if (deviceType == InputIconsUtility.DeviceType.Gamepad)
				{
					ShowGamepadIconsIfGamepadAvailable();
				}
			}
		}

		public static void ShowGamepadIconsIfGamepadAvailable()
		{
			Instance?.deviceManager?.ShowGamepadIconsIfGamepadAvailable();
		}

		public static void ShowKeyboardIconsIfKeyboardAvailable()
		{
			Instance?.deviceManager?.ShowKeyboardIconsIfKeyboardAvailable();
		}

		public static void RefreshCurrentInputDeviceSprites()
		{
			Instance?.deviceManager?.RefreshCurrentInputDeviceSprites();
		}

		public static void RequestDeviceDisplayChange(InputDevice device)
		{
			Instance?.deviceManager?.RequestDeviceDisplayChange(device);
		}

		public static void CancelRequestedDeviceDisplayChange()
		{
			Instance?.deviceManager?.CancelRequestedDeviceDisplayChange();
		}

		public static void SetDeviceAndRefreshDisplayedIcons(InputDevice device)
		{
			Instance?.deviceManager?.SetDeviceAndRefreshDisplayedIcons(device);
		}

		public static void SetDeviceAndRefreshDisplayedIcons(InputIconSetConfiguratorSO.InputIconsDevice inputIconsDevice)
		{
			Instance?.deviceManager?.SetDeviceAndRefreshDisplayedIcons(inputIconsDevice);
		}

		public static void UpdatePromptDisplayBehavioursManually()
		{
			Instance?.deviceManager?.UpdatePromptDisplayBehavioursManually();
		}

		public static void StartUpdatingIconsBehaviour()
		{
			Instance?.deviceManager?.StartUpdatingIconsBehaviour();
		}

		public static void StopUpdatingIconsBehaviour()
		{
			Instance?.deviceManager?.StopUpdatingIconsBehaviour();
		}

		private void HandleControlsChanged(InputDevice inputDevice)
		{
			deviceManager?.HandleControlsChanged(inputDevice);
		}

		private void OnInputSystemEvent(InputEventPtr eventPtr, InputDevice device)
		{
			if (device is Keyboard && CurrentInputDeviceIsKeyboard())
			{
				InputIconsKeyboardProcessor.CheckForLayoutChange(forceLayoutChange: false);
			}
		}

		public void CreateInputStyleData(bool updateStyleSheet = true)
		{
			styleManager?.CreateInputStyleData(updateStyleSheet);
		}

		public void UpdateInputStyleData()
		{
			styleManager?.UpdateInputStyleData();
		}

		public void ForceUpdateStyleData()
		{
			styleManager?.ForceUpdateStyleData();
		}

		public void ClearStyleLists()
		{
			styleManager?.ClearStyleLists();
		}

		public string GetCustomStyleTag(InputIconsUtility.InputStyleData styleData)
		{
			return styleManager?.GetCustomStyleTag(styleData) ?? "";
		}

		public static string GetCustomStyleTag(InputAction action, InputBinding binding)
		{
			if (Instance?.styleManager == null)
			{
				return "";
			}
			if (Instance.showAllInputOptionsInStyles)
			{
				switch (Instance.displayType)
				{
				case DisplayType.Sprites:
					return GetSpriteStyleTag(action, binding);
				case DisplayType.Text:
					return GetHumanReadableString(action, binding);
				case DisplayType.TextInBrackets:
					return "[" + GetHumanReadableString(action, binding) + "]";
				}
			}
			else
			{
				switch (Instance.displayType)
				{
				case DisplayType.Sprites:
					return GetSpriteStyleTagSingle(action, binding);
				case DisplayType.Text:
					return GetHumanReadableStringSingle(action, binding);
				case DisplayType.TextInBrackets:
					return "[" + GetHumanReadableStringSingle(action, binding) + "]";
				}
			}
			return "";
		}

		public static InputIconsUtility.InputStyleData GetInputStyleData(string bindingName, int IdInBindings = 0)
		{
			return Instance?.styleManager?.GetInputStyleData(bindingName, IdInBindings);
		}

		public static InputIconsUtility.InputStyleData GetInputStyleDataSpecific(string bindingName, bool gamepad, int IdInBindings = 0)
		{
			return Instance?.styleManager?.GetInputStyleDataSpecific(bindingName, gamepad, IdInBindings);
		}

		public List<string> GetAllBindingNames()
		{
			return styleManager?.GetAllBindingNames() ?? new List<string>();
		}

		public static void UpdateTMProStyleSheetWithUsedPlayerInputs()
		{
			Instance?.styleManager?.UpdateTMProStyleSheetWithUsedPlayerInputs();
		}

		public static void UpdateStyleData()
		{
			Instance?.styleManager?.CreateInputStyleData();
		}

		public static void RemoveAllStyleSheetEntries()
		{
			Instance?.styleManager?.RemoveAllStyleSheetEntries();
		}

		public static int PrepareAddingInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			return (Instance?.styleManager?.PrepareAddingInputStyles(inputStyles)).GetValueOrDefault();
		}

		public static int AddInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			return (Instance?.styleManager?.AddInputStyles(inputStyles)).GetValueOrDefault();
		}

		public static string GetBindingName(InputAction action, InputBinding binding)
		{
			string text = action.actionMap.name + "/" + action.name;
			if (!binding.isComposite)
			{
				text = text + "/" + binding.name;
			}
			return text;
		}

		public static string GetSpriteStyleTag(InputAction action, InputBinding binding)
		{
			InputIconsUtility.InputStyleData inputStyleData = GetInputStyleData(GetBindingName(action, binding));
			if (inputStyleData == null)
			{
				return "";
			}
			return inputStyleData.inputStyleString;
		}

		public static string GetSpriteStyleTagSingle(string bindingName)
		{
			InputIconsUtility.InputStyleData inputStyleData = GetInputStyleData(bindingName);
			if (inputStyleData == null)
			{
				return "";
			}
			return inputStyleData.inputStyleString_singleInput;
		}

		public static string GetSpriteStyleTagSingle(InputAction action, InputBinding binding)
		{
			InputIconsUtility.InputStyleData inputStyleData = GetInputStyleData(GetBindingName(action, binding));
			if (inputStyleData == null)
			{
				return "";
			}
			return inputStyleData.inputStyleString_singleInput;
		}

		public static string GetHumanReadableString(InputAction action, InputBinding binding)
		{
			InputIconsUtility.InputStyleData inputStyleData = GetInputStyleData(GetBindingName(action, binding));
			if (inputStyleData == null)
			{
				return "";
			}
			return inputStyleData.humanReadableString;
		}

		public static string GetHumanReadableStringSingle(InputAction action, InputBinding binding)
		{
			InputIconsUtility.InputStyleData inputStyleData = GetInputStyleData(GetBindingName(action, binding));
			if (inputStyleData == null)
			{
				return "";
			}
			return inputStyleData.humanReadableString_singleInput;
		}

		public static void SaveUserBindings(bool forced = false)
		{
			Instance?.rebindManager?.SaveUserBindings(forced);
		}

		public static void LoadUserRebinds()
		{
			Instance?.rebindManager?.LoadUserRebinds();
		}

		public static Dictionary<string, string> GetSavedBindingOverrides()
		{
			return Instance?.rebindManager?.GetSavedBindingOverrides() ?? new Dictionary<string, string>();
		}

		public static void ApplyBindingOverridesToInputActionAssets(InputAction action, int bindingIndex, string overridePath)
		{
			Instance?.rebindManager?.ApplyBindingOverridesToInputActionAssets(action, bindingIndex, overridePath);
		}

		public static void SetOverridesEmpty(InputActionMap map, string overridePath, InputBinding bindingException)
		{
			Instance?.rebindManager?.SetOverridesEmpty(map, overridePath, bindingException);
		}

		public static void RegisterInputActionAssetForRebinding(InputActionAsset inputActionAsset)
		{
			Instance?.rebindManager?.RegisterInputActionAssetForRebinding(inputActionAsset);
		}

		public static void UnregisterInputActionAssetForRebinding(InputActionAsset inputActionAsset)
		{
			Instance?.rebindManager?.UnregisterInputActionAssetForRebinding(inputActionAsset);
		}

		public static void UpdateAllRegisteredInputActionAssetsForRebinding()
		{
			Instance?.rebindManager?.UpdateAllRegisteredInputActionAssetsForRebinding();
		}

		public static void UpdateRegisteredInputActionAssetsForRebinding(InputActionAsset asset, Dictionary<string, string> overrides = null)
		{
			Instance?.rebindManager?.UpdateRegisteredInputActionAssetsForRebinding(asset, overrides);
		}

		public static void ResetRegisteredInputActionAssetsForRebinding()
		{
			Instance?.rebindManager?.ResetRegisteredInputActionAssetsForRebinding();
		}

		public static void ResetAllBindings()
		{
			Instance?.rebindManager?.ResetAllBindings();
		}

		public static void ResetBindingsOfAsset(InputActionAsset asset)
		{
			Instance?.rebindManager?.ResetBindingsOfAsset(asset);
			onBindingsChanged?.Invoke();
		}

		public static void OnInputBindingsChangeStarted()
		{
			Instance?.rebindManager?.OnInputBindingsChangeStarted();
		}

		public static void OnInputBindingsChangeCanceled()
		{
			Instance?.rebindManager?.OnInputBindingsChangeCanceled();
		}

		public static void OnInputBindingsChangeCompleted()
		{
			Instance?.rebindManager?.OnInputBindingsChangeCompleted();
		}

		public static void HandleInputBindingsChanged()
		{
			if (!(Instance == null))
			{
				Instance.CreateInputStyleData();
				onBindingsChanged?.Invoke();
				InputIconsUtility.RefreshAllTMProUGUIObjects();
			}
		}

		public static void SwitchToPlayerProfile(int profileIndex)
		{
			Instance?.playerProfileManager?.SwitchToPlayerProfile(profileIndex);
			RefreshCurrentInputDeviceSprites();
			InputIconsUtility.RefreshAllTMProUGUIObjects();
			UpdatePromptDisplayBehavioursManually();
		}

		public static void SaveBindingsToPlayerProfile(int profileIndex)
		{
			Instance?.playerProfileManager?.SaveBindingsToPlayerProfile(profileIndex);
		}

		public static Dictionary<string, string> LoadBindingsFromPlayerProfile(int profileIndex)
		{
			return Instance?.playerProfileManager?.LoadBindingsFromPlayerProfile(profileIndex) ?? new Dictionary<string, string>();
		}

		public static void CopyPlayerProfile(int fromProfile, int toProfile)
		{
			Instance?.playerProfileManager?.CopyPlayerProfile(fromProfile, toProfile);
		}

		public static void DeletePlayerProfile(int profileIndex)
		{
			Instance?.playerProfileManager?.DeletePlayerProfile(profileIndex);
		}

		public static List<int> GetExistingPlayerProfiles()
		{
			return Instance?.playerProfileManager?.GetExistingPlayerProfiles() ?? new List<int>();
		}

		public static string GetPlayerProfileInfo()
		{
			return Instance?.playerProfileManager?.GetPlayerProfileInfo() ?? "Manager not initialized";
		}

		public static string GetActionStringRenaming(string name)
		{
			if (Instance == null)
			{
				return name;
			}
			for (int i = 0; i < Instance.actionNameRenamings.Count; i++)
			{
				if (Instance.actionNameRenamings[i].originalString.ToUpper() == name.ToUpper())
				{
					return Instance.actionNameRenamings[i].outputString.ToUpper();
				}
			}
			return name;
		}

		public static bool IsKeyboardControlScheme(string schemeName)
		{
			if (Instance == null)
			{
				return false;
			}
			foreach (string item in Instance.controlSchemeNames_Keyboard)
			{
				if (item.ToUpper() == schemeName.ToUpper())
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsGamepadControlScheme(string schemeName)
		{
			if (Instance == null)
			{
				return false;
			}
			foreach (string item in Instance.controlSchemeNames_Gamepad)
			{
				if (item.ToUpper() == schemeName.ToUpper())
				{
					return true;
				}
			}
			return false;
		}

		public static bool InputBindingContainsKeyboardControlSchemes(InputBinding binding)
		{
			if (Instance == null)
			{
				return false;
			}
			for (int i = 0; i < Instance.controlSchemeNames_Keyboard.Count; i++)
			{
				if (InputIconsUtility.BindingGroupContainsControlScheme(binding.groups, Instance.controlSchemeNames_Keyboard[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool InputBindingContainsGamepadControlSchemes(InputBinding binding)
		{
			if (Instance == null)
			{
				return false;
			}
			for (int i = 0; i < Instance.controlSchemeNames_Gamepad.Count; i++)
			{
				if (InputIconsUtility.BindingGroupContainsControlScheme(binding.groups, Instance.controlSchemeNames_Gamepad[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static string GetKeyboardControlSchemeName(int keyboardSchemeID)
		{
			if (Instance == null)
			{
				return "";
			}
			if (Instance.controlSchemeNames_Keyboard.Count > keyboardSchemeID && Instance.controlSchemeNames_Keyboard.Count > 0)
			{
				return Instance.controlSchemeNames_Keyboard[keyboardSchemeID];
			}
			return "";
		}

		public static string GetGamepadControlSchemeName(int gamepadSchemeID)
		{
			if (Instance == null)
			{
				return "";
			}
			if (Instance.controlSchemeNames_Gamepad.Count > gamepadSchemeID && Instance.controlSchemeNames_Gamepad.Count > 0)
			{
				return Instance.controlSchemeNames_Gamepad[gamepadSchemeID];
			}
			return "";
		}

		public static int GetKeyboardControlSchemeID(string controlScheme)
		{
			if (Instance == null)
			{
				return 0;
			}
			for (int i = 0; i < Instance.controlSchemeNames_Keyboard.Count; i++)
			{
				if (controlScheme.ToUpper() == Instance.controlSchemeNames_Keyboard[i].ToUpper())
				{
					return i;
				}
			}
			return 0;
		}

		public static int GetGamepadControlSchemeID(string controlScheme)
		{
			if (Instance == null)
			{
				return 0;
			}
			for (int i = 0; i < Instance.controlSchemeNames_Gamepad.Count; i++)
			{
				if (controlScheme.ToUpper() == Instance.controlSchemeNames_Gamepad[i].ToUpper())
				{
					return i;
				}
			}
			return 0;
		}

		public static int GetKeyboardControlSchemeCountOfAction(InputAction action)
		{
			if (Instance == null)
			{
				return 0;
			}
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < action.bindings.Count; i++)
			{
				string[] array = action.bindings[i].groups.Split(';');
				foreach (string text in array)
				{
					if (IsKeyboardControlScheme(text))
					{
						hashSet.Add(text);
					}
				}
			}
			return hashSet.Count;
		}

		public static int GetGamepadControlSchemeCountOfAction(InputAction action)
		{
			if (Instance == null)
			{
				return 0;
			}
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < action.bindings.Count; i++)
			{
				string[] array = action.bindings[i].groups.Split(';');
				foreach (string text in array)
				{
					if (IsGamepadControlScheme(text))
					{
						hashSet.Add(text);
					}
				}
			}
			return hashSet.Count;
		}

		public static void RegisterInputIconsText(InputIconsText inputIconsText)
		{
			activeTexts.Add(inputIconsText);
			inputIconsText.SetDirty();
		}

		public static void UnregisterInputIconsText(InputIconsText inputIconsText)
		{
			activeTexts.Remove(inputIconsText);
		}

		public static void RefreshInputIconsTexts()
		{
			foreach (InputIconsText activeText in activeTexts)
			{
				activeText.SetDirty();
			}
		}

		public static void RegisterInputActionAssetForSaving(InputActionAsset inputActionAsset)
		{
			Instance?.rebindManager?.RegisterInputActionAssetForSaving(inputActionAsset);
		}

		public static void ForceCleanUp()
		{
			Instance?.rebindManager?.Cleanup();
		}
	}
}
