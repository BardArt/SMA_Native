using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class TypeKeyUnityValueDictionary : SerializableDictionary<SerializableType, UnityEngine.Object>
	{
		public TypeKeyUnityValueDictionary()
			: base((IEqualityComparer<SerializableType>)new TypeKeyUnityValueDictionaryComparador())
		{
		}

		public TypeKeyUnityValueDictionary(IEqualityComparer<SerializableType> comparer)
			: base(comparer)
		{
		}
	}
}
