using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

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
			if (!m_parDeAdres.TryGetValue(adress.RuntimeKey, out var par))
			{
				par = new Par
				{
					adres = adress,
					count = 0,
					operation = Addressables.LoadAssetAsync<T>(adress)
				};
				m_parDeAdres.Add(adress.RuntimeKey, par);
				if (Application.isEditor)
				{
					m_referencias.Add(par);
				}
			}
			if (!par.operation.IsValid())
			{
				Debug.LogError("OJO la operacion no fue valida", this);
			}
			if (!par.operation.IsDone)
			{
				yield return par.operation;
			}
			UnityEngine.Object obj = par.operation.Result as UnityEngine.Object;
			if (obj == null)
			{
				Debug.LogError("operation Result was null", this);
				CheckRelease(par, adress);
				yield break;
			}
			T val = obj as T;
			if (val == null)
			{
				Debug.LogError("Asset Reference No Es De Tipo T", this);
				CheckRelease(par, adress);
			}
			else
			{
				assetOutput(val);
				parOutput?.Invoke(par);
			}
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
			if (par.count <= 0)
			{
				m_parDeAdres.Remove(adress.RuntimeKey);
				if (Application.isEditor)
				{
					m_referencias.Remove(par);
				}
				Addressables.Release(par.operation);
			}
		}
	}
}
