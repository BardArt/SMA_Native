using System;
using UnityEngine;

namespace Assets.TValle.Adresables.Runtime
{
	public class LoadAssetAsyncQueueByIndexSimple<T> : IDisposable where T : UnityEngine.Object
	{
		private LoadAssetAsyncQueueByIndex<T> m_toLoad;

		private LoadAssetAsyncQueueByIndexSimpleLoadedHandler<T> m_callback;

		public void Init(IAddressablesPorIndex adressables, LoadAssetAsyncQueueByIndexSimpleLoadedHandler<T> callback)
		{
			if (adressables == null)
			{
				throw new ArgumentNullException("adressables", "adressables null reference.");
			}
			if (callback == null)
			{
				throw new ArgumentNullException("callback", "callback null reference.");
			}
			m_toLoad = new LoadAssetAsyncQueueByIndex<T>(adressables);
			m_toLoad.completed += M_toLoad_completed;
			m_callback = callback;
		}

		public void Dispose()
		{
			DestroyAddressables();
		}

		private void DestroyAddressables()
		{
			m_callback = null;
			if (m_toLoad != null)
			{
				m_toLoad.completed -= M_toLoad_completed;
				m_toLoad.Dispose();
				m_toLoad = null;
			}
		}

		public void ChangeTo(int index)
		{
			try
			{
				m_toLoad.EnQueue(index);
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void M_toLoad_completed(T obj, int index)
		{
			m_callback?.Invoke(obj, index);
		}
	}
}
