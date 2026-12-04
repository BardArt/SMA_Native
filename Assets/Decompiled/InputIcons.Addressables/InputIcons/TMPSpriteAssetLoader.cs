using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InputIcons
{
	public class TMPSpriteAssetLoader : MonoBehaviour
	{
		[Serializable]
		public enum GamePlatform
		{
			Windows,
			MacOS,
			PlayStation,
			Xbox,
			Switch,
			Android,
			iOS,
			Editor
		}

		[Serializable]
		public class PlatformSpriteAssetConfig
		{
			public List<GamePlatform> platforms = new List<GamePlatform>();

			[Tooltip("This component requires the Addressables package")]
			public List<UnityEngine.Object> spriteAssets = new List<UnityEngine.Object>();

			[Tooltip("Optional friendly name for this config in the inspector")]
			public string configName;
		}

		[Tooltip("Configuration for different platforms")]
		public List<PlatformSpriteAssetConfig> platformConfigs = new List<PlatformSpriteAssetConfig>();

		private List<TMP_SpriteAsset> loadedSpriteAssets = new List<TMP_SpriteAsset>();

		private GamePlatform currentPlatform;

		private void Start()
		{
			LogMissingAddressables();
		}

		private void OnEnable()
		{
			LogMissingAddressables();
		}

		private void LogMissingAddressables()
		{
			Debug.LogWarning("TMPSpriteAssetLoader: Addressables package is required. Please install it via Package Manager and add UNITY_ADDRESSABLES to Scripting Define Symbols in Player Settings.");
			Debug.LogWarning("TMPSpriteAssetLoader: Component disabled due to missing dependency.");
		}
	}
}
