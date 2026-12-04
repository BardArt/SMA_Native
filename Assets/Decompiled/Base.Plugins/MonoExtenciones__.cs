using System.Collections.Generic;
using Assets;
using UnityEngine;

public static class MonoExtenciones__
{
	public static void GetComponentEnRoot<T>(this Object target, ref T reference, bool includeInactive = false)
	{
		reference = target.GetComponentEnRoot<T>(includeInactive);
	}

	public static T GetComponentEnRoot<T>(this Object target, bool includeInactive = false)
	{
		if (target == null)
		{
			return default(T);
		}
		Component component = target as Component;
		if (component == null)
		{
			return default(T);
		}
		return component.GetComponentEnRoot<T>(includeInactive);
	}

	public static T GetComponentEnRoot<T>(this Component mono, out ICharacterRoot parent, bool includeInactive = false)
	{
		parent = mono.GetComponentInParent<ICharacterRoot>();
		if (parent == null)
		{
			return default(T);
		}
		return parent.GetComponentInChildren<T>(includeInactive);
	}

	public static T GetComponentEnRoot<T>(this Component mono, bool includeInactive = false)
	{
		Component component = mono.GetComponentInParent<ICharacterRoot>() as Component;
		if (component == null)
		{
			component = mono.transform.root;
		}
		return component.GetComponentInChildren<T>(includeInactive);
	}

	public static T[] GetComponentsEnRoot<T>(this Component mono, bool includeInactive = false)
	{
		Component component = mono.GetComponentInParent<ICharacterRoot>() as Component;
		if (component == null)
		{
			component = mono.transform.root;
		}
		return component.GetComponentsInChildren<T>(includeInactive);
	}

	public static void GetComponentsEnRoot<T>(this Component mono, List<T> result, bool includeInactive = false)
	{
		Component component = mono.GetComponentInParent<ICharacterRoot>() as Component;
		if (component == null)
		{
			component = mono.transform.root;
		}
		component.GetComponentsInChildren(includeInactive, result);
	}

	public static void GetComponentsEnRoot<T>(this Component mono, out ICharacterRoot parent, bool includeInactive, List<T> result)
	{
		parent = mono.GetComponentInParent<ICharacterRoot>();
		if (parent != null)
		{
			parent.GetComponentsInChildren(includeInactive, result);
		}
	}

	public static void GetComponentsEnRoot<T>(this Component mono, bool includeInactive, List<T> result)
	{
		Component component = mono.GetComponentInParent<ICharacterRoot>() as Component;
		if (component == null)
		{
			component = mono.transform.root;
		}
		component.GetComponentsInChildren(includeInactive, result);
	}

	public static ICharacterRoot GetRoot(this Component mono)
	{
		ICharacterRoot componentInParent = mono.GetComponentInParent<ICharacterRoot>();
		if (componentInParent == null)
		{
			return null;
		}
		return componentInParent;
	}

	public static T GetComponentEn<TParent, T>(this Component mono, out TParent parent, bool includeInactive = false) where TParent : ICharacterRoot
	{
		parent = mono.GetComponentInParent<TParent>();
		if (parent == null)
		{
			Debug.LogWarning("Error ahead: no existe Root de typo: " + typeof(TParent).Name + ". se devolvera null.", mono);
			return default(T);
		}
		return parent.GetComponentInChildren<T>(includeInactive);
	}

	public static T GetComponentEn<TParent, T>(this Component mono, bool includeInactive = false) where TParent : ICharacterRoot
	{
		TParent parent;
		return mono.GetComponentEn<TParent, T>(out parent, includeInactive);
	}
}
