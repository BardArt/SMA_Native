using System;
using System.Collections.Generic;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<TKey> keys = new List<TKey>();

		[SerializeField]
		private List<TValue> values = new List<TValue>();

		public IReadOnlyList<TKey> serializedKeys => keys;

		public IReadOnlyList<TValue> serializedValues => values;

		public SerializableDictionary()
		{
		}

		public SerializableDictionary(IDictionary<TKey, TValue> dictionary)
			: base(dictionary)
		{
		}

		public SerializableDictionary(IEqualityComparer<TKey> comparer)
			: base(comparer)
		{
		}

		public void LoadFrom(IReadOnlyDictionary<TKey, TValue> source)
		{
			keys = new List<TKey>();
			values = new List<TValue>();
			foreach (KeyValuePair<TKey, TValue> item in source)
			{
				keys.Add(item.Key);
				values.Add(item.Value);
			}
		}

		public void LoadFrom(IDictionary<TKey, TValue> source)
		{
			keys = new List<TKey>();
			values = new List<TValue>();
			foreach (KeyValuePair<TKey, TValue> item in source)
			{
				keys.Add(item.Key);
				values.Add(item.Value);
			}
		}

		public void SaveTo(IDictionary<TKey, TValue> result)
		{
			result.Clear();
			int num = Mathf.Min(keys.Count, values.Count);
			for (int i = 0; i < num; i++)
			{
				result.Add(keys[i], values[i]);
			}
		}

		public void OnBeforeSerialize()
		{
			keys.Clear();
			values.Clear();
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<TKey, TValue> current = enumerator.Current;
				keys.Add(current.Key);
				values.Add(current.Value);
			}
		}

		public void OnAfterDeserialize()
		{
			Clear();
			if (keys.Count != values.Count)
			{
				throw new Exception(string.Format("there are {0} keys and {1} values after deserialization. Make sure that both key and value types are serializable."));
			}
			for (int i = 0; i < keys.Count; i++)
			{
				Add(keys[i], values[i]);
			}
		}
	}
}
