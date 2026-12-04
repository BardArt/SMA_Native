using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Collections
{
	public sealed class GameObjectPool
	{
		private struct PooledObject
		{
			public bool IsReleased;

			public GameObject GameObject;
		}

		private int mGrowSize = 5;

		private GameObject mTemplate;

		private PooledObject[] mPool;

		private static Dictionary<GameObject, GameObjectPool> sPool = new Dictionary<GameObject, GameObjectPool>();

		public int Length => mPool.Length;

		public GameObjectPool(GameObject rTemplate, int rSize)
		{
			mTemplate = rTemplate;
			Resize(rSize, rCopyExisting: false);
		}

		public GameObjectPool(GameObject rTemplate, int rSize, int rGrowSize)
		{
			mTemplate = rTemplate;
			mGrowSize = rGrowSize;
			Resize(rSize, rCopyExisting: false);
		}

		public GameObject Allocate()
		{
			GameObject gameObject = null;
			for (int num = mPool.Length - 1; num >= 0; num--)
			{
				if (mPool[num].IsReleased)
				{
					mPool[num].IsReleased = false;
					gameObject = mPool[num].GameObject;
					break;
				}
			}
			if (gameObject == null && mGrowSize > 0)
			{
				int num2 = mPool.Length;
				Resize(num2 + mGrowSize, rCopyExisting: true);
				mPool[num2].IsReleased = false;
				gameObject = mPool[num2].GameObject;
			}
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
			return gameObject;
		}

		public void Release(GameObject rInstance)
		{
			if (rInstance == null)
			{
				return;
			}
			for (int num = mPool.Length - 1; num >= 0; num--)
			{
				if ((object)mPool[num].GameObject == rInstance)
				{
					rInstance.SetActive(value: false);
					rInstance.hideFlags = HideFlags.HideInHierarchy;
					rInstance.transform.parent = null;
					mPool[num].IsReleased = true;
					break;
				}
			}
		}

		public void Reset()
		{
			int rSize = mGrowSize;
			if (mPool != null)
			{
				rSize = mPool.Length;
			}
			Resize(rSize, rCopyExisting: false);
		}

		public void Resize(int rSize, bool rCopyExisting)
		{
			lock (this)
			{
				int num = 0;
				PooledObject[] array = new PooledObject[rSize];
				if (mPool != null && rCopyExisting)
				{
					num = mPool.Length;
					Array.Copy(mPool, array, Math.Min(num, rSize));
				}
				for (int i = num; i < rSize; i++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(mTemplate);
					gameObject.SetActive(value: false);
					gameObject.hideFlags = HideFlags.HideInHierarchy;
					array[i] = default(PooledObject);
					array[i].GameObject = gameObject;
					array[i].IsReleased = true;
				}
				mPool = array;
			}
		}

		public static void Initialize(GameObject rPrefab)
		{
			if (!(rPrefab == null) && !sPool.ContainsKey(rPrefab))
			{
				GameObjectPool value = new GameObjectPool(rPrefab, 5);
				sPool.Add(rPrefab, value);
			}
		}

		public static GameObject Allocate(GameObject rPrefab)
		{
			if (rPrefab == null)
			{
				return null;
			}
			if (!sPool.ContainsKey(rPrefab))
			{
				GameObjectPool value = new GameObjectPool(rPrefab, 5);
				sPool.Add(rPrefab, value);
			}
			return sPool[rPrefab].Allocate();
		}

		public static void Release(GameObject rPrefab, GameObject rGameObject)
		{
			if (!(rPrefab == null) && !(rGameObject == null) && sPool.ContainsKey(rPrefab))
			{
				sPool[rPrefab].Release(rGameObject);
			}
		}
	}
}
