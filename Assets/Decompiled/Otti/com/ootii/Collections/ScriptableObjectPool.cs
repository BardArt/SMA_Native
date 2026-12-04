using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using com.ootii.Helpers;

namespace com.ootii.Collections
{
	public sealed class ScriptableObjectPool
	{
		private struct PooledObject
		{
			public bool IsReleased;

			public ScriptableObject ScriptableObject;
		}

		private int mGrowSize = 5;

		private ScriptableObject mTemplate;

		private PooledObject[] mPool;

		private bool mDeepCopy = true;

		private static Dictionary<ScriptableObject, ScriptableObjectPool> sPool = new Dictionary<ScriptableObject, ScriptableObjectPool>();

		private static Dictionary<ScriptableObject, ScriptableObject> sDeepCopyRegister = new Dictionary<ScriptableObject, ScriptableObject>();

		public int Length => mPool.Length;

		public ScriptableObjectPool(ScriptableObject rTemplate, int rSize, bool rDeepCopy)
		{
			mDeepCopy = rDeepCopy;
			mTemplate = rTemplate;
			Resize(rSize, rCopyExisting: false);
		}

		public ScriptableObjectPool(ScriptableObject rTemplate, int rSize, int rGrowSize, bool rDeepCopy)
		{
			mDeepCopy = rDeepCopy;
			mTemplate = rTemplate;
			mGrowSize = rGrowSize;
			Resize(rSize, rCopyExisting: false);
		}

		public ScriptableObject Allocate()
		{
			ScriptableObject scriptableObject = null;
			for (int num = mPool.Length - 1; num >= 0; num--)
			{
				if (mPool[num].IsReleased)
				{
					mPool[num].IsReleased = false;
					scriptableObject = mPool[num].ScriptableObject;
					break;
				}
			}
			if (scriptableObject == null && mGrowSize > 0)
			{
				int num2 = mPool.Length;
				Resize(num2 + mGrowSize, rCopyExisting: true);
				mPool[num2].IsReleased = false;
				scriptableObject = mPool[num2].ScriptableObject;
			}
			if (scriptableObject != null)
			{
				scriptableObject.hideFlags = HideFlags.None;
			}
			return scriptableObject;
		}

		public void Release(ScriptableObject rInstance)
		{
			if (rInstance == null)
			{
				return;
			}
			for (int num = mPool.Length - 1; num >= 0; num--)
			{
				if ((object)mPool[num].ScriptableObject == rInstance)
				{
					rInstance.hideFlags = HideFlags.HideInHierarchy;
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
					ScriptableObject scriptableObject = null;
					scriptableObject = ((!mDeepCopy) ? UnityEngine.Object.Instantiate(mTemplate) : DeepCopy(mTemplate, rRoot: true));
					scriptableObject.hideFlags = HideFlags.HideInHierarchy;
					array[i] = default(PooledObject);
					array[i].ScriptableObject = scriptableObject;
					array[i].IsReleased = true;
				}
				mPool = array;
			}
		}

		public static void Initialize(ScriptableObject rPrefab, bool rDeepCopy)
		{
			if (!(rPrefab == null) && !sPool.ContainsKey(rPrefab))
			{
				ScriptableObjectPool value = new ScriptableObjectPool(rPrefab, 5, rDeepCopy);
				sPool.Add(rPrefab, value);
			}
		}

		public static ScriptableObject Allocate(ScriptableObject rPrefab, bool rDeepCopy)
		{
			if (rPrefab == null)
			{
				return null;
			}
			if (!sPool.ContainsKey(rPrefab))
			{
				ScriptableObjectPool value = new ScriptableObjectPool(rPrefab, 5, rDeepCopy);
				sPool.Add(rPrefab, value);
			}
			return sPool[rPrefab].Allocate();
		}

		public static void Release(ScriptableObject rPrefab, ScriptableObject rInstance)
		{
			if (!(rPrefab == null) && !(rInstance == null) && sPool.ContainsKey(rPrefab))
			{
				sPool[rPrefab].Release(rInstance);
			}
		}

		public static ScriptableObject DeepCopy(ScriptableObject rTemplate, bool rRoot = false)
		{
			if (rTemplate == null)
			{
				return null;
			}
			if (rRoot)
			{
				sDeepCopyRegister.Clear();
			}
			if (sDeepCopyRegister.ContainsKey(rTemplate))
			{
				return sDeepCopyRegister[rTemplate];
			}
			ScriptableObject scriptableObject = UnityEngine.Object.Instantiate(rTemplate);
			if (rRoot)
			{
				sDeepCopyRegister.Add(scriptableObject, scriptableObject);
			}
			else
			{
				sDeepCopyRegister.Add(rTemplate, scriptableObject);
			}
			FieldInfo[] fields = scriptableObject.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.IsInitOnly || fieldInfo.IsLiteral || !fieldInfo.IsPublic || !ReflectionHelper.IsDefined(fieldInfo, typeof(NonSerializedAttribute)))
				{
					continue;
				}
				Type fieldType = fieldInfo.FieldType;
				object value = fieldInfo.GetValue(scriptableObject);
				if (typeof(ScriptableObject).IsAssignableFrom(fieldType))
				{
					ScriptableObject value2 = DeepCopy(value as ScriptableObject);
					fieldInfo.SetValue(scriptableObject, value2);
				}
				else
				{
					if (!ReflectionHelper.IsGenericType(fieldType) || !(fieldType.GetGenericTypeDefinition() == typeof(List<>)))
					{
						continue;
					}
					Type c = fieldType.GetGenericArguments()[0];
					if (typeof(ScriptableObject).IsAssignableFrom(c))
					{
						IList list = value as IList;
						IList list2 = Activator.CreateInstance(fieldType) as IList;
						for (int j = 0; j < list.Count; j++)
						{
							ScriptableObject value3 = DeepCopy(list[j] as ScriptableObject);
							list2.Add(value3);
						}
						fieldInfo.SetValue(scriptableObject, list2);
					}
				}
			}
			if (rRoot)
			{
				sDeepCopyRegister.Clear();
			}
			return scriptableObject;
		}
	}
}
