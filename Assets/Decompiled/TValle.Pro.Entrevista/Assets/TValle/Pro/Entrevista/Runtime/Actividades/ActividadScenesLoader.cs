using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Scenes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActividadScenesLoader : AplicableCustomMonobehaviour
	{
		protected delegate void OnSceneLoadedHandler(Scene scene, bool success);

		public enum SceneLoadOrder
		{
			Pre_Main_Lighting_Post,
			Pre_Lighting_Main_Post,
			Main_Pre_Lighting_Post,
			Pre_Lighting_Post_Main
		}

		private Scene m_mainScene;

		private Scene m_lightingAndGeometricsScene;

		private List<SceneInstance> m_loadedScenes = new List<SceneInstance>();

		private List<Scene> m_loadedScenesTraditional = new List<Scene>();

		protected abstract SceneLoadOrder initialLoadOrder { get; }

		protected abstract float phoneAndCameraScreenEmissionModifier { get; }

		public Scene mainScene => m_mainScene;

		public Scene lightingAndGeometricsScene => m_lightingAndGeometricsScene;

		public IReadOnlyList<Scene> currentLoadedScenes => m_loadedScenesTraditional;

		public IReadOnlyList<SceneInstance> currentLoadedSceneInstance => m_loadedScenes;

		protected abstract bool tryToKeepScenesAlive { get; }

		public IEnumerator DoUnLoadLighting()
		{
			int num = m_loadedScenesTraditional.IndexOf(m_lightingAndGeometricsScene);
			int LightingIndex = -1;
			for (int i = 0; i < m_loadedScenes.Count; i++)
			{
				if (m_loadedScenes[i].Scene == m_lightingAndGeometricsScene)
				{
					LightingIndex = i;
					break;
				}
			}
			bool flag = num > -1;
			bool esAsset = LightingIndex > -1;
			if (!flag && !esAsset)
			{
				Debug.LogError("Cant un load Lighting, it was not found", this);
				yield break;
			}
			if (flag && esAsset)
			{
				Debug.LogError("Cant un load Lighting, error known", this);
				yield break;
			}
			if (flag)
			{
				yield return UnLoadBuildIndexScene(m_lightingAndGeometricsScene);
			}
			if (esAsset)
			{
				yield return UnLoadAssetReferenceScene(m_loadedScenes[LightingIndex]);
			}
			m_lightingAndGeometricsScene = default(Scene);
		}

		public IEnumerator DoUnLoad(IActividadLoader next = null)
		{
			for (int i = m_loadedScenes.Count - 1; i >= 0; i--)
			{
				SceneInstance sceneInstance = m_loadedScenes[i];
				if (next == null || !next.currentLoadedSceneInstance.Contains(sceneInstance))
				{
					yield return UnLoadAssetReferenceScene(sceneInstance);
				}
			}
			m_loadedScenes.Clear();
			for (int i = m_loadedScenesTraditional.Count - 1; i >= 0; i--)
			{
				Scene scene = m_loadedScenesTraditional[i];
				if (next == null || !next.currentLoadedScenes.Contains(scene))
				{
					yield return UnLoadBuildIndexScene(scene);
				}
			}
			m_loadedScenesTraditional.Clear();
		}

		protected IEnumerator UnLoadAllScenes()
		{
			for (int i = 0; i < m_loadedScenes.Count; i++)
			{
				SceneInstance sceneInstance = m_loadedScenes[i];
				yield return UnLoadAssetReferenceScene(sceneInstance);
			}
			m_loadedScenes.Clear();
			for (int i = 0; i < m_loadedScenesTraditional.Count; i++)
			{
				Scene scene = m_loadedScenesTraditional[i];
				bool isDone = false;
				AsyncOperation unloadOper = SceneManager.UnloadSceneAsync(scene, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
				unloadOper.completed += delegate
				{
					isDone = true;
				};
				while (!isDone && !unloadOper.isDone)
				{
					yield return null;
				}
			}
			m_loadedScenesTraditional.Clear();
		}

		public IEnumerator DoLoad()
		{
			yield return LoadingInitialScences();
			switch (initialLoadOrder)
			{
			case SceneLoadOrder.Pre_Main_Lighting_Post:
				yield return LoadPre();
				yield return LoadMain();
				yield return LoadLighting();
				yield return LoadPost();
				break;
			case SceneLoadOrder.Pre_Lighting_Main_Post:
				yield return LoadPre();
				yield return LoadLighting();
				yield return LoadMain();
				yield return LoadPost();
				break;
			case SceneLoadOrder.Main_Pre_Lighting_Post:
				yield return LoadMain();
				yield return LoadPre();
				yield return LoadLighting();
				yield return LoadPost();
				break;
			case SceneLoadOrder.Pre_Lighting_Post_Main:
				yield return LoadPre();
				yield return LoadLighting();
				yield return LoadPost();
				yield return LoadMain();
				break;
			default:
				throw new ArgumentOutOfRangeException(initialLoadOrder.ToString());
			}
			yield return null;
			yield return null;
			Scene activeScene = m_lightingAndGeometricsScene.isLoaded ? m_lightingAndGeometricsScene : m_mainScene;
			if (SceneManager.GetActiveScene() == activeScene || SceneManager.SetActiveScene(activeScene))
			{
				ProbeReferenceVolume.instance.SetActiveScene(activeScene);
			}
			yield return null;
		}

		private IEnumerator LoadPre()
		{
			List<AssetReference> scenesToLoad = new List<AssetReference>();
			GetPreSceneAssetReferencesToLoadOnLoadJob(scenesToLoad, out var onSceneAssetReferenceLoadedCallback);
			for (int i = 0; i < scenesToLoad.Count; i++)
			{
				AssetReference sceneAsset = scenesToLoad[i];
				Scene scene = default(Scene);
				yield return LoadAssetReferenceScene(sceneAsset, delegate(Scene s)
				{
					scene = s;
				});
				onSceneAssetReferenceLoadedCallback?.Invoke(scene, scene.isLoaded);
			}
			onSceneAssetReferenceLoadedCallback = null;
			List<int> scenesBuildIndexToLoad = new List<int>();
			GetPreSceneBuildIndexToLoadOnLoadJob(scenesBuildIndexToLoad, out onSceneAssetReferenceLoadedCallback);
			for (int i = 0; i < scenesBuildIndexToLoad.Count; i++)
			{
				int buildIndex = scenesBuildIndexToLoad[i];
				Scene scene2 = default(Scene);
				yield return LoadBuildIndexScene(buildIndex, delegate(Scene s)
				{
					scene2 = s;
				});
				onSceneAssetReferenceLoadedCallback?.Invoke(scene2, scene2.isLoaded);
			}
		}

		private IEnumerator LoadMain()
		{
			Scene scene = default(Scene);
			AssetReference mainSceneAssetReference = GetMainSceneAssetReference();
			int mainSceneBuildIndex = GetMainSceneBuildIndex();
			if (mainSceneAssetReference != null && mainSceneBuildIndex >= 0)
			{
				throw new InvalidOperationException("Cant Have Two Main Scenes");
			}
			if (mainSceneAssetReference != null)
			{
				yield return LoadAssetReferenceScene(mainSceneAssetReference, delegate(Scene s)
				{
					scene = s;
				});
			}
			else
			{
				if (mainSceneBuildIndex < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				yield return LoadBuildIndexScene(mainSceneBuildIndex, delegate(Scene s)
				{
					scene = s;
				});
			}
			if (scene.isLoaded)
			{
				m_mainScene = scene;
			}
			OnMainSceneLoaded(scene, scene.isLoaded);
		}

		protected void GetLightingAndGeometricsScene(out OnSceneLoadedHandler onSceneLoadedCallback, out bool isAsset, out bool isTradicional, out AssetReference ifAssetReference, out int ifTradicionalIndex)
		{
			ifAssetReference = GetLightingAndGeometricsSceneAssetReferenceToLoadOnLoadJob(out var onSceneLoadedCallback2);
			ifTradicionalIndex = GetLightingAndGeometricsSceneBuildIndexToLoadOnLoadJob(out var onSceneLoadedCallback3);
			isAsset = ifAssetReference != null;
			isTradicional = ifTradicionalIndex >= 0;
			if (isAsset & isTradicional)
			{
				throw new InvalidOperationException("Cant Have Two lighting And Geometrics Scenes at the same time");
			}
			if (!isAsset && !isTradicional)
			{
				throw new InvalidOperationException("there is no Lighting scene to load");
			}
			onSceneLoadedCallback = null;
			if (onSceneLoadedCallback2 != null)
			{
				onSceneLoadedCallback = (OnSceneLoadedHandler)Delegate.Combine(onSceneLoadedCallback, onSceneLoadedCallback2);
			}
			if (onSceneLoadedCallback3 != null)
			{
				onSceneLoadedCallback = (OnSceneLoadedHandler)Delegate.Combine(onSceneLoadedCallback, onSceneLoadedCallback3);
			}
		}

		public void GetLightingAndGeometricsData(out bool isAsset, out bool isTradicional, out AssetReference ifAssetReference, out int ifTradicionalIndex)
		{
			GetLightingAndGeometricsScene(out var _, out isAsset, out isTradicional, out ifAssetReference, out ifTradicionalIndex);
		}

		public IEnumerator GetOrLoadLightingAndGeometricsPath(Action<string> result)
		{
			if (m_lightingAndGeometricsScene.IsValid() && m_lightingAndGeometricsScene.isLoaded)
			{
				result(m_lightingAndGeometricsScene.path);
				yield break;
			}
			GetLightingAndGeometricsData(out var isAsset, out var isTradicional, out var ifAssetReference, out var ifTradicionalIndex);
			if (isAsset)
			{
				AsyncOperationHandle<IList<IResourceLocation>> loc = Addressables.LoadResourceLocationsAsync(ifAssetReference);
				yield return loc;
				string internalId = loc.Result[0].InternalId;
				result(internalId);
			}
			else if (isTradicional)
			{
				string scenePathByBuildIndex = SceneUtility.GetScenePathByBuildIndex(ifTradicionalIndex);
				result(scenePathByBuildIndex);
			}
		}

		private IEnumerator LoadLighting()
		{
			GetLightingAndGeometricsScene(out var onSceneLoadedCallback, out var isAsset, out var isTradicional, out var ifAssetReference, out var ifTradicionalIndex);
			Scene scene = default(Scene);
			if (isAsset)
			{
				yield return LoadAssetReferenceScene(ifAssetReference, delegate(Scene s)
				{
					scene = s;
				});
			}
			else
			{
				if (!isTradicional)
				{
					yield break;
				}
				yield return LoadBuildIndexScene(ifTradicionalIndex, delegate(Scene s)
				{
					scene = s;
				});
			}
			if (scene.isLoaded)
			{
				m_lightingAndGeometricsScene = scene;
			}
			onSceneLoadedCallback?.Invoke(scene, scene.isLoaded);
		}

		private IEnumerator LoadPost()
		{
			List<AssetReference> scenesToLoad = new List<AssetReference>();
			GetPostSceneAssetReferencesToLoadOnLoadJob(scenesToLoad, out var onSceneAssetReferenceLoadedCallback);
			for (int i = 0; i < scenesToLoad.Count; i++)
			{
				AssetReference sceneAsset = scenesToLoad[i];
				Scene scene = default(Scene);
				yield return LoadAssetReferenceScene(sceneAsset, delegate(Scene s)
				{
					scene = s;
				});
				onSceneAssetReferenceLoadedCallback?.Invoke(scene, scene.isLoaded);
			}
			onSceneAssetReferenceLoadedCallback = null;
			List<int> scenesBuildIndexToLoad = new List<int>();
			GetPostSceneBuildIndexToLoadOnLoadJob(scenesBuildIndexToLoad, out onSceneAssetReferenceLoadedCallback);
			for (int i = 0; i < scenesBuildIndexToLoad.Count; i++)
			{
				int buildIndex = scenesBuildIndexToLoad[i];
				Scene scene2 = default(Scene);
				yield return LoadBuildIndexScene(buildIndex, delegate(Scene s)
				{
					scene2 = s;
				});
				onSceneAssetReferenceLoadedCallback?.Invoke(scene2, scene2.isLoaded);
			}
		}

		protected IEnumerator LoadBuildIndexScene(int buildIndex, Action<Scene> result)
		{
			Scene sceneByBuildIndex = SceneManager.GetSceneByBuildIndex(buildIndex);
			if (sceneByBuildIndex.isLoaded)
			{
				if (!m_loadedScenesTraditional.Contains(sceneByBuildIndex))
				{
					m_loadedScenesTraditional.Add(sceneByBuildIndex);
				}
				Singleton<ActividadesManager>.instance.AddAdditinalLogicToScene(sceneByBuildIndex, phoneAndCameraScreenEmissionModifier);
				result?.Invoke(sceneByBuildIndex);
				yield break;
			}
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = buildIndex;
			pedido.doLoadOrDoUnload = true;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			while (!pedido.finalizado)
			{
				yield return null;
			}
			sceneByBuildIndex = SceneManager.GetSceneByBuildIndex(buildIndex);
			if (sceneByBuildIndex.isLoaded)
			{
				m_loadedScenesTraditional.Add(sceneByBuildIndex);
				Singleton<ActividadesManager>.instance.AddAdditinalLogicToScene(sceneByBuildIndex, phoneAndCameraScreenEmissionModifier);
			}
			result?.Invoke(sceneByBuildIndex);
		}

		protected IEnumerator UnLoadBuildIndexScene(Scene scene)
		{
			if (!scene.isLoaded)
			{
				m_loadedScenesTraditional.Remove(scene);
				yield break;
			}
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = scene.buildIndex;
			pedido.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			while (!pedido.finalizado)
			{
				yield return null;
			}
			m_loadedScenesTraditional.Remove(scene);
		}

		protected IEnumerator LoadAssetReferenceScene(AssetReference sceneAsset, Action<Scene> result)
		{
			AsyncOperationHandle<IList<IResourceLocation>> loc = Addressables.LoadResourceLocationsAsync(sceneAsset);
			yield return loc;
			Scene loadedScene = SceneManager.GetSceneByPath(loc.Result[0].InternalId);
			if (loadedScene.isLoaded)
			{
				if (!m_loadedScenes.Exists(scene => scene.Scene == loadedScene))
				{
					m_loadedScenesTraditional.Add(loadedScene);
				}
				Singleton<ActividadesManager>.instance.AddAdditinalLogicToScene(loadedScene, phoneAndCameraScreenEmissionModifier);
				result?.Invoke(loadedScene);
				yield break;
			}
			if (tryToKeepScenesAlive)
			{
				yield return Singleton<SceneLoader>.instance.PreloadScene(sceneAsset);
			}
			AsyncOperationHandle<SceneInstance> oper = Addressables.LoadSceneAsync(sceneAsset, LoadSceneMode.Additive);
			yield return oper;
			if (oper.Result.Scene.isLoaded)
			{
				m_loadedScenes.Add(oper.Result);
				Singleton<ActividadesManager>.instance.AddAdditinalLogicToScene(oper.Result.Scene, phoneAndCameraScreenEmissionModifier);
			}
			result?.Invoke(oper.Result.Scene);
		}

		protected IEnumerator UnLoadAssetReferenceScene(SceneInstance sceneInstance)
		{
			if (!sceneInstance.Scene.isLoaded)
			{
				m_loadedScenes.Remove(sceneInstance);
				m_loadedScenesTraditional.Remove(sceneInstance.Scene);
				yield break;
			}
			AsyncOperationHandle<SceneInstance> asyncOperationHandle = Addressables.UnloadSceneAsync(sceneInstance, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
			yield return asyncOperationHandle;
			m_loadedScenes.Remove(sceneInstance);
			m_loadedScenesTraditional.Remove(sceneInstance.Scene);
		}

		protected abstract IEnumerator LoadingInitialScences();

		protected abstract void OnMainSceneLoaded(Scene scene, bool success);

		protected abstract AssetReference GetMainSceneAssetReference();

		protected abstract int GetMainSceneBuildIndex();

		protected abstract AssetReference GetLightingAndGeometricsSceneAssetReferenceToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback);

		protected abstract int GetLightingAndGeometricsSceneBuildIndexToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback);

		protected abstract void GetPostSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> postScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback);

		protected abstract void GetPostSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback);

		protected abstract void GetPreSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> preScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback);

		protected abstract void GetPreSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback);
	}
}
