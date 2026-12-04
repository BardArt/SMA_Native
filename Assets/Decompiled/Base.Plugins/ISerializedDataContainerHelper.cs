using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class ISerializedDataContainerHelper
{
	private class WraperArray<T>
	{
		public T[] c;
	}

	private class WraperList<T>
	{
		public List<T> c;
	}

	public static string FindData(this ISerializedDataContainer node, string id, string defaultValue)
	{
		string text = node.FindData(id);
		if (text != null)
		{
			return text;
		}
		return defaultValue;
	}

	public static void AddDataValue<TKey, TValue>(this ISerializedDataContainer node, ref TKey id, ref TValue data, bool replace = true) where TKey : struct where TValue : struct
	{
		string id2 = JsonUtility.ToJson(id);
		string data2 = JsonUtility.ToJson(data);
		node.AddData(id2, data2, replace);
	}

	public static void AddDataObject<TKey, TValue>(this ISerializedDataContainer node, TKey id, TValue data, bool replace = true)
	{
		string id2 = JsonUtility.ToJson(id);
		string data2 = JsonUtility.ToJson(data);
		node.AddData(id2, data2, replace);
	}

	public static bool TryFindDataObject<TKey, TValue>(this ISerializedDataContainer node, string id, out TKey key, out TValue value, TKey defaultKey, TValue defaultValue)
	{
		key = defaultKey;
		value = defaultValue;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		key = JsonUtility.FromJson<TKey>(id);
		value = JsonUtility.FromJson<TValue>(text);
		return true;
	}

	public static bool TryFindDataValue<TKey, TValue>(this ISerializedDataContainer node, string id, out TKey key, out TValue value) where TKey : struct where TValue : struct
	{
		key = default(TKey);
		value = default(TValue);
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		key = JsonUtility.FromJson<TKey>(id);
		value = JsonUtility.FromJson<TValue>(text);
		return true;
	}

	public static void AddDataObject<T>(this ISerializedDataContainer node, string id, T data, bool replace = true)
	{
		string data2 = JsonUtility.ToJson(data);
		node.AddData(id, data2, replace);
	}

	public static bool TryFindDataObject<T>(this ISerializedDataContainer node, string id, out T value, T defaultValue)
	{
		value = defaultValue;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		value = JsonUtility.FromJson<T>(text);
		return true;
	}

	public static bool TryFindDataObject<T>(this ISerializedDataContainer node, string id, Type type, out T value, T defaultValue) where T : class
	{
		value = defaultValue;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		value = JsonUtility.FromJson(text, type) as T;
		return true;
	}

	public static bool TryFindDataObject(this ISerializedDataContainer node, string id, Type type, out object value, object defaultValue)
	{
		value = defaultValue;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		value = JsonUtility.FromJson(text, type);
		return true;
	}

	public static void AddData<T>(this ISerializedDataContainer node, string id, T[] data, bool replace = true)
	{
		string data2 = JsonUtility.ToJson(new WraperArray<T>
		{
			c = data
		});
		node.AddData(id, data2, replace);
	}

	public static bool TryFindDataArrayEmpty<T>(this ISerializedDataContainer node, string id, out T[] value)
	{
		string text = node.FindData(id);
		if (text == null)
		{
			value = new T[0];
			return false;
		}
		WraperArray<T> wraperArray = JsonUtility.FromJson<WraperArray<T>>(text);
		if (wraperArray.c == null)
		{
			value = new T[0];
		}
		else
		{
			value = wraperArray.c;
		}
		return true;
	}

	public static bool TryFindDataArrayNull<T>(this ISerializedDataContainer node, string id, out T[] value)
	{
		value = null;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		WraperArray<T> wraperArray = JsonUtility.FromJson<WraperArray<T>>(text);
		value = wraperArray.c;
		return true;
	}

	public static void AddData<T>(this ISerializedDataContainer node, string id, List<T> data, bool replace = true)
	{
		string data2 = JsonUtility.ToJson(new WraperList<T>
		{
			c = data
		});
		node.AddData(id, data2, replace);
	}

	public static bool TryFindDataArrayEmpty<T>(this ISerializedDataContainer node, string id, out List<T> value)
	{
		string text = node.FindData(id);
		if (text == null)
		{
			value = new List<T>();
			return false;
		}
		WraperList<T> wraperList = JsonUtility.FromJson<WraperList<T>>(text);
		if (wraperList.c == null)
		{
			value = new List<T>();
		}
		else
		{
			value = wraperList.c;
		}
		return true;
	}

	public static bool TryFindDataArrayNull<T>(this ISerializedDataContainer node, string id, out List<T> value)
	{
		value = null;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		WraperList<T> wraperList = JsonUtility.FromJson<WraperList<T>>(text);
		value = wraperList.c;
		return true;
	}

	public static void AddData(this ISerializedDataContainer node, string id, int data, bool replace = true)
	{
		node.AddData(id, data.ToString(CultureInfo.InvariantCulture), replace);
	}

	public static int FindDataInt(this ISerializedDataContainer node, string id, int defaultValue)
	{
		string text = node.FindData(id);
		if (text != null)
		{
			return Convert.ToInt32(text, CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	public static void AddData(this ISerializedDataContainer node, string id, bool data, bool replace = true)
	{
		node.AddData(id, data.ToString(CultureInfo.InvariantCulture), replace);
	}

	public static bool FindDataBool(this ISerializedDataContainer node, string id, bool defaultValue)
	{
		string text = node.FindData(id);
		if (text != null)
		{
			return Convert.ToBoolean(text, CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	public static bool TryFindDataInt(this ISerializedDataContainer node, string id, out int value)
	{
		value = 0;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		value = Convert.ToInt32(text, CultureInfo.InvariantCulture);
		return true;
	}

	public static void AddData(this ISerializedDataContainer node, int id, int data, bool replace = true)
	{
		node.AddData(id.ToString(CultureInfo.InvariantCulture), data.ToString(CultureInfo.InvariantCulture), replace);
	}

	public static int FindDataInt(this ISerializedDataContainer node, int id, int defaultValue)
	{
		return node.FindDataInt(id.ToString(CultureInfo.InvariantCulture), defaultValue);
	}

	public static bool TryFindDataInt(this ISerializedDataContainer node, int id, out int value)
	{
		return node.TryFindDataInt(id.ToString(CultureInfo.InvariantCulture), out value);
	}

	public static void AddData(this ISerializedDataContainer node, string id, float data, bool replace = true)
	{
		node.AddData(id, data.Serialized(), replace);
	}

	public static float FindDataFloat(this ISerializedDataContainer node, string id, float defaultValue)
	{
		return node.FindData(id)?.DeserializedAsFloat(defaultValue) ?? defaultValue;
	}

	public static float DataToFloat(this string data, float defaultValue)
	{
		return data?.DeserializedAsFloat(defaultValue) ?? defaultValue;
	}

	public static bool TryFindDataFloat(this ISerializedDataContainer node, string id, out float value)
	{
		value = 0f;
		string text = node.FindData(id);
		if (text == null)
		{
			return false;
		}
		value = text.DeserializedAsFloat();
		return true;
	}

	public static void AddData(this ISerializedDataContainer node, int id, float data, bool replace = true)
	{
		node.AddData(id.ToString(CultureInfo.InvariantCulture), data.Serialized(), replace);
	}

	public static float FindDataFloat(this ISerializedDataContainer node, int id, float defaultValue)
	{
		return node.FindDataFloat(id.ToString(CultureInfo.InvariantCulture), defaultValue);
	}

	public static bool TryFindDataFloat(this ISerializedDataContainer node, int id, out float value)
	{
		return node.TryFindDataFloat(id.ToString(CultureInfo.InvariantCulture), out value);
	}

	public static void AddData(this ISerializedDataContainer node, string id, Texture2D data, bool replace = true)
	{
		string data2 = Convert.ToBase64String(data.EncodeToJPG());
		node.AddData(id, data2, replace);
	}

	public static Texture2D FindDataImage(this ISerializedDataContainer node, string id)
	{
		Texture2D result = new Texture2D(2, 2);
		if (!node.TryFindDataImage(id, ref result))
		{
			UnityEngine.Object.Destroy(result);
			return null;
		}
		return result;
	}

	public static bool TryFindDataImage(this ISerializedDataContainer node, string id, ref Texture2D result)
	{
		if (result == null)
		{
			result = new Texture2D(2, 2);
		}
		string text = node.FindData(id, string.Empty);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		try
		{
			byte[] data = Convert.FromBase64String(text);
			return result.LoadImage(data, markNonReadable: true);
		}
		catch (Exception exception)
		{
			Debug.LogError("Error loading image form node");
			Debug.LogException(exception);
			return false;
		}
	}
}
