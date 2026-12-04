using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ExtTransform
{
	public static void InstantiateChildrenOfType<T>(this Transform prefab, List<T> instanciados, Predicate<T> shouldInstantiate = null, Transform instanciadosParent = null) where T : Component
	{
		if (instanciados.Count > 0)
		{
			instanciados.Clear();
		}
		prefab.GetComponentsInChildren(includeInactive: true, instanciados);
		for (int num = instanciados.Count - 1; num >= 0; num--)
		{
			T val = instanciados[num];
			if (shouldInstantiate != null && !shouldInstantiate(val))
			{
				instanciados.RemoveAt(num);
			}
			else
			{
				T val2 = UnityEngine.Object.Instantiate(val);
				val2.name = val.name;
				if (instanciadosParent != null)
				{
					Transform transform = val2.transform;
					transform.parent = instanciadosParent;
					transform.localPosition = Vector3.zero;
					transform.localRotation = Quaternion.identity;
					transform.localScale = Vector3.one;
				}
				instanciados[num] = val2;
			}
		}
	}

	public static void ExecDeepChild(this Transform some, Action<Transform> action, bool inclusive = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action", "action null reference.");
		}
		if (inclusive)
		{
			action(some);
		}
		foreach (Transform item in some)
		{
			item.ExecDeepChild(action);
		}
	}

	public static TComponent FindDeepChildComponent<TComponent>(this Transform some, bool ignoreSelfComponent)
	{
		return some.FindDeepChildComponent<TComponent>(ignoreSelfComponent, esprimero: true);
	}

	public static TComponent[] FindDeepChildComponents<TComponent>(this Transform some, bool ignoreSelfComponent)
	{
		TComponent[] array = some.GetComponentsInChildren<TComponent>();
		if (ignoreSelfComponent)
		{
			array = array.Where((TComponent item) => (item as Component).transform != some).ToArray();
		}
		List<TComponent> list = new List<TComponent>();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			TComponent val = array[num];
			Component component = val as Component;
			bool flag = false;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Component component2 = array[num2] as Component;
				if (component.transform.IsChildOf(component2.transform))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(val);
			}
		}
		return list.ToArray();
	}

	private static TComponent FindDeepChildComponent<TComponent>(this Transform some, bool ignoreSelfComponent, bool esprimero)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if ((esprimero && !ignoreSelfComponent) || !esprimero)
		{
			TComponent component = some.GetComponent<TComponent>();
			if (component != null)
			{
				return component;
			}
		}
		foreach (Transform item in some)
		{
			TComponent val = item.FindDeepChildComponent<TComponent>(ignoreSelfComponent, esprimero: false);
			if (val != null)
			{
				return val;
			}
		}
		return default(TComponent);
	}

	public static Transform FindDeepChild(this Transform some, string aName, bool printDebug = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (string.IsNullOrWhiteSpace(aName))
		{
			if (printDebug)
			{
				Debug.LogWarning("Tratando de buscar hijo con nombre null o empty en: " + some.name, some);
			}
			return null;
		}
		if (some.name == aName)
		{
			return some;
		}
		foreach (Transform item in some)
		{
			Transform transform = item.FindDeepChild(aName, printDebug: false);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform FindDeepChildStartWith(this Transform some, string startWith, bool printDebug = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (string.IsNullOrWhiteSpace(startWith))
		{
			if (printDebug)
			{
				Debug.LogWarning("Tratando de buscar hijo con nombre null o empty en: " + some.name, some);
			}
			return null;
		}
		if (some.name.StartsWith(startWith, StringComparison.InvariantCultureIgnoreCase))
		{
			return some;
		}
		foreach (Transform item in some)
		{
			Transform transform = item.FindDeepChildStartWith(startWith, printDebug: false);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform FindDeepChildEndsWith(this Transform some, string endsWith, bool printDebug = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (string.IsNullOrWhiteSpace(endsWith))
		{
			if (printDebug)
			{
				Debug.LogWarning("Tratando de buscar hijo con nombre null o empty en: " + some.name, some);
			}
			return null;
		}
		if (some.name.EndsWith(endsWith, StringComparison.InvariantCultureIgnoreCase))
		{
			return some;
		}
		foreach (Transform item in some)
		{
			Transform transform = item.FindDeepChildEndsWith(endsWith, printDebug: false);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform FindDeepChild(this Transform some, string aName, string bName, bool printDebug = true)
	{
		Transform transform = some.FindDeepChild(aName, printDebug);
		if (transform != null)
		{
			return transform;
		}
		return some.FindDeepChild(bName, printDebug);
	}

	public static Transform Copy(this Transform some, string name = null)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		Transform transform = ((!string.IsNullOrEmpty(name)) ? new GameObject(name).transform : new GameObject(some.name + "_Copia").transform);
		transform.gameObject.layer = some.gameObject.layer;
		transform.parent = some.parent;
		transform.localPosition = some.localPosition;
		transform.localRotation = some.localRotation;
		transform.localScale = some.localScale;
		return transform;
	}

	public static Transform Copy(this Transform some, Transform parent, string name = null)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		Transform transform = new GameObject().transform;
		transform.gameObject.layer = some.gameObject.layer;
		transform.parent = some.parent;
		transform.localPosition = some.localPosition;
		transform.localRotation = some.localRotation;
		transform.localScale = some.localScale;
		transform.parent = parent;
		if (string.IsNullOrEmpty(name))
		{
			transform.name = some.name + "_Copia";
		}
		else
		{
			transform.name = name;
		}
		return transform;
	}

	public static Transform GetSelfOrChildNotNull(this Transform some, string aName, bool heredarLayer = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (some.name == aName)
		{
			return some;
		}
		return some.GetChildNotNull(aName, heredarLayer);
	}

	public static Transform GetChildNotNull(this Transform some, string aName, bool heredarLayer = true)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		Transform transform = some.Find(aName);
		if (transform != null)
		{
			return transform;
		}
		return some.CreateChild(aName, heredarLayer);
	}

	public static Transform CreateChild(this Transform some, string aName)
	{
		return some.CreateChild(aName, heredarLayer: true);
	}

	public static void DestroyChild(this Transform some, string aName)
	{
		Transform transform = some.Find(aName);
		if (transform != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
		}
	}

	public static Transform CloneTransform(this Transform some, string aName = null, bool sameParent = false)
	{
		try
		{
			GameObject gameObject = new GameObject((aName == null) ? some.name : aName);
			Transform transform = gameObject.transform;
			if (!sameParent)
			{
				transform.parent = null;
				transform.localScale = some.lossyScale;
			}
			else
			{
				transform.parent = some.parent;
				transform.localScale = some.localScale;
			}
			transform.SetPositionAndRotation(some.position, some.rotation);
			gameObject.layer = some.gameObject.layer;
			return transform;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static Transform CreateChild(this Transform some, string aName, bool heredarLayer)
	{
		try
		{
			if (some == null)
			{
				throw new ArgumentNullException("some", "some null reference.");
			}
			GameObject gameObject = new GameObject(aName);
			Transform transform = gameObject.transform;
			transform.parent = some;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			if (heredarLayer)
			{
				gameObject.layer = some.gameObject.layer;
			}
			return transform;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static void CopyPositionRotation(this Transform some, Transform source)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		if (source == null)
		{
			throw new ArgumentNullException("source", "source null reference.");
		}
		some.position = source.position;
		some.rotation = source.rotation;
	}

	public static Transform FindChildNotNull(this Transform some, string aName)
	{
		if (some == null)
		{
			throw new ArgumentNullException("some", "some null reference.");
		}
		Transform transform = some.Find(aName);
		if (transform == null)
		{
			transform = some.CreateChild(aName);
		}
		return transform;
	}

	public static Transform FindDeepParent(this Transform some, string aName)
	{
		if (some.name == aName)
		{
			return some;
		}
		if (some.parent != null)
		{
			return some.parent.FindDeepParent(aName);
		}
		return null;
	}

	public static Transform FindDeepParentBy(this Transform some, Func<Transform, bool> predicate)
	{
		if (predicate(some))
		{
			return some;
		}
		if (some.parent != null)
		{
			return some.parent.FindDeepParentBy(predicate);
		}
		return null;
	}

	public static Transform FindDeepParentByName(this Transform some, string contains)
	{
		return some.FindDeepParentBy((Transform t) => t.name.IndexOf(contains, StringComparison.InvariantCultureIgnoreCase) >= 0);
	}
}
