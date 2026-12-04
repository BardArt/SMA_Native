using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Assets.TValle.Adresables.Runtime.Globales
{
	public class AdresablesInstanciador : Singleton<AdresablesInstanciador>
	{
		[Serializable]
		public class Par
		{
			public AssetReference adres;

			public AsyncOperationHandle operation;

			[ReadOnlyUI]
			public int count;
		}

		[SerializeField]
		[ReadOnlyUI]
		private List<Par> m_referencias = new List<Par>();

		private Dictionary<object, Par> m_parDeAdres = new Dictionary<object, Par>();

		private Dictionary<UnityEngine.Object, AssetReference> m_adresDeInstancia = new Dictionary<UnityEngine.Object, AssetReference>();

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			UnityEngine.Object[] array = m_adresDeInstancia.Keys.ToArray();
			foreach (UnityEngine.Object obj in array)
			{
				ReleaseInstance(obj);
			}
		}

		public IEnumerator LoadParAsset<T>(AssetReference adress, Action<T> assetOutput, Action<Par> parOutput = null) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(adress.AssetGUID))
			{
				throw new InvalidOperationException();
			}
			var key = adress.RuntimeKey;
			if (!m_parDeAdres.TryGetValue(key, out var par))
			{
				par = new Par
				{
					adres = adress,
					count = 0,
					operation = LoadAsset<T>(adress)
				};
				m_parDeAdres.Add(key, par);
				if (Application.isEditor)
				{
					m_referencias.Add(par);
				}
			}
			if (!par.operation.IsDone)
			{
				yield return par.operation;
			}
			if (!par.operation.IsValid())
			{
				CheckRelease(par, adress);
				yield break;
			}

			var asset = par.operation.Result as T;
			if (asset == null)
			{
				Debug.LogError($"Unable to load {typeof(T).Name} from {key}.", this);
				CheckRelease(par, adress);
				yield break;
			}

			assetOutput(asset);
			parOutput?.Invoke(par);
		}

		private static AsyncOperationHandle<T> LoadAsset<T>(AssetReference Adress) where T : UnityEngine.Object
		{
			var subObjectName = Adress.SubObjectName;
			if (typeof(T) != typeof(GameObject) || string.IsNullOrEmpty(subObjectName))
			{
				return Addressables.LoadAssetAsync<T>(Adress);
			}

			var resourceManager = Addressables.ResourceManager;
			var locations = Addressables.LoadResourceLocationsAsync(Adress.AssetGUID, typeof(GameObject));
			var operation = resourceManager.CreateChainOperation<T, IList<IResourceLocation>>(locations, resolved =>
			{
				var location = resolved.Result?.FirstOrDefault();
				if (location == null || !location.InternalId.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
				{
					return Addressables.LoadAssetAsync<T>(Adress);
				}

				var prefabOperation = Addressables.LoadAssetAsync<GameObject>(location);
				var childOperation = resourceManager.CreateChainOperation<T, GameObject>(prefabOperation, loaded =>
				{
					// Prefab children are stored in the hierarchy and share the prefab's dependencies.
					var prefab = loaded.Result;
					var child = prefab != null
						? prefab.GetComponentsInChildren<Transform>(true).FirstOrDefault(transform => transform.parent != null && transform.name == subObjectName)
						: null;
					return child != null
						? resourceManager.CreateCompletedOperation(child.gameObject as T, null)
						: Addressables.LoadAssetAsync<T>(Adress);
				});
				Addressables.Release(prefabOperation);
				return childOperation;
			});
			Addressables.Release(locations);
			return operation;
		}

		public IEnumerator Instanciate<T>(AssetReference adress, bool instanceNameIsAssetName, Action<T> output, Transform parent = null, bool? worldPositionStays = null) where T : UnityEngine.Object
		{
			Par par = null;
			T result = null;
			yield return LoadParAsset(adress, delegate(T a)
			{
				result = a;
			}, delegate(Par p)
			{
				par = p;
			});
			if (!(result == null))
			{
				T val = ((!(parent != null)) ? UnityEngine.Object.Instantiate(result) : ((!worldPositionStays.HasValue) ? UnityEngine.Object.Instantiate(result, parent) : UnityEngine.Object.Instantiate(result, parent, worldPositionStays.Value)));
				if (instanceNameIsAssetName)
				{
					val.name = result.name;
				}
				par.count++;
				m_adresDeInstancia.Add(val, adress);
				output(val);
			}
		}

		public bool ReleaseInstance<T>(T instance) where T : UnityEngine.Object
		{
			if (!m_adresDeInstancia.TryGetValue(instance, out var value))
			{
				Debug.LogError("No se conoce instancia " + instance.name + ". Instance No se destruira", instance);
				return false;
			}
			m_adresDeInstancia.Remove(instance);
			if (!m_parDeAdres.TryGetValue(value.RuntimeKey, out var value2))
			{
				Debug.LogError("No se conoce adress " + value.RuntimeKey?.ToString() + ". Instance No se destruira", instance);
				return false;
			}
			if (!value2.operation.IsValid())
			{
				Debug.LogError("OJO la operacion no fue valida", this);
			}
			TValleEditorTools.Destroy(instance);
			value2.count--;
			CheckRelease(value2, value);
			return true;
		}

		public void CheckRelease(AssetReference adress)
		{
			if (m_parDeAdres.TryGetValue(adress.RuntimeKey, out var value))
			{
				CheckRelease(value, adress);
			}
		}

		private void CheckRelease(Par par, AssetReference adress)
		{
			var key = adress.RuntimeKey;
			if (par.count <= 0 && m_parDeAdres.TryGetValue(key, out var current) && current == par)
			{
				m_parDeAdres.Remove(key);
				if (Application.isEditor)
				{
					m_referencias.Remove(par);
				}
				if (par.operation.IsValid())
				{
					Addressables.Release(par.operation);
				}
			}
		}
	}
}
