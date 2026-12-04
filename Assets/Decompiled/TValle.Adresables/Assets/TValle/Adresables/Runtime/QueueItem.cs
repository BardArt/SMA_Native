using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.TValle.Adresables.Runtime
{
	internal struct QueueItem<T> where T : Object
	{
		public int index;

		public AssetReference assetReference;

		public AsyncOperationHandle<T> operation;
	}
}
