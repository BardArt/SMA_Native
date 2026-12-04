using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyUnityValueDictionary : SerializableDictionary<string, UnityEngine.Object>
	{
		public StringKeyUnityValueDictionary()
		{
		}

		public StringKeyUnityValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
