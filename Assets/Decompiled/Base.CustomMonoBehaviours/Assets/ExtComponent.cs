using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public static class ExtComponent
	{
		public static T GetComponent<T>(this Component some, Func<T, bool> evaluador) where T : Component
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			if (evaluador == null)
			{
				throw new ArgumentNullException("evaluador", "evaluador null reference.");
			}
			T[] components = some.GetComponents<T>();
			foreach (T val in components)
			{
				if (evaluador(val))
				{
					return val;
				}
			}
			return null;
		}

		public static T_Abstract GetComponentNotNull<T_Abstract, T>(this Component some, out bool added) where T : Component, T_Abstract
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			added = false;
			if (!some.TryGetComponent<T_Abstract>(out var component))
			{
				added = true;
				return (T_Abstract)some.gameObject.AddComponent<T>();
			}
			return component;
		}

		public static T_Abstract GetComponentNotNull<T_Abstract>(this Component some, Type tipo, out bool added) where T_Abstract : Component
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			added = false;
			if (!some.TryGetComponent<T_Abstract>(out var component))
			{
				added = true;
				return some.gameObject.AddComponent(tipo) as T_Abstract;
			}
			return component;
		}

		public static T_Abstract GetComponentNotNull<T_Abstract, T>(this Component some) where T : Component, T_Abstract
		{
			bool added;
			return some.GetComponentNotNull<T_Abstract, T>(out added);
		}

		public static T_Abstract GetComponentNotNull<T_Abstract>(this Component some, Type tipo) where T_Abstract : Component
		{
			bool added;
			return some.GetComponentNotNull<T_Abstract>(tipo, out added);
		}

		public static T GetComponentNotNull<T>(this Component some) where T : Component
		{
			bool added;
			return some.GetComponentNotNull<T>(out added);
		}

		public static T GetComponentNotNull<T>(this Component some, out bool added) where T : Component
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			T component;
			bool num = some.TryGetComponent<T>(out component);
			added = false;
			if (!num)
			{
				added = true;
				return some.gameObject.AddComponent<T>();
			}
			return component;
		}

		public static T GetComponentNotNull<T>(this GameObject some) where T : Component
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			if (!some.TryGetComponent<T>(out var component))
			{
				return some.AddComponent<T>();
			}
			return component;
		}

		public static T GetComponentInChildrenNotNull<T>(this Component some) where T : Component
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			T val = some.GetComponentInChildren<T>();
			if (val == null)
			{
				val = some.transform.GetChildNotNull("NotNullComponents").gameObject.AddComponent<T>();
			}
			return val;
		}

		public static void RemoveComponents<T>(this Component some) where T : class
		{
			some.ClearComponents<T>();
		}

		public static void ClearComponents<T>(this Component some) where T : class
		{
			if (some.GetComponent<T>() == null)
			{
				return;
			}
			List<T> list = new List<T>();
			some.GetComponents(list);
			for (int i = 0; i < list.Count; i++)
			{
				UnityEngine.Object obj = list[i] as UnityEngine.Object;
				if (obj != null)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(obj);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(obj);
					}
				}
			}
		}
	}
}
