using System;
using System.Collections.Generic;
using UnityEngine;

public static class DiccEXT
{
	public static TValue GetValueNotNull<TKey, TValue>(this IDictionary<TKey, TValue> dicc, TKey key) where TValue : new()
	{
		if (!dicc.TryGetValue(key, out var value))
		{
			value = new TValue();
			dicc.Add(key, value);
		}
		return value;
	}

	public static TValue GetValueNotNull<TKey, TValue>(this IDictionary<TKey, TValue> dicc, TKey key, TValue defaultValue)
	{
		if (!dicc.TryGetValue(key, out var value))
		{
			value = defaultValue;
			dicc.Add(key, value);
		}
		return value;
	}

	public static TValue GetValueNotNull<TKey, TValue>(this IDictionary<TKey, TValue> dicc, TKey key, Func<TKey, TValue> constructor)
	{
		if (!dicc.TryGetValue(key, out var value))
		{
			try
			{
				value = constructor(key);
			}
			catch (Exception ex)
			{
				Debug.LogError("Key: " + key.ToString() + " fallo.");
				throw ex;
			}
			dicc.Add(key, value);
		}
		return value;
	}
}
