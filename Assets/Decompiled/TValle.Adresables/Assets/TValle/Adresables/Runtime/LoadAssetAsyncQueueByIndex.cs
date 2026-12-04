using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.TValle.Adresables.Runtime
{
	public class LoadAssetAsyncQueueByIndex<T> : IDisposable where T : UnityEngine.Object
	{
		private readonly IAddressablesPorIndex m_adressables;

		private List<QueueItem<T>> m_loaded = new List<QueueItem<T>>();

		private Queue<QueueItem<T>> m_enqueue = new Queue<QueueItem<T>>();

		private List<QueueItem<T>> m_completadosMuyRapido = new List<QueueItem<T>>();

		private bool disposedValue;

		public event Action<T, int> completed;

		public LoadAssetAsyncQueueByIndex(IAddressablesPorIndex adressables)
		{
			if (adressables == null)
			{
				throw new ArgumentNullException("adressables", "adressables null reference.");
			}
			m_adressables = adressables;
		}

		public void EnQueue(int index)
		{
			if (m_enqueue.Count > 0 && m_enqueue.Peek().index == index)
			{
				return;
			}
			AssetReference assetReference = m_adressables.Obtener(index);
			if (assetReference == null)
			{
				throw new ArgumentNullException("addres", "addres null reference.");
			}
			AsyncOperationHandle<T> operation = Addressables.LoadAssetAsync<T>(assetReference);
			QueueItem<T> item = default(QueueItem<T>);
			item.index = index;
			item.assetReference = assetReference;
			item.operation = operation;
			if (!operation.IsValid())
			{
				throw new InvalidOperationException("operacion no es valida");
			}
			m_enqueue.Enqueue(item);
			if (operation.IsDone)
			{
				OnItemCompletado(item);
				return;
			}
			operation.Completed += delegate
			{
				OnItemCompletado(item);
			};
		}

		private void OnItemCompletado(QueueItem<T> item)
		{
			if (disposedValue)
			{
				Addressables.Release(item.operation);
				return;
			}
			try
			{
				if (m_enqueue.Count == 0)
				{
					throw new InvalidOperationException("no existen items en queue");
				}
				if (m_enqueue.Peek().index != item.index)
				{
					m_completadosMuyRapido.Add(item);
				}
				else
				{
					OnComplete();
				}
			}
			finally
			{
				CheckMuyRapidos();
			}
		}

		private void OnComplete()
		{
			LiberarCargados();
			QueueItem<T> item = m_enqueue.Dequeue();
			T result = item.operation.Result;
			m_loaded.Add(item);
			this.completed?.Invoke(result, item.index);
		}

		private void CheckMuyRapidos()
		{
			if (m_completadosMuyRapido.Count == 0)
			{
				return;
			}
			if (m_completadosMuyRapido.Count > m_enqueue.Count)
			{
				throw new InvalidOperationException("cantidad de completados muy rapido no concuerda");
			}
			if (m_enqueue.Count == 0)
			{
				return;
			}
			bool flag = false;
			do
			{
				flag = false;
				QueueItem<T> queueItem = m_enqueue.Peek();
				for (int num = m_completadosMuyRapido.Count - 1; num >= 0; num--)
				{
					if (m_completadosMuyRapido[num].index == queueItem.index)
					{
						m_completadosMuyRapido.RemoveAt(num);
						OnComplete();
						flag = true;
						break;
					}
				}
			}
			while (flag && m_enqueue.Count > 0 && m_completadosMuyRapido.Count > 0);
		}

		private void LiberarCargados()
		{
			for (int i = 0; i < m_loaded.Count; i++)
			{
				QueueItem<T> queueItem = m_loaded[i];
				if (queueItem.operation.IsValid())
				{
					Addressables.Release(queueItem.operation);
				}
			}
			m_loaded.Clear();
		}

		private void LiberarMuyRapidos()
		{
			for (int i = 0; i < m_completadosMuyRapido.Count; i++)
			{
				QueueItem<T> queueItem = m_completadosMuyRapido[i];
				if (queueItem.operation.IsValid())
				{
					Addressables.Release(queueItem.operation);
				}
			}
			m_completadosMuyRapido.Clear();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				LiberarMuyRapidos();
				LiberarCargados();
				this.completed = null;
				m_enqueue = null;
				m_completadosMuyRapido = null;
				disposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}
	}
}
