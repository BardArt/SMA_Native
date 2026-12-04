using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyStringValueDictionary : SerializableDictionary<string, string>, ISerializedDataContainer, IDataContainer<string>
	{
		[NonSerialized]
		private bool m_logErrorOnDataMissing;

		[NonSerialized]
		private string m_errorOnDataMissing;

		public StringKeyStringValueDictionary()
		{
		}

		public StringKeyStringValueDictionary(string errorOnDataMissing)
		{
			m_errorOnDataMissing = errorOnDataMissing;
			m_logErrorOnDataMissing = !string.IsNullOrWhiteSpace(errorOnDataMissing);
		}

		public StringKeyStringValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}

		public void AddData(string id, string data, bool replace = true)
		{
			if (string.IsNullOrEmpty(id))
			{
				if (id == null)
				{
					throw new ArgumentNullException("id", "id de data es null reference.");
				}
				throw new NotSupportedException("no se puede añadir a data una id vacia");
			}
			if (ContainsKey(id))
			{
				if (replace)
				{
					base[id] = data;
				}
			}
			else
			{
				Add(id, data);
			}
		}

		public void ClearData()
		{
			Clear();
		}

		public void DebugPrintDataInstanceID(string asdasd)
		{
			throw new NotImplementedException();
		}

		public string FindData(string id)
		{
			if (TryGetValue(id, out var value))
			{
				return value;
			}
			if (m_logErrorOnDataMissing)
			{
				Debug.LogError(m_errorOnDataMissing);
				Debug.LogError(id);
			}
			return null;
		}

		public bool RemoverData(string id)
		{
			return Remove(id);
		}
	}
}
