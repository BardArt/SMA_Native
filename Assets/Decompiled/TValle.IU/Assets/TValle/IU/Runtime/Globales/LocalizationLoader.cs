using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.TValle.IU.Runtime.Globales
{
	public class LocalizationLoader : Singleton<LocalizationLoader>
	{
		[Serializable]
		public class LanguagePackage
		{
			public string[] groupNames;

			public DisplayLocalizacion id;
		}

		public LanguagePackage[] languages;

		private Dictionary<string, LanguagePackage> m_dicc;

		private readonly List<AsyncOperationHandle> loadedHandles = new List<AsyncOperationHandle>();

		private AsyncOperationHandle<IList<ScriptableObject>> loadedHandle;

		[ReadOnlyUI]
		[SerializeField]
		private string m_current;

		[ReadOnlyUI]
		[SerializeField]
		private string m_next;

		private Coroutine m_coroutine;

		private List<ScriptableObject> m_loadedObjects = new List<ScriptableObject>();

		public bool isLoading => m_coroutine != null;

		public IReadOnlyList<ScriptableObject> loadedObjects => m_loadedObjects;

		public event Action onLoadingAssets;

		public event Action<string, string, IList<ScriptableObject>> onPackLoaded;

		public event Action<string> onLoadedAssets;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_dicc = languages.ToDictionary((LanguagePackage pack) => pack.id.ToString());
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed += Idioma_changed;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<ConfiguracionGeneralDeIdioma>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed -= Idioma_changed;
			}
		}

		private void Idioma_changed(ConfiguracionGeneralDeIdioma.Config.Idioma config, string last, string current)
		{
			if (current != m_current)
			{
				m_next = current;
			}
		}

		private void Update()
		{
			if (string.IsNullOrWhiteSpace(m_current))
			{
				m_next = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId.ToString();
			}
			if (m_coroutine == null && m_current != m_next)
			{
				ChangeTo(m_next);
			}
		}

		private void ChangeTo(string localizacion)
		{
			m_coroutine = StartCoroutine(LoadLanguage(localizacion));
		}

		private IEnumerator LoadLanguage(string language)
		{
			TemporalInfoDialog t = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
			t.duration = -1f;
			t.info.text = "Loading localization...";
			yield return null;
			if (m_current == language && loadedHandles.Count > 0)
			{
				m_coroutine = null;
				t?.CloseThis();
				yield break;
			}
			this.onLoadingAssets?.Invoke();
			m_loadedObjects.Clear();
			if (loadedHandle.IsValid())
			{
				Addressables.Release(loadedHandle);
				loadedHandle = default(AsyncOperationHandle<IList<ScriptableObject>>);
			}
			if (language == "US")
			{
				m_coroutine = null;
				m_current = language;
				yield return Resources.UnloadUnusedAssets();
				t?.CloseThis();
				yield break;
			}
			if (!m_dicc.TryGetValue(language, out var value))
			{
				m_coroutine = null;
				Debug.LogError("Language " + language + " not found.");
				t?.CloseThis();
				yield break;
			}
			string[] groupNames = value.groupNames;
			foreach (string groupName in groupNames)
			{
				loadedHandle = Addressables.LoadAssetsAsync<ScriptableObject>(groupName, null);
				yield return loadedHandle;
				if (loadedHandle.Status != AsyncOperationStatus.Succeeded)
				{
					Debug.LogError("Couldn't load language " + language);
					loadedHandle = default(AsyncOperationHandle<IList<ScriptableObject>>);
					m_coroutine = null;
					t?.CloseThis();
					yield break;
				}
				m_loadedObjects.AddRange(loadedHandle.Result);
				this.onPackLoaded?.Invoke(groupName, language, loadedHandle.Result);
				yield return null;
			}
			m_current = language;
			yield return Resources.UnloadUnusedAssets();
			Debug.Log($"Loaded {loadedHandle.Result.Count} localization maps.");
			m_coroutine = null;
			t?.CloseThis();
			this.onLoadedAssets?.Invoke(language);
		}
	}
}
